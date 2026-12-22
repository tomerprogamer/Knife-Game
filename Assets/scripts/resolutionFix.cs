using UnityEngine;

[RequireComponent(typeof(Camera))]
public class AspectRatio : MonoBehaviour
{
    public float targetAspectRatio = 16f / 9f;
    private Camera _camera;
    private int _lastWidth;
    private int _lastHeight;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
        SetCameraAspect();
    }

    private void Update()
    {
        if (Screen.width != _lastWidth || Screen.height != _lastHeight)
        {
            SetCameraAspect();
        }
    }

    private void SetCameraAspect()
    {
        _lastWidth = Mathf.Max(1, Screen.width);
        _lastHeight = Mathf.Max(1, Screen.height);

        float windowAspect = (float)_lastWidth / _lastHeight;
        float scaleHeight = windowAspect / targetAspectRatio;

        Rect rect = _camera.rect;
        if (scaleHeight < 1.0f)
        {
            rect.width = 1.0f;
            rect.height = scaleHeight;
            rect.x = 0f;
            rect.y = (1.0f - scaleHeight) / 2.0f;
        }
        else
        {
            float scaleWidth = 1.0f / scaleHeight;
            rect.width = scaleWidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scaleWidth) / 2.0f;
            rect.y = 0f;
        }
        _camera.rect = rect;
    }
}