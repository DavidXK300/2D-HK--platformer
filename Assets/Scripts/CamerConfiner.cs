using UnityEngine;

public class CamerConfiner : MonoBehaviour
{
    [SerializeField] private Collider2D roomBounds;

    private void Start()
    {
        if (roomBounds == null)
        {
            Debug.LogError("Room Bounds Collider is not assigned!");
            return;
        }

        if (CamerConfinerProvider.Instance == null)
        {
            Debug.LogError("CamerConfinerProvider could not be found!");
            return;
        }

        CamerConfinerProvider.Instance.SetRoomBounds(roomBounds);
        CamerConfinerProvider.Instance.SetRoomBounds(roomBounds);
    }
}