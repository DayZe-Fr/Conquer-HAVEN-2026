using UnityEngine;
using UnityEngine.InputSystem;

public class CameraHandler : MonoBehaviour
{
    [SerializeField]
    private Camera _mainCamera;

    [SerializeField]
    private GameObject _camObject;

// aspect stuff
    private const float _aspect_ratio = 16f / 10f;

    [SerializeField]
    private float maxXVariance = 1f;
    [SerializeField]
    private float maxYVariance = 1f;
    
    
    void Start()
    {
        
    }

    
    void Update()
    {
        handleDymanicCam();
        AspectUpdate();
    }

    private void AspectUpdate()
    {
        float _prevWidth = Screen.width;
        float _prevHeight = Screen.height;

        float currentAspect = _prevWidth / _prevHeight;
        
        if (currentAspect != _aspect_ratio)
        {
            Screen.SetResolution((int) _prevWidth, (int)(_prevHeight/_aspect_ratio), false);
        }
    }


    public void handleDymanicCam()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();

        float X_01 = mousePos.x / Screen.width;
        float Y_01 = mousePos.y / Screen.height;

        float devianceX = (X_01 -0.5f) * 2f;
        float devianceY = (Y_01 - 0.5f) * 2f;

        float offsetX = devianceX * maxXVariance;
        offsetX = Mathf.Clamp(offsetX, -maxXVariance, maxXVariance);

        float offsetY = devianceY * maxYVariance;
        offsetY = Mathf.Clamp(offsetY, -maxYVariance, maxYVariance);
    
        _camObject.transform.localPosition = new Vector3(
            offsetX,
            offsetY,
            _camObject.transform.localPosition.z
        );
    }
}
