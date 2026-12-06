using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityMVVM.DI;
using UnityMVVM.ViewManager;
using UnityMVVM.ViewManager.ViewLayer;
using UnityMVVM.ViewModelCore;
using UnityMVVM.ViewModelCore.ViewModelsFactory;
using Zenject;

namespace Tests
{
    public class ViewLifecycleTests
    {
        private const string LayerId = "main";
        private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(2);

        [TestCase(false, TestName = "Open reports a synchronous close failure and can retry")]
        [TestCase(true, TestName = "Open reports an asynchronous close failure and can retry")]
        public async Task OpenReportsCloseFailureAndCanRetry(bool asynchronous)
        {
            var (manager, original) = await OpenInitialView();
            var error = new InvalidOperationException("Close animation failed.");
            var animation = new TaskCompletionSource<bool>();
            original.SetCloseAnimation(() =>
            {
                if (!asynchronous)
                    throw error;

                return new ValueTask(animation.Task);
            });

            var opening = manager.Open(LayerId, "replacement").AsTask();
            if (asynchronous)
            {
                Assert.That(opening.IsCompleted, Is.False);
                animation.SetException(error);
            }

            var reported = Assert.ThrowsAsync<InvalidOperationException>(
                async () => await opening.WaitAsync(Timeout));
            Assert.That(reported, Is.SameAs(error));
            await RetryOpen(manager, original);
        }

        [Test]
        public async Task OpenReportsCancellationAndCanRetry()
        {
            var (manager, original) = await OpenInitialView();
            var animation = new TaskCompletionSource<bool>();
            var cancellation = new CancellationToken(canceled: true);
            original.SetCloseAnimation(() => new ValueTask(animation.Task));

            var opening = manager.Open(LayerId, "replacement").AsTask();
            Assert.That(opening.IsCompleted, Is.False);
            animation.SetCanceled(cancellation);

            var reported = Assert.CatchAsync<OperationCanceledException>(
                async () => await opening.WaitAsync(Timeout));
            Assert.That(reported!.CancellationToken, Is.EqualTo(cancellation));
            Assert.That(opening.IsCanceled, Is.True);
            await RetryOpen(manager, original);
        }

        [Test]
        public void SubviewSnapshotRemainsValidWhenItsParentIsDestroyed()
        {
            IViewModel original = new ViewModel();
            var originalChild = new ViewModel();
            original.AddSubview(originalChild);
            var snapshot = original.GetSubviews<ViewModel>();
            original.Destroy();

            IViewModel replacement = new ViewModel();
            var replacementChild = new ViewModel();
            replacement.AddSubview(replacementChild);

            Assert.That(original.GetSubview<ViewModel>(), Is.Null);
            Assert.That(original.GetSubviews<ViewModel>(), Is.Empty);
            Assert.That(snapshot, Is.EqualTo(new[] { originalChild }));
            Assert.That(replacement.GetSubview<ViewModel>(), Is.SameAs(replacementChild));
            replacement.Destroy();
        }

        private static async Task<(IViewManager Manager, IViewModel Original)> OpenInitialView()
        {
            var layer = new ViewLayerImpl(LayerId, null!);
            var manager = new ViewManagerImpl(new[] { layer }, new TestViewFactory());
            var view = await manager.Open(LayerId, "original").AsTask().WaitAsync(Timeout);
            Assert.That(view, Is.Not.Null);
            return (manager, view!);
        }

        private static async Task RetryOpen(IViewManager manager, IViewModel original)
        {
            Assert.That(manager.GetView(LayerId), Is.SameAs(original));
            original.SetCloseAnimation(() => default);

            var replacement = await manager.Open(LayerId, "replacement").AsTask().WaitAsync(Timeout);
            Assert.That(replacement, Is.Not.Null.And.Not.SameAs(original));
            Assert.That(manager.GetView(LayerId), Is.SameAs(replacement));
        }

        private sealed class TestViewFactory : IViewsModelsContainerAdapter, IViewModelsFactory
        {
            public DiContainer Container => throw new NotSupportedException();

            public IViewModelsFactory ResolveViewFactory(string viewName) => this;

            public IViewModel Create(IViewLayer viewLayer, string viewName, IViewModel? parent,
                Transform parentTransform, IPayload? payload = null)
            {
                return new ViewModel();
            }
        }
    }
}
