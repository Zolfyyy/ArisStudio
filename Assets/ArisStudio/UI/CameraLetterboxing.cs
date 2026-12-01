using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Camera))]
[DisallowMultipleComponent]
public class CameraLetterboxing : MonoBehaviour
{
    private static readonly Vector2 DefaultReferenceResolution = new(1200, 720);

    [SerializeField] private float startLetterboxAspectRatio = 16f / 9f;
    [SerializeField] private float endLetterboxAspectRatio = 21f / 9f;

    [SerializeField] private Vector2 referenceResolution = DefaultReferenceResolution;
    [SerializeField] private float letterboxWidth = 100f;

    private int _lastScreenWidth;
    private int _lastScreenHeight;

    private Camera _camera;

    void Awake()
    {
        _camera = GetComponent<Camera>();
    }

    void OnEnable()
    {
        _lastScreenWidth = Screen.width;
        _lastScreenHeight = Screen.height;

        UpdateViewport();
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        startLetterboxAspectRatio = Mathf.Max(0.01f, startLetterboxAspectRatio);
        endLetterboxAspectRatio = Mathf.Max(startLetterboxAspectRatio, endLetterboxAspectRatio);
        referenceResolution.x = ValidateResolutionValue(referenceResolution.x, DefaultReferenceResolution.x);
        referenceResolution.y = ValidateResolutionValue(referenceResolution.y, DefaultReferenceResolution.y);

        UpdateViewport();
    }

    private static float ValidateResolutionValue(float value, float fallback)
        => float.IsNaN(value) ||
        float.IsInfinity(value) ? fallback : Mathf.Max(0.01f, value);
#endif

    void OnDisable()
    {
        _camera.rect = new(Vector2.zero, Vector2.one);
    }

    void Start()
    {
    }

    void Update()
    {
        if (Screen.width != _lastScreenWidth || Screen.height != _lastScreenHeight)
        {
            _lastScreenWidth = Screen.width;
            _lastScreenHeight = Screen.height;

            UpdateViewport();
        }
    }

    private void UpdateViewport()
    {
        if (referenceResolution.x <= 0 || _lastScreenHeight <= 0)
        {
            return;
        }

        var aspectRatio = (float)_lastScreenWidth / _lastScreenHeight;
        var amt = Mathf.InverseLerp(startLetterboxAspectRatio, endLetterboxAspectRatio, aspectRatio);
        var lbw = Mathf.Lerp(0, letterboxWidth, amt) * (_lastScreenWidth / referenceResolution.x);

        _camera.rect = new Rect(
            new Vector2(lbw * 0.5f / _lastScreenWidth, 0),
            new Vector2((_lastScreenWidth - lbw) / _lastScreenWidth, 1));
    }
}
