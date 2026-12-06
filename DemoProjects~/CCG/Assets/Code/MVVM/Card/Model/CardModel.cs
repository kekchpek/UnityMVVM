using System;
using Kekchpek.DragonData;
using UnityEngine;
using UnityEngine.UIElements;

namespace CCG.MVVM.Card.Model
{
    public class CardModel : ICardMutableModel
    {
        private readonly Mutable<int> _health;
        private readonly Mutable<int> _attack;
        private readonly Mutable<int> _mana;
        private readonly Mutable<int> _indexInHand;
        private readonly Mutable<string> _description;
        private readonly Mutable<string> _title;
        private readonly Mutable<Texture2D> _icon;
        
        private bool _isPlayed;

        public Bindable<int> Health => _health;

        public Bindable<int> Attack => _attack;

        public Bindable<int> Mana => _mana;
        
        public Bindable<string> Description => _description;
        
        public Bindable<string> Title => _title;
        
        public Bindable<Texture2D> Icon => _icon;

        public Bindable<int> IndexInHand => _indexInHand;

        public event Action<ICardModel> Played;
        public event Action<ICardModel> Destroyed;

        public CardModel(int health, int attack, int mana,
            string description, string title, Texture2D icon)
        {
            var data = new DragonDataEnvironment();
            _health = data.GetValue("UnityMVVM." + nameof(Health), health);
            _attack = data.GetValue("UnityMVVM." + nameof(Attack), attack);
            _mana = data.GetValue("UnityMVVM." + nameof(Mana), mana);
            _indexInHand = data.GetValue<int>("UnityMVVM." + nameof(IndexInHand));
            _description = data.GetReferenceValue("UnityMVVM." + nameof(Description), defaultValue: description);
            _title = data.GetReferenceValue("UnityMVVM." + nameof(Title), defaultValue: title);
            _icon = data.GetReferenceValue("UnityMVVM." + nameof(Icon), defaultValue: icon);
        }
        
        public void Play()
        {
            Played?.Invoke(this);
        }

        public void SetHealth(int health)
        {
            _health.Value = health;
        }

        public void SetAttack(int attack)
        {
            _attack.Value = attack;
        }

        public void SetMana(int mana)
        {
            _mana.Value = mana;
        }

        public void SetDescription(string desc)
        {
            _description.Value = desc;
        }

        public void SetTitle(string title)
        {
            _title.Value = title;
        }

        public void SetIcon(Texture2D icon)
        {
            _icon.Value = icon;
        }

        public void SetIndexInHand(int i)
        {
            _indexInHand.Value = i;
        }

        public void Destroy()
        {
            Destroyed?.Invoke(this);
        }
    }
}
