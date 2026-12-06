using CCG.Core;
using CCG.MVVM.CoolPopup.Payload;
using Kekchpek.DragonData;
using UnityMVVM.ViewManager;
using UnityMVVM.ViewModelCore;

namespace CCG.MVVM.MainMenu
{
    public class MainMenuViewModelUi : ViewModel, IMainMenuViewModelUi
    {
        private readonly IViewManager _viewManager;

        private readonly IMainMenu3dController _mainMenu3dController;

        private readonly Mutable<bool> _isInteractable;
        private readonly Mutable<bool> _playButtonShown;
        private readonly Mutable<bool> _backButtonShown;
        private readonly Mutable<bool> _statesButtonsShown;

        public Bindable<bool> IsInteractable => _isInteractable;
        public Bindable<bool> PlayButtonShown => _playButtonShown;
        public Bindable<bool> BackButtonShown => _backButtonShown;
        public Bindable<bool> StatesButtonsShown => _statesButtonsShown;

        public MainMenuViewModelUi(
            IViewManager viewManager,
            IMainMenuPayloadUi payload)
        {
            var data = new DragonDataEnvironment();
            _isInteractable = data.GetValue("UnityMVVM." + nameof(IsInteractable), true);
            _playButtonShown = data.GetValue("UnityMVVM." + nameof(PlayButtonShown), true);
            _backButtonShown = data.GetValue<bool>("UnityMVVM." + nameof(BackButtonShown));
            _statesButtonsShown = data.GetValue("UnityMVVM." + nameof(StatesButtonsShown), true);
            _viewManager = viewManager;
            _mainMenu3dController = payload.Controller;
        }

        public void OnSwitchStateButtonPressed(MainMenuState state)
        {
            _isInteractable.Value = false;
            _mainMenu3dController.SetState(state).OnSuccess(() =>
            {
                _backButtonShown.Value = state != MainMenuState.None;
                _statesButtonsShown.Value = state == MainMenuState.None;
                _playButtonShown.Value = state == MainMenuState.None;
                
                _isInteractable.Value = true;
            });
        }

        public async void OnCoolPopupBtn()
        {
            await OpenView(ViewLayerIds.Popup, ViewNames.CoolPopup, new CoolPopupPayload(false));
        }

        public async void OpenColorChanger()
        {
            await OpenView(ViewLayerIds.Popup, ViewNames.ColorChanger);
        }
    }
}