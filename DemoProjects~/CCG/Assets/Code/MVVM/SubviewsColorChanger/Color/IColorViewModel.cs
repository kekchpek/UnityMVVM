using Kekchpek.DragonData;
using UnityMVVM.ViewModelCore;

namespace CCG.MVVM.SubviewsColorChanger.Color
{
    public interface IColorViewModel : IViewModel
    {
        
        Bindable<UnityEngine.Color> Color { get; }
        
    }
}