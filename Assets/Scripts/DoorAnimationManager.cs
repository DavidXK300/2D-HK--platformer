using UnityEngine;

public class DoorAnimationManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private DisableDoors disabledoors;
    [SerializeField] private GameObject doors;

    public void OnDoorsOpened() 
    
    {
    disabledoors.DisableDoor(doors);
    }
}
