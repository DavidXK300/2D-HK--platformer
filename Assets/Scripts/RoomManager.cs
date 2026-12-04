using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.VFX;

public class RoomManager : MonoBehaviour
{
    
    
    private string currentRoom = "";
    private string CheckpointRoom;
    private string CheckpointSpawnID;
    HashSet<string> EnemyList = new HashSet<string>();
    HashSet<string> BossList = new HashSet<string>();

    [SerializeField] private FadeScene fadeScene;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EnterRoom("", "");

    }

    public void EnterRoom(string sceneName, string spawnID) 
    {

        // Starts a wait for the scene to load before moving the player to the spawn point
        StartCoroutine(Transition(sceneName, spawnID));
    }


    IEnumerator Transition(string sceneName, string spawnID)
    {
        yield return fadeScene.Fade(0, 1f, .5f); // Fade out the current scene)

        if (!string.IsNullOrEmpty(currentRoom)) { // Load the new scene asynchronously waits until the scene is fully loaded before continuing
            yield return SceneManager.UnloadSceneAsync(currentRoom);
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        }
        Scene newScene = SceneManager.GetSceneByName(sceneName);
        if(newScene.IsValid()) 
        {
            SceneManager.SetActiveScene(newScene);
        }
        currentRoom =  SceneManager.GetActiveScene().name;
        SetUpRoom(spawnID);
        yield return fadeScene.Fade(1f, 0f, 1f);
    }

    private void SetUpRoom(string spawnID) 
    {
        SpawnPoint[] spawnPoints = FindObjectsByType<SpawnPoint>();
        SpawnPoint spawntoUse = spawnPoints[0];

        if(!string.IsNullOrEmpty(spawnID)) 
        {
            foreach(SpawnPoint spawnPoint in spawnPoints)
            {
                if (spawnPoint.spawnID == spawnID)
                {
                    spawntoUse = spawnPoint;
                    transform.position = spawntoUse.transform.position;
                    break;
                }
            }
        }
    }

    public void SetCheckpoint(string roomName, string spawnID)
    {
        CheckpointRoom = roomName;
        CheckpointSpawnID = spawnID;
        Debug.Log("Checkpoint set to room: " + CheckpointRoom + ", spawn ID: " + CheckpointSpawnID);
    }

    public bool CheckEnemyDead(string EnemyID) 
    {
     
        return EnemyList.Contains(EnemyID);


    }
    public void AddEnemyToList(string EnemyID)
    {
        EnemyList.Add(EnemyID);
    }

    public void AddBossToList(string BossID)
    {
       BossList.Add(BossID);
    }
    public void clearEnemyList() 
    {
        EnemyList.Clear();
    }
    public bool CheckBossDead(string BossID) 
    
   {

   return BossList.Contains(BossID);

    }
    public void RespawnPlayer(Player2 player)
    {
        if (!string.IsNullOrEmpty(CheckpointRoom) && !string.IsNullOrEmpty(CheckpointSpawnID))
        {
            clearEnemyList();
            EnterRoom(CheckpointRoom, CheckpointSpawnID);
            Debug.Log("Respawning player at checkpoint: " + CheckpointRoom + ", spawn ID: " + CheckpointSpawnID);
            player.ResetThings();

        }
        else
        {
            Debug.LogWarning("No checkpoint set. Cannot respawn player.");
        }
    }
}
