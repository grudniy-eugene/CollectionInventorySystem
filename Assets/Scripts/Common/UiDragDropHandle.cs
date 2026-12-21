using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Azulon.Collection
{
    /// <summary>
    /// Thin EventSystem bridge for drag/drop. Views stay plain C#; this only relays pointer events.
    /// </summary>
    public sealed class UiDragDropHandle : MonoBehaviour,
        IBeginDragHandler,
        IDragHandler,
        IEndDragHandler,
        IDropHandler
    {
        private Func<bool> _canBeginDrag;
        private Func<object> _getPayload;
        private Action<object> _onDropPayload;
        private Action _onDragEndedWithoutDrop;
        private Canvas _rootCanvas;
        private RectTransform _ghostRect;
        private Image _ghostImage;
        private bool _dragActive;
        private bool _droppedOnTarget;

        public static object ActivePayload { get; private set; }
        public static UiDragDropHandle ActiveSource { get; private set; }

        public void Configure(
            Func<bool> canBeginDrag,
            Func<object> getPayload,
            Action<object> onDropPayload,
            Action onDragEndedWithoutDrop = null)
        {
            _canBeginDrag = canBeginDrag;
            _getPayload = getPayload;
            _onDropPayload = onDropPayload;
            _onDragEndedWithoutDrop = onDragEndedWithoutDrop;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_canBeginDrag == null || !_canBeginDrag())
            {
                return;
            }

            object payload = _getPayload?.Invoke();
            if (payload == null)
            {
                return;
            }

            _dragActive = true;
            _droppedOnTarget = false;
            ActivePayload = payload;
            ActiveSource = this;
            EnsureGhost();
            UpdateGhostPosition(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_dragActive)
            {
                return;
            }

            UpdateGhostPosition(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!_dragActive)
            {
                return;
            }

            bool wasDropped = _droppedOnTarget;
            ClearDragState();
            if (!wasDropped)
            {
                _onDragEndedWithoutDrop?.Invoke();
            }
        }

        public void OnDrop(PointerEventData eventData)
        {
            if (ActiveSource == null || ActivePayload == null || ActiveSource == this)
            {
                return;
            }

            ActiveSource._droppedOnTarget = true;
            _onDropPayload?.Invoke(ActivePayload);
        }

        private void EnsureGhost()
        {
            if (_rootCanvas == null)
            {
                _rootCanvas = GetComponentInParent<Canvas>();
            }

            if (_ghostRect != null || _rootCanvas == null)
            {
                if (_ghostRect != null)
                {
                    _ghostRect.gameObject.SetActive(true);
                }

                return;
            }

            GameObject ghostObject = new GameObject("DragGhost", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            ghostObject.transform.SetParent(_rootCanvas.transform, false);
            _ghostRect = ghostObject.GetComponent<RectTransform>();
            _ghostRect.sizeDelta = new Vector2(72f, 72f);
            _ghostImage = ghostObject.GetComponent<Image>();
            _ghostImage.raycastTarget = false;
            CanvasGroup group = ghostObject.GetComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.alpha = 0.85f;

            ItemDefinition item = ActivePayload as ItemDefinition;
            if (item != null && item.Icon != null)
            {
                _ghostImage.sprite = item.Icon;
                _ghostImage.color = Color.white;
            }
            else
            {
                _ghostImage.sprite = null;
                _ghostImage.color = new Color(1f, 0.92f, 0.45f, 0.7f);
            }
        }

        private void UpdateGhostPosition(PointerEventData eventData)
        {
            if (_ghostRect == null || _rootCanvas == null)
            {
                return;
            }

            RectTransform canvasRect = _rootCanvas.transform as RectTransform;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvasRect,
                    eventData.position,
                    _rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _rootCanvas.worldCamera,
                    out Vector2 localPoint))
            {
                _ghostRect.localPosition = localPoint;
            }
        }

        private void ClearDragState()
        {
            _dragActive = false;
            ActivePayload = null;
            ActiveSource = null;
            if (_ghostRect != null)
            {
                Destroy(_ghostRect.gameObject);
                _ghostRect = null;
                _ghostImage = null;
            }
        }

        private void OnDisable()
        {
            if (ActiveSource == this)
            {
                ClearDragState();
            }
        }
    }
}
