using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMovementController : MonoBehaviour
{
    [SerializeField]
    private float speed=1;

    private float gravityModifier=-9.81f;

    //Private Data
    private CharacterInputController characterInputController;
    private Rigidbody rb;
    private Animator anim;
    private bool isRunning;
    private bool reachedGoalLine;
    private Transform endTraget;
    private Transform lookAtEndTraget;
    private bool stretchingHairPhase;

    private void Awake()
    {
        characterInputController = this.GetComponent<CharacterInputController>();
    }
    // Start is called before the first frame update
    void Start()
    {
        anim = this.GetComponent<Animator>();
        rb = this.GetComponent<Rigidbody>();
        startPlay();
    }

    // Update is called once per frame
    void Update()
    {
        //if(canPlay())
        //move();
    }
    private void move()
    {
        if (!reachedGoalLine)
        {
            Vector3 newPos = this.rb.position + characterInputController.getNewPos();
            this.rb.MovePosition(Vector3.MoveTowards(this.rb.position, Vector3.Slerp(this.rb.position, newPos, .7f), 8f));
        }else if (reachedGoalLine)
        {
            Vector3 directionToEndTraget = endTraget.position - this.transform.position;
            directionToEndTraget *= Time.deltaTime * 2f;
            this.transform.position += directionToEndTraget;
            float distanceToEnd = Vector3.Distance(this.transform.position, endTraget.position);
            if (distanceToEnd < 1f &&  !stretchingHairPhase)
            {
                stretchingHairPhase = true;
                anim.SetBool("Run",false);
                //anim.SetTrigger("Dance0");
                anim.SetTrigger("Laying");
                anim.SetTrigger("Dance0");
                print("Yoooooo End");
                this.rb.isKinematic = true;
                //this.transform.GetComponentInChildren<HairController>().resetHair();
                this.transform.localEulerAngles = new Vector3(0, 180, 0);
                Invoke("stretchHair", 3f);
               // transform.localRotation = Quaternion.Lerp(this.transform.rotation, lookAtEndTraget.rotation, 1);
            }
        }
        
    }
    void FixedUpdate()
    {
        //if (isRunning && canPlay())
        //    rb.velocity = (Vector3.forward * speed + Vector3.up * gravityModifier);
        //else
        //    rb.velocity = Vector3.zero;

    }
    private void startPlay()
    {
        //anim.SetBool("Run", true);
    }
    public void updateMovementState(bool currentState)
    {
        isRunning = currentState;
        if (isRunning)//Enable Run Animation
            anim.SetBool("Run", true);
        else //Disable Running Animation
            anim.SetBool("Run", false);
    }
    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.gameObject.CompareTag("Finish"))
    //    {
    //        print("Rechead finish line");
    //        //HairController.instance.resetHair();
    //       // endTraget = other.GetComponent<FinishController>().getFinishTarget();
    //       // lookAtEndTraget= other.GetComponent<FinishController>().getFinishLookAtTarget();
    //        characterInputController.enabled = false;
    //        reachedGoalLine = true;
    //    }
    //    if (other.gameObject.CompareTag("Fail"))
    //    {
    //        GameManager.instance.endPlay();
    //        UiManager.instance.playerLoose();
    //    }
    //}
    //private bool canPlay()
    //{
    //    return GameManager.instance.currentGameState == GameManager.GameState.play;
    //}
    //private void stretchHair()
    //{
    //    HairController.instance.stretchHair();
    //}

}
