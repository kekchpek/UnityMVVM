using System;
using System.Collections.Generic;
using System.Linq;
using CCG.MVVM.Card.Model;
using Kekchpek.DragonData;
using UnityEngine;

namespace CCG.Models.Hand.Model
{
    public class HandModel : IHandMutableModel
    {
        private readonly IList<ICardMutableModel> _cards = new List<ICardMutableModel>();

        private readonly Mutable<bool> _isArcPattern;
        private readonly Mutable<int> _cardsCount;

        public event Action<ICardModel> CardRemoved;
        public event Action<ICardModel> CardAdded;
        public int MaxCardsCount => Config.ConfigData.MaxCardsInHand;
        public Bindable<int> CardsCount => _cardsCount;

        public Bindable<bool> IsArchPattern => _isArcPattern;

        public HandModel()
        {
            var data = new DragonDataEnvironment();
            _isArcPattern = data.GetValue("UnityMVVM." + nameof(IsArchPattern), true);
            _cardsCount = data.GetValue<int>("UnityMVVM." + nameof(CardsCount));
        }

        public void AddCard(ICardMutableModel card)
        {
            if (_cards.Count == MaxCardsCount)
            {
                card.Destroy();
                return;
            }

            _cards.Add(card);
            _cardsCount.Value = _cards.Count;
            card.Played += OnCardPlayed;
            card.Destroyed += OnCardDestroyed;
            UpdateCardsIndices();
            CardAdded?.Invoke(card);
        }
        
        private void OnCardPlayed(ICardModel card)
        {
            card.Played -= OnCardPlayed;
            card.Destroyed -= OnCardDestroyed;
            RemoveCard((ICardMutableModel)card);
            card.Destroy();
            Debug.Log("CardPlayed!");
        }
        
        private void OnCardDestroyed(ICardModel card)
        {
            card.Played -= OnCardPlayed;
            card.Destroyed -= OnCardDestroyed;
            RemoveCard((ICardMutableModel)card);
        }

        private void RemoveCard(ICardMutableModel card)
        {
            _cards.Remove(card);
            _cardsCount.Value = _cards.Count;
            CardRemoved?.Invoke(card);
            UpdateCardsIndices();
        }

        private void UpdateCardsIndices()
        {
            var i = 0;
            foreach (var card in _cards)
            {
                card.SetIndexInHand(i++);
            }
        }

        public ICardModel[] GetCards()
        {
            return _cards.Cast<ICardModel>().ToArray();
        }

        public void SwitchCardsPattern()
        {
            _isArcPattern.Value = !_isArcPattern.Value;
        }

        public ICardMutableModel[] GetCardsForMutation()
        {
            return _cards.ToArray();
        }

        public void RemoveAllCards()
        {
            while (_cards.Any())
            {
                RemoveCard(_cards[0]);
            }
        }
    }
}