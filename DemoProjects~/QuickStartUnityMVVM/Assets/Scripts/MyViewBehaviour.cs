using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UnityMVVM.QuickStart
{
    public class MyViewBehaviour : ViewBehaviour<IMyViewModel>
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private Button _changeTextButton;

        protected override void OnViewModelSet()
        {
            base.OnViewModelSet();
            SmartBind(ViewModel!.Text, OnTextChanged);
            _changeTextButton.onClick.AddListener(ViewModel!.OnTextChangeClick);
        }

        private void OnTextChanged(string text)
        {
            _text.text = text;
        }

        protected override void OnViewModelClear()
        {
            base.OnViewModelClear();
            _changeTextButton.onClick.RemoveListener(ViewModel!.OnTextChangeClick);
        }
    }
}
