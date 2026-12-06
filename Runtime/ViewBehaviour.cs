#nullable enable

using System;
using System.Threading.Tasks;
using Kekchpek.DragonData;
using UnityEngine;
using UnityMVVM.Pool;
using UnityMVVM.ViewModelCore;

namespace UnityMVVM
{
    /// <summary>
    /// Base class for views.
    /// </summary>
    /// <typeparam name="T">The view model type for this view.</typeparam>
    // ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
    public class ViewBehaviour<T> : MonoBehaviour, IViewInitializer, IViewBehaviour where T : class, IViewModel
    {

        private event Action? OnViewModelClearedInternal;
        private IViewPool? _viewPool;
        private bool _isPartOfPooledView;

        private Vector3 _initialScale;

        /// <summary>
        /// Unity lifecycle event.
        /// </summary>
        protected virtual void Awake()
        {
            _initialScale = transform.localScale;
        }

        /// <summary>
        /// Current view model.
        /// </summary>
        // ReSharper disable once MemberCanBePrivate.Global
        protected T? ViewModel { get; private set; }

        /// <inheritdoc/>
        public virtual string GetViewId()
        {
            return gameObject.name;
        }

        void IViewInitializer.SetViewModel(IViewModel viewModel)
        {
            SetViewModelInternal((T)viewModel);
        }

        /// <inheritdoc />
        public void SetParent(Transform parent)
        {
            var t = transform;
            t.SetParent(parent);
            t.localPosition = Vector3.zero;
            t.localRotation = Quaternion.identity;
            t.localScale = _initialScale;
        }

        /// <inheritdoc />
        void IViewInitializer.SetPartOfPoolableView(bool isPartOfPooledView)
        {
            _isPartOfPooledView = isPartOfPooledView;
        }

        void IViewInitializer.SetPool(IViewPool? viewPool)
        {
            if (viewPool == null)
                return;
            
            // ReSharper disable once SuspiciousTypeConversion.Global
            if (!(this is IPoolableView))
            {
                Debug.LogWarning($"The view {this.GetType().Name} does not implement {nameof(IPoolableView)} but the pool for this view is set!");
            }

            _viewPool = viewPool;
        }

        private void SetViewModelInternal(T? viewModel)
        {
            if (ViewModel != null)
            {
                OnViewModelClear();
            }
            ViewModel = viewModel;
            if (ViewModel != null)
            {
                OnViewModelSet();
            }
        }


        /// <summary>
        /// Called after view model changed.
        /// </summary>
        protected virtual void OnViewModelSet()
        {
            ViewModel!.Destroyed += OnViewModelDestroyed;
            ViewModel.SetCloseAnimation(Close);
        }

        /// <summary>
        /// Method that starts and handle close process.
        /// </summary>
        /// <returns>Handle, that indicates closing process.</returns>
        protected virtual ValueTask Close()
        {
            return default;
        }

        private void OnViewModelDestroyed(IViewModel _)
        {
            // ReSharper disable once SuspiciousTypeConversion.Global
            if (this is IPoolableView poolableView)
            {
                SetViewModelInternal(null);
                if (_viewPool != null)
                {
                    _viewPool.Push(poolableView);
                }
                else
                {
                    Debug.LogError($"The view pool for poolable view {this.GetType().Name} is not set.");
                }
            }
            else
            {
                SetViewModelInternal(null);
                if (this && !_isPartOfPooledView)
                {
                    Destroy(this.gameObject);
                }
            }
        }
        
        /// <summary>
        /// Called on Unity native representation of this object is being destroyed.
        /// </summary>
        protected virtual void OnDestroy()
        {
            var vm = ViewModel;
            SetViewModelInternal(null);
            vm?.Destroy();
        }

        /// <summary>
        /// Binds to a DragonData value until the current view model is cleared.
        /// </summary>
        /// <param name="bindable">The bindable to bind to.</param>
        /// <param name="handler">The handler to being bound.</param>
        /// <param name="callImmediately">Pass true to call handler for current value.</param>
        /// <typeparam name="TBind">The type of bindable value.</typeparam>
        protected void SmartBind<TBind>(Bindable<TBind> bindable, Action handler, bool callImmediately = true)
        {
            TrackBinding(() => bindable.Bind(handler, callImmediately: false),
                () => bindable.Unbind(handler), callImmediately ? handler : null);
        }

        /// <summary>
        /// Binds to a DragonData value until the current view model is cleared.
        /// </summary>
        /// <param name="bindable">The bindable to bind to.</param>
        /// <param name="handler">The handler to being bound.</param>
        /// <param name="callImmediately">Pass true to call handler for current value.</param>
        /// <typeparam name="TBind">The type of bindable value.</typeparam>
        protected void SmartBind<TBind>(Bindable<TBind> bindable, Action<TBind> handler, bool callImmediately = true)
        {
            TrackBinding(() => bindable.Bind(handler, callImmediately: false),
                () => bindable.Unbind(handler), callImmediately ? () => handler(bindable.Value) : null);
        }

        /// <summary>
        /// Binds to the previous and current DragonData values until the current view model is cleared.
        /// </summary>
        /// <param name="bindable">The bindable to bind to.</param>
        /// <param name="handler">The handler to being bound.</param>
        /// <typeparam name="TBind">The type of bindable value.</typeparam>
        protected void SmartBind<TBind>(Bindable<TBind> bindable, Action<TBind, TBind> handler)
        {
            TrackBinding(() => bindable.Bind(handler), () => bindable.Unbind(handler));
        }

        private void TrackBinding(Action bind, Action unbind, Action? initialize = null)
        {
            var cleared = false;
            void ClearBinding()
            {
                cleared = true;
                unbind();
            }

            // DragonData can call subscription observers before Bind returns.
            OnViewModelClearedInternal += ClearBinding;
            try
            {
                bind();
                if (!cleared)
                    initialize?.Invoke();
            }
            catch
            {
                if (!cleared)
                {
                    OnViewModelClearedInternal -= ClearBinding;
                    ClearBinding();
                }
                throw;
            }
        }

        /// <summary>
        /// Called just before the view model destroyed.
        /// </summary>
        protected virtual void OnViewModelClear()
        {
            ViewModel!.Destroyed -= OnViewModelDestroyed;
            ViewModel.SetCloseAnimation(null);
            var clearBindings = OnViewModelClearedInternal;
            OnViewModelClearedInternal = null;
            clearBindings?.Invoke();
        }
    }
}
