#nullable enable

using System;
using System.Threading.Tasks;
using Kekchpek.DragonData;
using UnityEngine;
using UnityMVVM.ViewModelCore;

namespace UnityMVVM.ViewManager.ViewLayer
{
    internal class ViewLayerImpl : IViewLayer
    {

        private readonly Mutable<IViewModel?> _currentViewModel =
            new DragonDataEnvironment().GetReferenceValue<IViewModel?>("UnityMVVM." + nameof(CurrentView));

        public string Id { get; }
        public Transform Container { get; }
        public Bindable<IViewModel?> CurrentView => _currentViewModel;

        public ViewLayerImpl(string id, Transform container)
        {
            Id = id;
            Container = container;
        }

        public async ValueTask Clear()
        {
            var viewModel = _currentViewModel.Value;
            if (viewModel == null)
            {
                return;
            }
            await viewModel.Close();
        }

        public void ClearInstantly()
        {
           _currentViewModel.Value?.Destroy();
        }

        public void Set(IViewModel viewModel)
        {
            if (_currentViewModel.Value != null)
            {
                throw new InvalidOperationException("It is not possible to set new view model for layer, that already has view ");
            }
            if (viewModel == null)
                throw new ArgumentNullException(nameof(viewModel));

            viewModel.Destroyed += OnViewModelDestroyed;
            _currentViewModel.Set(viewModel);
        }

        private void OnViewModelDestroyed(IViewModel viewModel)
        {
            viewModel.Destroyed -= OnViewModelDestroyed;
            if (ReferenceEquals(_currentViewModel.Value, viewModel))
                _currentViewModel.Set(null);
        }
    }
}
