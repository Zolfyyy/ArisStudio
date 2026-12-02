using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArisStudio.Utils.UI
{
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform))]
    public class AspectRatioAwareResizer : UIBehaviour, ILayoutSelfController
    {
        internal enum SizeDeltaAxis
        {
            Width,
            Height,
            Both
        }

        [SerializeField] internal float minAspectRatio = 20f / 9f;
        [SerializeField] internal float maxAspectRatio = 21 / 9f;

        [SerializeField] internal Vector2 minSizeDelta;
        [SerializeField] internal Vector2 maxSizeDelta;

        [SerializeField] internal SizeDeltaAxis sizeDeltaAxis = SizeDeltaAxis.Both;

        private DrivenRectTransformTracker _tracker;
        private RectTransform _rectTransform;

        private Vector2Int _screenSize;

        protected override void Awake()
        {
            base.Awake();
            _rectTransform = GetComponent<RectTransform>();
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            Canvas.preWillRenderCanvases += UpdateBeforeCanvasRender;

            LayoutRebuilder.MarkLayoutForRebuild(_rectTransform);
        }

        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();

            if (IsActive())
            {
                LayoutRebuilder.MarkLayoutForRebuild(_rectTransform);
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            Canvas.preWillRenderCanvases -= UpdateBeforeCanvasRender;
            _tracker.Clear();
        }

        private void UpdateBeforeCanvasRender()
        {
            var screenSize = new Vector2Int(Screen.width, Screen.height);
            if (screenSize != _screenSize)
            {
                _screenSize = screenSize;

                if (IsActive())
                {
                    LayoutRebuilder.MarkLayoutForRebuild(_rectTransform);
                }
            }
        }

#if UNITY_EDITOR

        protected override void OnValidate()
        {
            base.OnValidate();

            if (IsActive())
            {
                LayoutRebuilder.MarkLayoutForRebuild(_rectTransform);
            }
        }

#endif

        public void SetLayoutHorizontal()
        {
            UpdateProperties();
        }

        public void SetLayoutVertical()
        {
            UpdateProperties();
        }

        private void UpdateProperties()
        {
            if (_screenSize.y <= 0)
            {
                return;
            }

            var drivenProperties = sizeDeltaAxis switch
            {
                SizeDeltaAxis.Width => DrivenTransformProperties.SizeDeltaX,
                SizeDeltaAxis.Height => DrivenTransformProperties.SizeDeltaY,
                _ => DrivenTransformProperties.SizeDeltaX | DrivenTransformProperties.SizeDeltaY
            };

            _tracker.Clear();
            _tracker.Add(this, _rectTransform, drivenProperties);

            var aspectRatio = (float)_screenSize.x / _screenSize.y;
            var a = Mathf.InverseLerp(minAspectRatio, maxAspectRatio, aspectRatio);
            var sizeDelta = Vector2.Lerp(minSizeDelta, maxSizeDelta, a);

            if (drivenProperties.HasFlag(DrivenTransformProperties.SizeDeltaX))
            {
                _rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, sizeDelta.x);
            }
            if (drivenProperties.HasFlag(DrivenTransformProperties.SizeDeltaY))
            {
                _rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, sizeDelta.y);
            }
        }
    }
}