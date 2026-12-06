using Kekchpek.DragonData;
using UnityMVVM.ViewModelCore;

namespace CCG.MVVM.TimeCounter
{
    public interface ITimeCounterViewModel : IViewModel
    {
        Bindable<float> TimeInSeconds { get; }
    }
}