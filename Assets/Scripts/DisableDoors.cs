using UnityEngine;

public class DisableDoors : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField ] public GameObject Enter;
    [SerializeField ]public  GameObject exit;

    public Animator EnterAnim;
    public Animator ExitAnim;


    private void Awake()
    {
        EnterAnim = Enter.GetComponent<Animator>();
        ExitAnim = exit.GetComponent<Animator>();
    }

    public void DisableDoor(GameObject door)
    {
        door.SetActive(false);

    }
}
