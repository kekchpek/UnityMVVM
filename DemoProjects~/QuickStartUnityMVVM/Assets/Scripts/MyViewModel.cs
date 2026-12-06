using System;
using Kekchpek.DragonData;
using UnityMVVM.ViewModelCore;

namespace UnityMVVM.QuickStart
{
    public class MyViewModel : ViewModel, IMyViewModel
    {
        private readonly Mutable<string> _text =
            new DragonDataEnvironment().GetReferenceValue<string>("UnityMVVM." + nameof(Text), defaultValue: string.Empty);

        public Bindable<string> Text => _text;

        public void OnTextChangeClick()
        {
            _text.Set(Guid.NewGuid().ToString());
        }
    }
}
