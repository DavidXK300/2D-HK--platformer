using System.Net.Http.Headers;
using Unity.Cinemachine;
using UnityEngine;

public class Camera : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private CinemachineCamera vCam;

    private CinemachineConfiner2D confiner;


    void Awake() 
    {
        confiner = vCam.GetComponent<CinemachineConfiner2D>();
    }

    public void setConfiner(Collider2D confine)
        
    {
        confiner.BoundingShape2D = confine;
    }

}
