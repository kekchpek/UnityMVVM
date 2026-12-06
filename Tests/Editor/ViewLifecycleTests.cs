#nullable enable

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Kekchpek.DragonData;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityMVVM.DI;
using UnityMVVM.ViewManager;
using UnityMVVM.ViewManager.ViewLayer;
using UnityMVVM.ViewModelCore;
using UnityMVVM.ViewModelCore.ViewModelsFactory;
using Zenject;

namespace UnityMVVM.Tests
{
    public class ViewLifecycleTests
    {
        private const string LayerId = "main";
        private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(2);

        [UnityTest]
        public IEnumerator OpenReportsSynchronousCloseFailureAndCanRetry() =>
            RunAsync(VerifyCloseFailureAndRetry(asynchronous: false));

        [UnityTest]
        public IEnumerator OpenReportsAsynchronousCloseFailureAndCanRetry() =>
            RunAsync(VerifyCloseFailureAndRetry(asynchronous: true));

        private static async Task VerifyCloseFailureAndRetry(bool asynchronous)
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

            var reported = await GetFailure<InvalidOperationException>(opening);
            Assert.That(reported, Is.SameAs(error));
            await RetryOpen(manager, original);
        }

        [UnityTest]
        public IEnumerator OpenReportsCancellationAndCanRetry() => RunAsync(VerifyCloseCancellationAndRetry());

