using UnityEngine;
using UnityEngine.SceneManagement;



public class CheckPoint : MonoBehaviour
{
    public Player2 player;
    public string thingname;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("Checkpoint reached!");
            player = other.gameObject.GetComponent<Player2>();
            FindAnyObjectByType<RoomManager>().SetCheckpoint(gameObject.scene.name, thingname);

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
