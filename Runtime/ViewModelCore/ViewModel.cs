#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityMVVM.ViewManager;
using UnityMVVM.ViewManager.ViewLayer;
using Zenject;

// ReSharper disable MemberCanBePrivate.Global

namespace UnityMVVM.ViewModelCore
{

    /// <summary>
    /// Base class for view model.
    /// </summary>
    public class ViewModel : IViewModel
    {
        private IViewManager _viewManager = null!;
        private IViewLayer _layer = null!;

        private HashSet<IViewModel>? _subviews;

        private IViewModel? _parent;

        private bool _destroying;
        private bool _destroyed;

        private Func<ValueTask>? _closeAnimation;
        private TaskCompletionSource<bool>? _closeCompletion;

        
        /// <inheritdoc cref="IViewModel.SubviewCreated"/>
        public event SubviewCreatedDelegate? SubviewCreated;

        /// <inheritdoc cref="IViewModel.Layer"/>
        public IViewLayer Layer => _layer;

        /// <inheritdoc cref="IViewModel.Id"/>
        public string Id { get; private set; } = "<UNDEFINED>";

        /// <inheritdoc cref="IViewModel.Destroyed"/>
        public event Action<IViewModel>? Destroyed;

        /// <inheritdoc cref="IViewModel.CloseStarted"/>
        public event Action<IViewModel>? CloseStarted;


        /// <summary>
        /// Default constructor for view model.
        /// </summary>
        /// <param name="viewManager">View manager.</param>
        /// <param name="layer">Layer, on which it is placed.</param>
        /// <param name="parent">Parent view model. This view model will be destroyed with it.</param>
        [Inject]
        public void SetInternalDependencies(IViewManager viewManager, IViewLayer layer, 
            [InjectOptional] IViewModel? parent)
        {
            _layer = layer;
            _viewManager = viewManager;
            _parent = parent;
            if (_parent != null)
            {
                _parent.Destroyed += OnParentDestroyed;
            }
        }

        void IViewModel.SetId(string name)
        {
            Id = name;
        }

        /// <summary>
        /// Invoked by MVVM core when view is opened.
        /// </summary>
        void IViewModel.OnOpened()
        {
            OnOpenedInternal();
        }

        void IViewModel.SetupCompleted()
        {
            OnSetupInternal();
        }

        /// <inheritdoc cref="CreateSubView(string, IPayload)"/>
        /// <typeparam name="T">Type of the view model.</typeparam>
        // ReSharper disable once UnusedMember.Global because it is supposed to be used by users
        protected T CreateSubView<T>(string viewName, IPayload? payload = null) where T : class, IViewModel
        {
            return CreateSubView<T>(viewName, _layer.Container, payload);
        }
        
        /// <summary>
        /// Creates a child view and view model.
        /// </summary>
        /// <param name="viewName">The view identifier to open.</param>
        /// <param name="payload">The view model payload.</param>
        /// <returns>Created view model.</returns>
        // ReSharper disable once UnusedMember.Global because it is supposed to be used by users
        protected IViewModel CreateSubView(string viewName, IPayload? payload = null)
        {
            return CreateSubView(viewName, _layer.Container, payload);
        }

        /// <inheritdoc cref="CreateSubView{T}(string,UnityMVVM.ViewModelCore.IPayload?)"/>
        /// <param name="container">The container to instantiate view to.</param>
        protected T CreateSubView<T>(
#pragma warning disable CS1573
            string viewName, 
#pragma warning restore CS1573
            Transform container, 
#pragma warning disable CS1573
            IPayload? payload = null) 
#pragma warning restore CS1573
            where T : class, IViewModel
        {
            var viewModel = _viewManager.Create<T>(this, viewName, container, payload);
            return viewModel;
        }

        /// <inheritdoc cref="CreateSubView{T}(string,UnityMVVM.ViewModelCore.IPayload?)"/>
        /// <param name="container">The container to instantiate view to.</param>
        protected IViewModel CreateSubView(
#pragma warning disable CS1573
            string viewName, 
#pragma warning restore CS1573
            Transform container, 
#pragma warning disable CS1573
            IPayload? payload = null) 
#pragma warning restore CS1573
        {
            var viewModel = _viewManager.Create(this, viewName, container, payload);
            return viewModel;
        }

        /// <summary>
        /// Clear layer and opens view on it.
        /// </summary>
        /// <param name="viewLayerId">Id of the layer to open view on.</param>
        /// <param name="viewName">The view identifier to open.</param>
        /// <param name="payload">The view model payload.</param>
        /// <returns>A handle, that indicates opening process.</returns>
        // ReSharper disable once UnusedMember.Global because it is supposed to be used by users
        protected async ValueTask OpenView(string viewLayerId, string viewName, IPayload? payload = null)
        {
            await _viewManager.Open(viewLayerId, viewName, payload);
        }

