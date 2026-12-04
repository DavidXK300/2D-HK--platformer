using UnityEngine;

public class BossStateMachine : StateMachine
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Boss bossRef { get; private set;}

    public Intro introState { get; private set; }
    public BossWalk walkState { get; private set; }

    public IdleState idleState { get; private set; }

    public RangedAttack rangeState { get; private set; }
    public Rigidbody2D RB { get; private set; }
    public Animator animator;

    public BossCombatLogic combat { get; private set; }

    public BossDeath deathState { get; private set; }
    protected virtual string AnimationBool => null;


    [SerializeField] public DisableDoors disabledoors;
    public RoomManager roomManager { get; private set; }




    private void Awake()
    {
        bossRef = GetComponent<Boss>();
        RB = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>(true);
        introState = new Intro(this, "Intro");
        walkState = new BossWalk(this, "Walk");
        idleState = new IdleState(this, "Idle");
        rangeState = new RangedAttack(this, "RangeAttack");
        deathState = new BossDeath(this, "BossDeath");
        combat = GetComponent<BossCombatLogic>();
        roomManager = FindAnyObjectByType<RoomManager>();



        Debug.Log("StateMachine Animator: " + animator.gameObject.name);
        Debug.Log("Boss Animator: " + (bossRef.animator != null
            ? bossRef.animator.gameObject.name
            : "NULL"));

    }


    
   
    protected override BaseState GetInitialState()
    {
        return introState;
    }

    public void OnAnimationFinished()
    {
        currentState?.OnAnimationFinished();
    }
    // Update is called once per frame

}
