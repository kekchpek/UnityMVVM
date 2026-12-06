using Kekchpek.DragonData;
using UnityMVVM.ViewModelCore;

namespace CCG.MVVM.SubviewsColorChanger.Color
{
    public class ColorViewModel : ViewModel, IColorViewModel, IColorViewHandle
    {

        private readonly Mutable<UnityEngine.Color> _color =
            new DragonDataEnvironment().GetValue<UnityEngine.Color>("UnityMVVM." + nameof(Color));

        public Bindable<UnityEngine.Color> Color => _color;
        
        public void SetColor(UnityEngine.Color color)
        {
            _color.Value = color;
        }
        
    }
}