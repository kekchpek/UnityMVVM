using System;
using Kekchpek.DragonData;
using UnityEngine;

namespace CCG.MVVM.Card.Model
{
    public interface ICardModel
    {
        public event Action<ICardModel> Played;
        public event Action<ICardModel> Destroyed;
        
        Bindable<int> Health { get; }
        
        Bindable<int> Attack { get; }
        
        Bindable<int> Mana { get; }
        
        Bindable<string> Description { get; }
        
        Bindable<string> Title { get; }

        Bindable<Texture2D> Icon { get; }
        
        Bindable<int> IndexInHand { get; }

        void Play();

        void Destroy();
    }
}
