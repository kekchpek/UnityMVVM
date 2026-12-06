#nullable enable

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityMVVM.ViewManager.ViewLayer;

namespace UnityMVVM.ViewModelCore
{

    /// <summary>
    /// Base view model interface.
    /// </summary>
    public interface IViewModel
    {

        /// <summary>
        /// Fired when view model receive start close call.
        /// </summary>
        event Action<IViewModel> CloseStarted;

        /// <summary>
        /// Fired on view model destroyed.
        /// </summary>
        event Action<IViewModel> Destroyed;

        /// <summary>
        /// Fired on some subview created for this view model.
        /// </summary>
        event SubviewCreatedDelegate SubviewCreated;

        /// <summary>
        /// Layer, on which view was opened.
        /// </summary>
        public IViewLayer Layer { get; }

        /// <summary>
        /// The id of a view.
        /// </summary>
        public string Id { get; }
        
        internal void AddSubview(IViewModel child);
        
        internal void SetId(string name);
        
        internal void OnOpened();
        
        internal void SetupCompleted();

        internal void SetCloseAnimation(Func<ValueTask>? closeAnimation);
        
        /// <summary>
        /// Obtains subview of specified type.
        /// If there is no subview of specified type, returns null.
        /// If there are several subviews with this type, returns the first found.
        /// </summary>
        /// <typeparam name="T">The type of a subview.</typeparam>
        /// <param name="viewId">The id of a subview to find. In case of null, any view name will be accepted.</param>
        /// <returns>Returns subview of specified type or null.</returns>
        T? GetSubview<T>(string? viewId = null) where T : IViewModel;
        
        /// <summary>
        /// Obtains a snapshot of all subviews of the specified type.
        /// If there is no subviews of specified type, returns an empty array.
        /// </summary>
        /// <typeparam name="T">The type of a subviews.</typeparam>
        /// <returns>Returns array of subviews of specified type or an empty array.</returns>
        IEnumerable<T> GetSubviews<T>() where T : IViewModel;

        /// <summary>
        /// Raises <see cref="CloseStarted"/> and starts closing the view.
        /// </summary>
        /// <returns>A task that completes after destruction or reports a failure or cancellation.</returns>
        Task Close();

        /// <summary>
        /// Destroys the view modes and view instantly.
        /// </summary>
        void Destroy();

    }
}
