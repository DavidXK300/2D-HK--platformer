using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class BossEnabler : MonoBehaviour
{
    [SerializeField] private Boss boss;

    public GameObject EntryDoor;
    public GameObject ExitDoor;
    Animator Enter;
    Animator leave;
    [SerializeField] public CinemachineCamera entrancecamera;
    RoomManager roomManager;



  
   


    public void Start() 
    {
       
        roomManager = FindAnyObjectByType<RoomManager>();
        Enter = GetComponentInChildren<Animator>(true);
        leave = GetComponentInChildren<Animator>(true);
      
      
    }

    public void FocusEntrance()
    {
        entrancecamera.Priority = 20;
    }

    public void ReturnCameraToPlayer()
    {
        entrancecamera.Priority = 0;
    }

    public bool encounterStarted = false;
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if(encounterStarted) 
        {
            return;
        }
        if(roomManager.CheckBossDead(boss.BossID)) 
        {
            return;
        }
        if(encounterStarted ||!collision.CompareTag("Player"))
        {
            return;
        }
        encounterStarted = true;


       

        EntryDoor.SetActive(true);

        ExitDoor.SetActive(true);
        StartCoroutine(StartBossFight());


        IEnumerator StartBossFight() 
        
        {

            FocusEntrance();

            yield return new WaitForSeconds(3f);

            

            boss.gameObject.SetActive(true);
        
        }



     

    
    }
}
    