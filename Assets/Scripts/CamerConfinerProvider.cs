
using UnityEngine;
using Unity.Cinemachine;

public class CamerConfinerProvider : MonoBehaviour
{
    public static CamerConfinerProvider Instance { get; private set; }

    private CinemachineConfiner2D confiner;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("Multiple PersistentCameraBounds instances found!");
            return;
        }

        Instance = this;

        confiner = GetComponent<CinemachineConfiner2D>();

        if (confiner == null)
        {
            Debug.LogError("Cinemachine Confiner 2D is missing!");
        }
    }

    public void SetRoomBounds(Collider2D bounds)
    {
        if (bounds == null)
        {
            Debug.LogError("Room bounds are missing!");
            return;
        }

        if (confiner == null)
        {
            Debug.LogError("Confiner reference is missing!");
            return;
        }

        confiner.BoundingShape2D = bounds;

        confiner.InvalidateBoundingShapeCache();

        Debug.Log("Camera bounds updated to: " + bounds.name);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
