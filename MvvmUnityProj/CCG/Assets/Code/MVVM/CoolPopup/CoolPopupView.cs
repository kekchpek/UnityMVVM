using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityMVVM;

namespace CCG.MVVM.CoolPopup
{
    public class CoolPopupView : ViewBehaviour<ICoolPopupViewModel>
    {
        [SerializeField] private Button _closeBtn;
        [SerializeField] private Button _openPopupButton;
        [SerializeField] private Button _openOtherBth;
        [SerializeField] private Button _openOtherWithErrorBth;
        [SerializeField] private Toggle _animationToggle;

        [SerializeField] private Animator _animator;

        private TaskCompletionSource<bool> _closeAnimation;
        
        private static readonly int CloseTrigger = Animator.StringToHash("Close");

        protected override void OnViewModelSet()
        {
            base.OnViewModelSet();
            _closeBtn.onClick.AddListener(() => ViewModel!.OnCloseBtn());
            _openOtherBth.onClick.AddListener(() => ViewModel!.OnOpenCoolPopupBtn());
            _openOtherWithErrorBth.onClick.AddListener(() => ViewModel!.OnOpenCoolPopupWithErrorBtn());
            _animationToggle.isOn = ViewModel!.IsClosingAnimationActive;
            _animationToggle.onValueChanged.AddListener(v => ViewModel.SetClosingAnimationActive(v));
        }

        protected override async ValueTask Close()
        {
            if (!ViewModel!.IsClosingAnimationActive)
            {
                return;
            }

            var closeAnimation = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            _closeAnimation = closeAnimation;
            try
            {
                _animator.SetTrigger(CloseTrigger);
                await closeAnimation.Task;
            }
            finally
            {
                if (ReferenceEquals(_closeAnimation, closeAnimation))
                {
                    _closeAnimation = null;
                }
            }
        }

        public void Animation_OnClose()
        {
            _closeAnimation?.TrySetResult(true);
        }

        protected override void OnViewModelClear()
        {
            base.OnViewModelClear();
            var closeAnimation = _closeAnimation;
            _closeAnimation = null;
            closeAnimation?.TrySetCanceled();
            _closeBtn.onClick.RemoveAllListeners();
            _openOtherBth.onClick.RemoveAllListeners();
            _openOtherWithErrorBth.onClick.RemoveAllListeners();
            _animationToggle.onValueChanged.RemoveAllListeners();
        }
    }
}
