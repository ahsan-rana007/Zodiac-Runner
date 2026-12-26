using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class reached : MonoBehaviour
{
    public static reached instance;
    public GameObject sliderholder;
    public Animator a1;
    public Slider s1;
    public GameObject finalline;
    public GameObject winpanel;
    public GameObject losspanel;
    public GameObject pop;
    public GameObject pop1;

    public bool isCash;
    public bool a;
    // Start is called before the first frame update
    void Start()
    {

        pop.SetActive(false);
        pop1.SetActive(false);
        winpanel.SetActive(false);
        losspanel.SetActive(false);
        a = true;
        a1 = GetComponentInChildren<Animator>();
        //a1 = GetComponent<Animator>();
        //s1.maxValue = Vector3.Distance(transform.position, finalline.transform.position);
    }

    // Update is called once per frame
    void Update()
    {
        if (a)
        {
            //s1.value = s1.maxValue - Vector3.Distance(transform.position, finalline.transform.position);
        }

      
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("goal"))
        {
            a = false;
            //a1.SetBool("runDefault", false);
            //a1.SetBool("final_pose",true);
            sliderholder.SetActive(false);
            //a1.SetFloat("Speed", 0.0f);
            a1.SetBool("happywalk", false);
            a1.SetBool("sadwalk", false);
            a1.SetBool("idle", true);
         
                StartCoroutine(onwinpanel());
        }

        //if (other.gameObject.tag == "goal") {
        //    playerfail();
        //}
       

    }

    IEnumerator onwinpanel()
    {
        yield return new WaitForSeconds(0.5f);
        pop.SetActive(true);
        pop1.SetActive(true);

        //camera.GetComponent<camera>().on = true;
        yield return new WaitForSeconds(1f);
        winpanel.SetActive(true);
        if (AudioManager.instance)
        {
            AudioManager.instance.Play("levelcom");
            //ui.instance._privacyPolicy.SetActive(true);
            UiManager.instance.Vibrations();
        }
    }


    public void playerfail()
    {
        StartCoroutine(onlosspanel());
        if (AudioManager.instance)
        {
            AudioManager.instance.Play("levelfail");
            UiManager.instance.Vibrations();
        }
    }
    IEnumerator onlosspanel()
    {

        yield return new WaitForSeconds(2);
        losspanel.SetActive(true);
    }

   
}
