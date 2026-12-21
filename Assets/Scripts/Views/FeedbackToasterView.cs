using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Azulon.Collection
{
    public sealed class FeedbackToasterView
    {
        private enum ToastState
        {
            Hidden,
            FadeIn,
            Visible,
            FadeOut
        }

        private readonly CanvasGroup _canvasGroup;
        private readonly TextMeshProUGUI _messageLabel;
        private readonly Image _accentBarImage;
        private readonly float _visibleSeconds;
        private readonly float _fadeSeconds;

        private ToastState _toastState = ToastState.Hidden;
        private float _stateTimer;

        public FeedbackToasterView(GameObject rootObject, float visibleSeconds = 2.2f, float fadeSeconds = 0.25f)
        {
            _canvasGroup = ViewBinding.GetComponentRequired<CanvasGroup>(rootObject);
            _messageLabel = ViewBinding.FindComponent<TextMeshProUGUI>(rootObject.transform, "Message");
            _accentBarImage = ViewBinding.FindComponent<Image>(rootObject.transform, "Accent");
            _visibleSeconds = visibleSeconds;
            _fadeSeconds = fadeSeconds;
            HideImmediate();
        }

        public void Show(string message, Color accentColor)
        {
            _messageLabel.text = message;
            _accentBarImage.color = accentColor;
            _toastState = ToastState.FadeIn;
            _stateTimer = 0f;
            _canvasGroup.alpha = 0f;
        }

        public void Tick(float deltaTime)
        {
            if (_toastState == ToastState.Hidden)
            {
                return;
            }

            _stateTimer += deltaTime;

            switch (_toastState)
            {
                case ToastState.FadeIn:
                    _canvasGroup.alpha = Mathf.Clamp01(_stateTimer / _fadeSeconds);
                    if (_stateTimer >= _fadeSeconds)
                    {
                        _canvasGroup.alpha = 1f;
                        _toastState = ToastState.Visible;
                        _stateTimer = 0f;
                    }

                    break;

                case ToastState.Visible:
                    if (_stateTimer >= _visibleSeconds)
                    {
                        _toastState = ToastState.FadeOut;
                        _stateTimer = 0f;
                    }

                    break;

                case ToastState.FadeOut:
                    _canvasGroup.alpha = 1f - Mathf.Clamp01(_stateTimer / _fadeSeconds);
                    if (_stateTimer >= _fadeSeconds)
                    {
                        HideImmediate();
                    }

                    break;
            }
        }

        private void HideImmediate()
        {
            _toastState = ToastState.Hidden;
            _stateTimer = 0f;
            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = false;
        }
    }
}
