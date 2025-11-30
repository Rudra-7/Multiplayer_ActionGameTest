using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public static CameraFollow Instance
    {
        get => instance;
        set
        {
            if(value == null)
                instance = null;
            else if( instance == null)
                instance = value;
            else if(instance != value)
            {
                Destroy(value);

            }
        }
    }

    private static CameraFollow instance;
    private Transform targetTransform;


    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if(Instance == this)
        {
            Instance = null;
        }
    }

    void LateUpdate()
    {
        if(targetTransform!=null)
            transform.SetPositionAndRotation(targetTransform.position, targetTransform.rotation);
    }
    
    public void SetTarget(Transform target)
    {
        targetTransform = target;
    }
}
