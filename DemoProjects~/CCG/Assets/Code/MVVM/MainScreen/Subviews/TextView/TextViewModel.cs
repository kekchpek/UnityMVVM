using Kekchpek.DragonData;

namespace CCG.MVVM.MainScreen.Subviews.TextView
{
    public class TextViewModel : UnityMVVM.ViewModelCore.ViewModel, ITextViewModel
    {

        private readonly Mutable<string> _text;

        public Bindable<string> Text => _text;

        public TextViewModel(TextViewPayload payload)
        {
            _text = new DragonDataEnvironment().GetReferenceValue("UnityMVVM." + nameof(Text), defaultValue: payload.text);
        }
        
    }
}
