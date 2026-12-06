using Kekchpek.DragonData;
using UnityMVVM.ViewModelCore;

namespace CCG.MVVM.MainMenu
{
    public interface IMainMenuViewModel3d : IViewModel
    {
        Bindable<MainMenuState> State { get; }

        void OnStateChangeCompleted();
    }
}