        private static async Task VerifyCloseCancellationAndRetry()
        {
            var (manager, original) = await OpenInitialView();
            var animation = new TaskCompletionSource<bool>();
            var cancellation = new CancellationToken(canceled: true);
            original.SetCloseAnimation(() => new ValueTask(animation.Task));

            var opening = manager.Open(LayerId, "replacement").AsTask();
            Assert.That(opening.IsCompleted, Is.False);
            Assert.That(animation.TrySetCanceled(cancellation), Is.True);

            var reported = await GetFailure<OperationCanceledException>(opening);
            Assert.That(reported.CancellationToken, Is.EqualTo(cancellation));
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

        [Test]
        public void LayerBindingsTrackTheHighestOccupiedLayerAndRetainThePreviousValue()
        {
            var main = new ViewLayerImpl(LayerId, null!);
            var overlay = new ViewLayerImpl("overlay", null!);
            var otherMain = new ViewLayerImpl(LayerId, null!);
            var manager = new ViewManagerImpl(new[] { main, overlay }, new TestViewFactory());
            var changes = new List<(string?, string?)>();
            manager.HighestBusyLayer.Bind((previous, current) => changes.Add((previous, current)));

            var mainView = new ViewModel();
            var overlayView = new ViewModel();
            main.Set(mainView);
            overlay.Set(overlayView);
            Assert.That(manager.GetView(LayerId), Is.SameAs(mainView));
            Assert.That(manager.HighestBusyLayer.Value, Is.EqualTo("overlay"));
            Assert.That(otherMain.CurrentView.Value, Is.Null);

            overlayView.Destroy();
            mainView.Destroy();
            Assert.That(manager.HighestBusyLayer.Value, Is.Null);
            Assert.That(changes, Is.EqualTo(new (string?, string?)[]
            {
                (null, LayerId), (LayerId, "overlay"), ("overlay", LayerId), (LayerId, null)
            }));
        }

        [Test]
        public void LayerBindingKeepsBothValuesWhenAHandlerDestroysTheView()
        {
            var layer = new ViewLayerImpl(LayerId, null!);
            var viewModel = new ViewModel();
            var changes = new List<(IViewModel?, IViewModel?)>();
            layer.CurrentView.Bind(layer.ClearInstantly, callImmediately: false);
            layer.CurrentView.Bind((previous, current) => changes.Add((previous, current)));

            layer.Set(viewModel);

            Assert.That(layer.CurrentView.Value, Is.Null);
            Assert.That(changes, Is.EquivalentTo(new (IViewModel?, IViewModel?)[]
            {
                (null, viewModel), (viewModel, null)
            }));
        }

        [Test]
        public void ReusedViewObservesOnlyItsCurrentModelsBindings()
        {
            var gameObject = new GameObject();
            try
            {
                var view = gameObject.AddComponent<BindingTestView>();
                IViewInitializer initializer = view;
                initializer.SetPartOfPoolableView(true);
                var original = new BindingTestViewModel(10);
                var replacement = new BindingTestViewModel(20);

                initializer.SetViewModel(original);
                original.Count.Set(11);
                original.Text.Set("original");
                original.Destroy();
                initializer.SetViewModel(replacement);
                original.Count.Set(12);
                original.Text.Set("stale");
                replacement.Count.Set(21);
                replacement.Text.Set("replacement");

                Assert.That(view.Counts, Is.EqualTo(new[] { 10, 11, 20, 21 }));
                Assert.That(view.Labels, Is.EqualTo(new[] { "original", "replacement" }));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(gameObject);
            }
        }

        [TestCase(false, TestName = "SmartBindDetachesWhenItsInitialCallbackDestroysTheViewModel")]
        [TestCase(true, TestName = "SmartBindSkipsTheInitialCallbackWhenTheSubscriptionObserverDestroysTheViewModel")]
        public void SmartBindDetachesWhenViewModelIsDestroyedDuringSetup(bool destroyInSubscriptionObserver)
        {
            var gameObject = new GameObject();
            try
            {
                var view = gameObject.AddComponent<BindingTestView>();
                view.DestroyModelOnCount = !destroyInSubscriptionObserver;
                IViewInitializer initializer = view;
                initializer.SetPartOfPoolableView(true);
                var viewModel = new BindingTestViewModel(10);
                var count = viewModel.Count;
                if (destroyInSubscriptionObserver)
                    count.OnAnySubscription += viewModel.Destroy;

                initializer.SetViewModel(viewModel);
                count.Set(11);
                viewModel.Text.Set("stale");

                var expectedCounts = destroyInSubscriptionObserver ? Array.Empty<int>() : new[] { 10 };
                Assert.That(view.Counts, Is.EqualTo(expectedCounts));
                Assert.That(view.Labels, Is.Empty);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(gameObject);
            }
        }

        private static async Task<(IViewManager Manager, IViewModel Original)> OpenInitialView()
        {
            var layer = new ViewLayerImpl(LayerId, null!);
            var manager = new ViewManagerImpl(new[] { layer }, new TestViewFactory());
            var view = await manager.Open(LayerId, "original");
            Assert.That(view, Is.Not.Null);
            return (manager, view!);
        }

        private static async Task RetryOpen(IViewManager manager, IViewModel original)
        {
            Assert.That(manager.GetView(LayerId), Is.SameAs(original));
            original.SetCloseAnimation(() => default);

            var replacement = await manager.Open(LayerId, "replacement");
            Assert.That(replacement, Is.Not.Null.And.Not.SameAs(original));
            Assert.That(manager.GetView(LayerId), Is.SameAs(replacement));
        }

        private static IEnumerator RunAsync(Task test)
        {
            var timer = Stopwatch.StartNew();
            while (!test.IsCompleted && timer.Elapsed < Timeout)
            {
                yield return null;
            }

            Assert.That(test.IsCompleted, Is.True, "The view operation did not complete before the test timed out.");
            test.GetAwaiter().GetResult();
        }

        private static async Task<TException> GetFailure<TException>(Task operation) where TException : Exception
        {
            try
            {
                await operation;
            }
            catch (TException exception)
            {
                return exception;
            }

            throw new AssertionException($"Expected {typeof(TException).Name} when opening the replacement view.");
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

    public sealed class BindingTestViewModel : ViewModel
    {
        public Mutable<int> Count { get; }
        public Mutable<string?> Text { get; }

        public BindingTestViewModel(int count)
        {
            var data = new DragonDataEnvironment();
            Count = data.GetValue("UnityMVVM." + nameof(Count), count);
            Text = data.GetReferenceValue<string?>("UnityMVVM." + nameof(Text));
        }
    }

    public sealed class BindingTestView : ViewBehaviour<BindingTestViewModel>
    {
        public List<int> Counts { get; } = new List<int>();
        public List<string?> Labels { get; } = new List<string?>();
        public bool DestroyModelOnCount { get; set; }

        protected override void OnViewModelSet()
        {
            base.OnViewModelSet();
            SmartBind((Bindable<string?>)ViewModel!.Text, Labels.Add, callImmediately: false);
            SmartBind((Bindable<int>)ViewModel.Count, OnCountChanged);
        }

        private void OnCountChanged(int count)
        {
            Counts.Add(count);
            if (DestroyModelOnCount)
                ViewModel!.Destroy();
        }
    }
}