        /// <inheritdoc />
        public T? GetSubview<T>(string? viewId = null) where T : IViewModel
        {
            if (_subviews == null)
            {
                return default;
            }

            foreach (var subview in _subviews)
            {
                if (subview is T outcome && (viewId == null || subview.Id == viewId))
                {
                    return outcome;
                }
            }

            return default;
        }

        /// <inheritdoc />
        public IEnumerable<T> GetSubviews<T>() where T : IViewModel
        {
            return _subviews?.OfType<T>().ToArray() ?? Array.Empty<T>();
        }

        /// <summary>
        /// Protected method to handle close call.
        /// </summary>
        protected virtual void OnCloseStartedInternal()
        {
            // Do noting.
            // Supposed to be overriden.
        }
        
        /// <summary>
        /// Protected method to handle view opened. It is being called only for root view opened by view manager.
        /// </summary>
        protected virtual void OnOpenedInternal()
        {
            // Do noting.
            // Supposed to be overriden.
        }
        
        /// <summary>
        /// Protected method to handle View-ViewModel tree creation completion.
        /// Called after all initializations and view-viewModel pairings.
        /// </summary>
        protected virtual void OnSetupInternal()
        {
            // Do noting.
            // Supposed to be overriden.
        }

        void IViewModel.AddSubview(IViewModel subview)
        {
            if (_destroyed)
            {
                throw new InvalidOperationException("Cannot add a subview to a destroyed view model.");
            }

            subview.Destroyed += OnSubviewDestroyed;
            (_subviews ??= UnityEngine.Pool.HashSetPool<IViewModel>.Get()).Add(subview);
            SubviewCreated?.Invoke(this, subview);
        }

        private void OnSubviewDestroyed(IViewModel subview)
        {
            if (_subviews != null && !_subviews.Remove(subview))
            {
                Debug.LogError("Subview destruction handler is called for not a subview.");
            }
            subview.Destroyed -= OnSubviewDestroyed;
        }

        void IViewModel.SetCloseAnimation(Func<ValueTask>? closeAnimation)
        {
            _closeAnimation = closeAnimation;
        }

        /// <inheritdoc cref="IViewModel.Close"/>
        public Task Close()
        {
            if (_closeCompletion != null)
            {
                return _closeCompletion.Task;
            }

            if (_destroying || _destroyed)
            {
                return Task.CompletedTask;
            }

            var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            _closeCompletion = completion;
            _ = CompleteCloseAsync(completion);
            return completion.Task;
        }

        private async Task CompleteCloseAsync(TaskCompletionSource<bool> completion)
        {
            try
            {
                OnCloseStartedInternal();
                CloseStarted?.Invoke(this);
                if (ReferenceEquals(_closeCompletion, completion) && _closeAnimation is { } closeAnimation)
                {
                    await closeAnimation();
                    if (ReferenceEquals(_closeCompletion, completion))
                    {
                        Destroy();
                    }
                }
            }
            catch (Exception exception)
            {
                if (!_destroying)
                {
                    FailClose(completion, exception);
                }
            }
        }

        private void FailClose(TaskCompletionSource<bool> completion, Exception exception)
        {
            if (!ReferenceEquals(_closeCompletion, completion))
            {
                return;
            }

            _closeCompletion = null;
            if (exception is OperationCanceledException canceled)
            {
                completion.TrySetCanceled(canceled.CancellationToken);
            }
            else
            {
                completion.TrySetException(exception);
            }
        }

        private void OnParentDestroyed(IViewModel _)
        {
            Destroy();
        }

        /// <summary>
        /// Internal method to handle view model destroying.
        /// </summary>
        protected virtual void OnDestroyInternal()
        {
            // Do noting.
            // Supposed to be overriden.
        }

        /// <inheritdoc cref="IViewModel.Destroy"/>
        public void Destroy()
        {
            if (_destroying || _destroyed)
            {
                return;
            }

            _destroying = true;
            try
            {
                OnDestroyInternal();
                _destroyed = true;
                _closeAnimation = null;
                if (_parent != null)
                {
                    _parent.Destroyed -= OnParentDestroyed;
                }

                var subviews = _subviews;
                _subviews = null;
                if (subviews != null)
                {
                    foreach (var subview in subviews)
                    {
                        subview.Destroyed -= OnSubviewDestroyed;
                    }
                    UnityEngine.Pool.HashSetPool<IViewModel>.Release(subviews);
                }
                Destroyed?.Invoke(this);
            }
            catch (Exception exception)
            {
                _destroying = false;
                if (_closeCompletion != null)
                {
                    FailClose(_closeCompletion, exception);
                }
                throw;
            }

            _destroying = false;
            var completion = _closeCompletion;
            _closeCompletion = null;
            completion?.TrySetResult(true);
        }
    }
}
