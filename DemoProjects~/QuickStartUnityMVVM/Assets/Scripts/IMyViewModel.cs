using Kekchpek.DragonData;
using UnityMVVM.ViewModelCore;

namespace UnityMVVM.QuickStart
{
    public interface IMyViewModel : IViewModel
    {
        Bindable<string> Text { get; }

        void OnTextChangeClick();
    }
}
