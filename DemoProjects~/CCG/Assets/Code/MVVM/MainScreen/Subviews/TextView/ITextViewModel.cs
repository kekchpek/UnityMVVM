using Kekchpek.DragonData;
using UnityMVVM.ViewModelCore;

namespace CCG.MVVM.MainScreen.Subviews.TextView
{
    public interface ITextViewModel : IViewModel
    {
        Bindable<string> Text { get; }
    }
}
