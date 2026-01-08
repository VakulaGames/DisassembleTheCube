using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Scripts.Input
{
    public class MobileCameraInput : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        private Vector2 _direction;
        private bool _isDragging = false;

        public Vector2 Direction => _isDragging ? _direction.normalized : Vector2.zero;

        public void OnPointerDown(PointerEventData eventData)
        {
            _isDragging = true;
            _direction = Vector2.zero; // Сбрасываем при новом касании
        }

        public void OnDrag(PointerEventData eventData)
        {
            _direction = eventData.delta;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _direction = Vector2.zero;
            _isDragging = false;
        }

        // Сбрасываем direction в конце каждого кадра
        private void LateUpdate()
        {
            if (_isDragging)
            {
                _direction = Vector2.zero;
            }
        }
    }
}