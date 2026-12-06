using Kekchpek.DragonData;
using UnityEngine;
using UnityMVVM.ViewModelCore;

namespace CCG.MVVM.Card.ViewModel
{
    public interface ICardViewModel : IViewModel
    {
        Bindable<int> Health { get; }
        
        Bindable<int> Attack { get; }
        
        Bindable<int> Mana { get; }
        
        Bindable<string> Description { get; }
        
        Bindable<string> Title { get; }

        Bindable<Texture2D> Icon { get; }
        
        Bindable<bool> IsSelected { get; }
        
        Bindable<bool> IsOverBoard { get; }
        
        Bindable<float> RotationInHand { get; }
        
        Bindable<Vector2> PositionInHand { get; }

        void OnMouseClickDown();
        void OnMouseClickUp();

        void OnCardEnterBoard();

        void OnCardExitBoard();

    }
}
