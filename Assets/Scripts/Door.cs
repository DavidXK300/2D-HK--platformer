using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Door : MonoBehaviour
{

    [SerializeField] private string targetScene;
   [SerializeField] private string spawnID;

    public void OnTriggerEnter2D(Collider2D collision)
    {

        // Check if the colliding object has a RoomManager component
        RoomManager roomManager = collision.GetComponent<RoomManager>();


        // If the RoomManager component is found, call the EnterRoom method
        if (roomManager != null)
        {
            roomManager.EnterRoom(targetScene, spawnID);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

}
