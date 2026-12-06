using Kekchpek.DragonData;
using UnityMVVM.ViewModelCore;

namespace CCG.MVVM.MainMenu
{
    public interface IMainMenuViewModelUi : IViewModel
    {
        Bindable<bool> IsInteractable { get; }
        Bindable<bool> PlayButtonShown { get; }
        Bindable<bool> BackButtonShown { get; }
        Bindable<bool> StatesButtonsShown { get; }
        void OnSwitchStateButtonPressed(MainMenuState state);
        void OnCoolPopupBtn();
        void OpenColorChanger();
    }
}