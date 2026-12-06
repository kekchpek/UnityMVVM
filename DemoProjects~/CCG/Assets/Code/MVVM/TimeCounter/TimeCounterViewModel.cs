using System;
using CCG.Core;
using Kekchpek.DragonData;
using SurvivedWarrior.MVVM.Models.Time;
using UnityMVVM.ViewManager;
using UnityMVVM.ViewModelCore;
using Zenject;

namespace CCG.MVVM.TimeCounter
{
    public class TimeCounterViewModel : ViewModel, 
        IInitializable,
        ITimeCounterViewModel
    {
        private readonly IViewManager _viewManager;
        private readonly ITimeManager _timeManager;

        private bool _isCounting;
        
        private readonly Mutable<float> _timeInSeconds =
            new DragonDataEnvironment().GetValue<float>("UnityMVVM." + nameof(TimeInSeconds));

        public Bindable<float> TimeInSeconds => _timeInSeconds;

        public TimeCounterViewModel(
            IViewManager viewManager,
            ITimeManager timeManager)
        {
            _viewManager = viewManager;
            _timeManager = timeManager;
        }
        
        public void Initialize()
        {
            _viewManager.HighestBusyLayer.Bind(OnHighestLayerChanged);
            _timeManager.CurrentTimestamp.Bind(OnTimeChanged);
        }

        private void OnTimeChanged(long prevVal, long newVal)
        {
            if (_isCounting)
            {
                _timeInSeconds.Value += (newVal - prevVal) / (float)TimeSpan.TicksPerSecond;
            }
        }

        private void OnHighestLayerChanged(string layer)
        {
            _isCounting = layer == ViewLayerIds.MainUI;
        }

        protected override void OnDestroyInternal()
        {
            base.OnDestroyInternal();
            _viewManager.HighestBusyLayer.Unbind(OnHighestLayerChanged);
            _timeManager.CurrentTimestamp.Unbind(OnTimeChanged);
            _isCounting = false;
        }
    }
}