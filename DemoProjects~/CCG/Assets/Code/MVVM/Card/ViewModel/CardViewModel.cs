using CCG.Models.Hand.Model;
using CCG.MVVM.Card.Model;
using Kekchpek.DragonData;
using UnityEngine;

namespace CCG.MVVM.Card.ViewModel
{
    public class CardViewModel : UnityMVVM.ViewModelCore.ViewModel, ICardViewModel
    {
        
        private readonly ICardModel _card;
        private readonly IHandModel _handModel;

        private readonly Mutable<Vector2> _position;
        private readonly Mutable<float> _rotation;
        private readonly Mutable<bool> _isSelected;
        private readonly Mutable<bool> _isOverBoard;
        
        
        private Vector2 _positionInHand;
        private float _rotationInHand;
        
        public Bindable<Vector2> PositionInHand => _position;
        public Bindable<float> RotationInHand => _rotation;
        public Bindable<int> Health => _card.Health;
        public Bindable<int> Attack => _card.Attack;
        public Bindable<int> Mana => _card.Mana;
        public Bindable<string> Description => _card.Description;
        public Bindable<string> Title => _card.Title;
        public Bindable<Texture2D> Icon => _card.Icon;
        public Bindable<bool> IsSelected => _isSelected;
        public Bindable<bool> IsOverBoard => _isOverBoard;


        public CardViewModel(
            ICardPayload payload,
            IHandModel handModel)
        {
            var data = new DragonDataEnvironment();
            _position = data.GetValue<Vector2>("UnityMVVM." + nameof(PositionInHand));
            _rotation = data.GetValue<float>("UnityMVVM." + nameof(RotationInHand));
            _isSelected = data.GetValue<bool>("UnityMVVM." + nameof(IsSelected));
            _isOverBoard = data.GetValue<bool>("UnityMVVM." + nameof(IsOverBoard));
            _card = payload.Card;
            _handModel = handModel;
            _card.Destroyed += OnCardDestroyed;
            _card.IndexInHand.Bind(UpdateHandPosition);
            _handModel.CardsCount.Bind(UpdateHandPosition);
            _handModel.IsArchPattern.Bind(UpdateHandPosition);
        }

        private void UpdateHandPosition()
        {
            if (_handModel.IsArchPattern.Value)
            {
                var data = CardMath.GetArchTransform(
                    _card.IndexInHand.Value, 
                    _handModel.CardsCount.Value, 
                    _handModel.MaxCardsCount);
                SetPositionAndRotationInHand(data.position, data.angle);
            }
            else
            {
                var data = CardMath.GetRegularTransform(
                    _card.IndexInHand.Value,
                    _handModel.CardsCount.Value);
                SetPositionAndRotationInHand(data.position, data.angle);
            }
        }

        public void OnMouseClickDown()
        {
            _isSelected.Value = true;
        }

        public void OnCardEnterBoard()
        {
            _isOverBoard.Value = true;
        }

        public void OnCardExitBoard()
        {
            _isOverBoard.Value = false;
        }

        public void OnMouseClickUp()
        {
            _isSelected.Value = false;
            if (_isOverBoard.Value)
            {
                _card.Play();
            }
        }

        private void SetPositionAndRotationInHand(Vector2 position, float rotation)
        {
            _positionInHand = position;
            _rotationInHand = rotation;
            if (!_isSelected.Value)
            {
                _position.Value = _positionInHand;
                _rotation.Value = _rotationInHand;
            }
        }

        private void OnCardDestroyed(ICardModel _)
        {
            Destroy();
        }

        protected override void OnDestroyInternal()
        {
            _card.Destroyed -= OnCardDestroyed;
            _card.IndexInHand.Unbind(UpdateHandPosition);
            _handModel.CardsCount.Unbind(UpdateHandPosition);
            _handModel.IsArchPattern.Unbind(UpdateHandPosition);
            base.OnDestroyInternal();
        }
    }
}
