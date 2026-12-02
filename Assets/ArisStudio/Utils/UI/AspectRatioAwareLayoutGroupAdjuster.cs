using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArisStudio.Utils.UI
{
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform))]
    public class AspectRatioAwareLayoutGroupAdjuster : UIBehaviour
    {
        internal enum LayoutGroupProperty
        {
            Padding,
            LeftPadding,
            RightPadding,
            LeftAndRightPadding,
            TopPadding,
            BottomPadding,
            TopAndBottomPadding,
            Spacing
        }

        [SerializeField] internal float minAspectRatio = 20f / 9f;
        [SerializeField] internal float maxAspectRatio = 21f / 9f;

        [SerializeField] internal LayoutGroupProperty layoutGroupProperty;
        [SerializeField] internal float minValue;
        [SerializeField] internal float maxValue;

        private HorizontalOrVerticalLayoutGroup _layoutGroup;
        private RectTransform _rectTransform;
        private Vector2Int _screenSize;

        protected override void Awake()
        {
            base.Awake();
            _rectTransform = GetComponent<RectTransform>();
            _layoutGroup = GetComponent<HorizontalOrVerticalLayoutGroup>();
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            if (_rectTransform == null)
            {
                _rectTransform = GetComponent<RectTransform>();
            }

            if (_layoutGroup == null)
            {
                _layoutGroup = GetComponent<HorizontalOrVerticalLayoutGroup>();
            }

            if (_layoutGroup == null)
            {
                Debug.LogError($"{nameof(AspectRatioAwareLayoutGroupAdjuster)} requires a HorizontalLayoutGroup or VerticalLayoutGroup on the same GameObject.", this);
                return;
            }

            Canvas.preWillRenderCanvases += UpdateBeforeCanvasRender;
            _screenSize = new Vector2Int(Screen.width, Screen.height);
            UpdateProperty();
            LayoutRebuilder.MarkLayoutForRebuild(_rectTransform);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Canvas.preWillRenderCanvases -= UpdateBeforeCanvasRender;
        }

#if UNITY_EDITOR

        protected override void OnValidate()
        {
            base.OnValidate();

            if (_rectTransform == null)
            {
                _rectTransform = GetComponent<RectTransform>();
            }

            if (_layoutGroup == null)
            {
                _layoutGroup = GetComponent<HorizontalOrVerticalLayoutGroup>();
            }

            if (IsActive() && _layoutGroup != null)
            {
                UpdateProperty();
                LayoutRebuilder.MarkLayoutForRebuild(_rectTransform);
            }
        }

#endif

        private void UpdateBeforeCanvasRender()
        {
            var screenSize = new Vector2Int(Screen.width, Screen.height);
            if (screenSize == _screenSize)
            {
                return;
            }

            _screenSize = screenSize;
            UpdateProperty();
            LayoutRebuilder.MarkLayoutForRebuild(_rectTransform);
        }

        private void UpdateProperty()
        {
            if (Screen.height <= 0)
            {
                return;
            }

            var aspectRatio = (float)Screen.width / Screen.height;
            var t = Mathf.InverseLerp(minAspectRatio, maxAspectRatio, aspectRatio);
            var value = Mathf.Lerp(minValue, maxValue, t);

            switch (layoutGroupProperty)
            {
                case LayoutGroupProperty.LeftPadding:
                    SetPadding(left: Mathf.RoundToInt(value));
                    break;
                case LayoutGroupProperty.RightPadding:
                    SetPadding(right: Mathf.RoundToInt(value));
                    break;
                case LayoutGroupProperty.TopPadding:
                    SetPadding(top: Mathf.RoundToInt(value));
                    break;
                case LayoutGroupProperty.BottomPadding:
                    SetPadding(bottom: Mathf.RoundToInt(value));
                    break;
                case LayoutGroupProperty.LeftAndRightPadding:
                    SetPadding(left: Mathf.RoundToInt(value), right: Mathf.RoundToInt(value));
                    break;
                case LayoutGroupProperty.TopAndBottomPadding:
                    SetPadding(top: Mathf.RoundToInt(value), bottom: Mathf.RoundToInt(value));
                    break;
                case LayoutGroupProperty.Padding:
                    var padding = Mathf.RoundToInt(value);
                    SetPadding(left: padding, right: padding, top: padding, bottom: padding);
                    break;
                case LayoutGroupProperty.Spacing:
                    _layoutGroup.spacing = value;
                    break;
            }
        }

        private void SetPadding(int? left = null, int? right = null, int? top = null, int? bottom = null)
        {
            var padding = _layoutGroup.padding;
            _layoutGroup.padding = new RectOffset(
                left ?? padding.left,
                right ?? padding.right,
                top ?? padding.top,
                bottom ?? padding.bottom);
        }
    }
}
