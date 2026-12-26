using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Dreamteck.Splines;
using UnityEngine.UI;

public class player : MonoBehaviour
{
    public Animator PlayerAnim;
    public Animator DoorAnim;
    public Animator GaugeAnim;
    public SplineFollower spline;
    public GameObject taptostart;
    public GameObject plus2Text;
    public GameObject plus5Text;
    public GameObject plus10Text;
    public GameObject minus10Text;
    public GameObject minus2Text;
    public GameObject minus5Text;
    public GameObject plus20Text;
    public GameObject minus20Text;
    public GameObject[] Dresses;
    public GameObject[] zodiacChose;
    public ParticleSystem goodParticle;
    public ParticleSystem badParticle;
    // public ParticleSystem DressChangeParticle;
    public ParticleSystem levelCompleteParticle;
    public Text Cash;
    public TextMesh statusText;
    public Image gaugeImg;
    public int TotalCash;
    public int levelCash;
    public bool isCash;
    public bool allBody;
    public bool firsttouch;
    bool isComplete = false;
    bool playerlvl = false;
    bool isSagittarius ,isLeo ,isVirgo,isAquarius,isGemini,isPisces;
    bool isAries,isLibra, isScorpio,isCapricorn;
    public float startpoint;
    public float yvalue;
    private float mousex;
    private Vector3 direction;
    public int currentLvl;

    void Start()
    {
        playerlvl = false;
        currentLvl = PlayerPrefs.GetInt("level");
        Debug.Log("level number " + currentLvl);
        mousex = 0;
        isComplete = false;
        firsttouch = true;
        isLeo = false; isSagittarius = false; isVirgo = false;
        isAquarius = false; isGemini = false; isPisces = false;
        isAries =false; isLibra = false; 
        isCapricorn = false; isScorpio = false;
        levelCash = 0;
        yvalue = transform.localPosition.y;
        spline.followSpeed = 0;
        gaugeImg.fillAmount = 0;
        goodParticle.Stop();
        badParticle.Stop();
        levelCompleteParticle.Stop();
        GaugeAnim.SetBool("Danger", false);
        GaugeAnim.SetBool("Max", false);
        for(int i = 0;i<Dresses.Length-1;i++){
            if(i==0)
            {
                Dresses[i].SetActive(true);
            }
            else
            {
                Dresses[i].SetActive(false);
            }
        }
        gaugeImg.fillAmount = 0.01f;
    }
    public void PlayGame()
    {
        mousex = 0;
        startpoint = Input.mousePosition.x;
        PlayerAnim.SetBool("walk", true);
        taptostart.SetActive(false);
        firsttouch = false;
        statusText.text = "Neutral";
        statusText.color = Color.cyan;
        gaugeImg.color = Color.cyan;
        gaugeImg.fillAmount = 0.01f;
        levelCash = 1;
        Debug.Log("play game");
        spline.enabled = true;
        spline.followSpeed = 4;
        taptostart.SetActive(false);
        firsttouch = false;
    }
    void Update()
    {
        //if (Input.GetMouseButton(0) && !isComplete)
        //{
        //    PlayerAnim.SetFloat("Speed", 1.0f);
        //    mousex = Input.GetAxis("Mouse X") * 3f * Mathf.Deg2Rad;
        //    // Debug.Log(mousex);
        //    mousex = Mathf.Clamp(mousex, -3f, 3f);
        //    direction += new Vector3(mousex, 0, 0);
        //    direction = new Vector3(Mathf.Clamp(direction.x, -3f, 3f), 0, 0);
        //    spline.motion.offset = direction;

        //}
#if UNITY_ANDROID
        if (Input.touchCount > 0 && !isComplete)
        {
            Touch touch = Input.GetTouch(0);
            // Move the cube if the screen has the finger moving.
            if (touch.phase == TouchPhase.Moved)
            {
                PlayerAnim.SetBool("walk", true);
                spline.enabled = true;
                mousex = Input.GetAxis("Mouse X") * 5f * Mathf.Deg2Rad;
                spline.followSpeed = 4;
                taptostart.SetActive(false);
                firsttouch = false;
                mousex = Mathf.Clamp(mousex, -3f, 3f);
                direction += new Vector3(mousex, 0, 0);
                direction = new Vector3(Mathf.Clamp(direction.x, -3f, 3f), 0, 0);
                spline.motion.offset = direction;
            }
        }
#endif
#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0) && firsttouch && !isComplete)
        {
            mousex = 0;
            startpoint = Input.mousePosition.x;
            spline.enabled = true;
            PlayerAnim.SetBool("walk", true);
            taptostart.SetActive(false);
            firsttouch = false;
            spline.followSpeed = 4;
            statusText.text = "Neutral";
            statusText.color = Color.cyan;
            gaugeImg.color = Color.cyan;
            gaugeImg.fillAmount = 0.01f;
            levelCash = 1;
        }
        if (Input.GetMouseButton(0)&& !isComplete)
        {
            PlayerAnim.SetBool("walk", true);
            mousex = Input.GetAxis("Mouse X") * 5f * Mathf.Deg2Rad;
            mousex = Mathf.Clamp(mousex, -3f, 3f);
            direction += new Vector3(mousex, 0, 0);
            direction = new Vector3(Mathf.Clamp(direction.x, -3f, 3f), 0, 0);
            spline.motion.offset = direction;
        }

#endif

        if (!isComplete)
        {
            if(levelCash< 0)
            {
                PlayerPrefs.SetInt("ChangeDress", 0);
                statusText.text = "Neutral";
                statusText.color = Color.cyan;
                gaugeImg.color = Color.cyan;
                gaugeImg.fillAmount = 0.02f;
                PlayerPrefs.SetInt("ChangeDress", 0);
                GaugeAnim.SetBool("Danger",true);
                if (levelCash <= -10)
                {
                    StartCoroutine(GameFinishWait());
                } 
            }  
            if (levelCash > 0 && levelCash < 100)
            {
                gaugeImg.fillAmount = levelCash * .028f;

                if(gaugeImg.fillAmount<=0.9f && !playerlvl)
                {
                    GaugeAnim.SetBool("Danger", false);
                    PlayerPrefs.SetInt("ChangeDress", 0);
                    statusText.text = "Neutral";
                    statusText.color = Color.cyan;
                    gaugeImg.color = Color.cyan;
                  
                }
                if(gaugeImg.fillAmount== 1 && !playerlvl)
                {
                    gaugeImg.fillAmount = 0.05f;

                    if(isSagittarius)
                    {
                        statusText.text = "Sagittarius";
                        statusText.color = Color.blue;
                        gaugeImg.color = Color.blue;
                        Dresses[9].SetActive(true);
                        Dresses[0].SetActive(false);
                        //StartCoroutine(DressChangeWait());
                    }
                    else if(isLeo)
                    {
                        statusText.text = "Leo";
                        statusText.color = Color.yellow;
                        gaugeImg.color = Color.yellow;
                        Dresses[6].SetActive(true);
                        Dresses[0].SetActive(false);
                        //StartCoroutine(DressChangeWait());
                    }
                    else if(isVirgo)
                    {
                        statusText.text = "Virgo";
                        statusText.color = Color.yellow;
                        gaugeImg.color = Color.yellow;
                        Dresses[12].SetActive(true);
                        Dresses[0].SetActive(false);
                        //StartCoroutine(DressChangeWait());
                    }
                    else if(isAquarius)
                    {
                        statusText.text = "Aquarius";
                        statusText.color = Color.blue;
                        gaugeImg.color = Color.blue;
                        Dresses[4].SetActive(true);
                        Dresses[0].SetActive(false);
                        //StartCoroutine(DressChangeWait());
                    }
                    else if(isGemini)
                    {
                        statusText.text = "Gemini";
                        statusText.color = Color.yellow;
                        gaugeImg.color = Color.yellow;
                        Dresses[5].SetActive(true);
                        Dresses[0].SetActive(false);
                        //StartCoroutine(DressChangeWait());
                    }
                    else if(isPisces)
                    {
                        statusText.text = "Pisces";
                        statusText.color = Color.blue;
                        gaugeImg.color = Color.blue;
                        Dresses[8].SetActive(true);
                        Dresses[0].SetActive(false);
                        //StartCoroutine(DressChangeWait());
                    }
                    else if(isAries)
                    {
                        statusText.text = "Aries";
                        statusText.color = Color.blue;
                        gaugeImg.color = Color.blue;
                        Dresses[1].SetActive(true);
                        Dresses[0].SetActive(false);
                        //StartCoroutine(DressChangeWait());
                    }
                    else if(isLibra)
                    {
                        statusText.text = "Libra";
                        statusText.color = Color.yellow;
                        gaugeImg.color = Color.yellow;
                        Dresses[7].SetActive(true);
                        Dresses[0].SetActive(false);
                        //StartCoroutine(DressChangeWait());
                    }
                    else if(isScorpio)
                    {
                        statusText.text = "Scorpio";
                        statusText.color =Color.magenta;
                        gaugeImg.color = Color.magenta;
                        Dresses[10].SetActive(true);
                        Dresses[0].SetActive(false);
                        //StartCoroutine(DressChangeWait());
                    }
                    else if(isCapricorn)
                    {
                        statusText.text = "Capricorn";
                        statusText.color = Color.blue;
                        gaugeImg.color = Color.blue;
                        Dresses[3].SetActive(true);
                        Dresses[0].SetActive(false);
                        
                        //StartCoroutine(DressChangeWait());
                    }

                    
                    playerlvl = true;
                    levelCash = 1;
                }
            }
        }
    }

    public void OnTriggerEnter(Collider other)
    {

        if (other.gameObject.tag == "GoodItem")
        {
            if(isSagittarius || isAquarius || isPisces|| isAries || isCapricorn){
                StartCoroutine(GoodItemWait());
            }
            else if(isLeo || isVirgo || isGemini || isLibra || isScorpio)
            {
                StartCoroutine(BadItemWait());
            }
        }
        if (other.gameObject.tag == "BadItem")
        {
            if(isLeo || isVirgo || isGemini || isLibra || isScorpio)
            {
                StartCoroutine(GoodItemWait());
            }
            else if(isSagittarius || isAquarius || isPisces || isAries || isCapricorn)
            {
                StartCoroutine(BadItemWait());
                
            }
        }
        if (other.gameObject.tag == "GoodDoor")
        {
            if(isSagittarius || isAquarius || isPisces || isAries || isCapricorn)
            {
                StartCoroutine(GoodDoorWait());
            }
            else if(isLeo || isVirgo || isGemini || isLibra || isScorpio)
            {
                StartCoroutine(BadDoorWait());
            }
        }
        if (other.gameObject.tag == "BadDoor")
        {
            if(isLeo || isVirgo || isGemini || isLibra || isScorpio)
            {
                StartCoroutine(GoodDoorWait());
            }
            else if(isSagittarius || isAquarius || isPisces || isAries || isCapricorn)
            {
                StartCoroutine(BadDoorWait());
            }
        }
        if (other.gameObject.tag == "Virgo")
        {
            isVirgo = true;
            zodiacChose[1].SetActive(true);
        }
        if (other.gameObject.tag == "Aquarius")
        {
            isAquarius = true;
            zodiacChose[0].SetActive(true);
        }
        if(other.gameObject.tag == "Sagittarius")
        {
            isSagittarius= true;
            zodiacChose[0].SetActive(true);
        }
        if(other.gameObject.tag == "Leo")
        {
            isLeo = true;
            zodiacChose[1].SetActive(true);
        }
        if(other.gameObject.tag == "Gemini")
        {
            isGemini = true;
            zodiacChose[1].SetActive(true);
        }
        if(other.gameObject.tag == "Pisces")
        {
            isPisces =true;
            zodiacChose[0].SetActive(true);
        }
        if(other.gameObject.tag == "Aries")
        {
            isAries = true;
            zodiacChose[0].SetActive(true);
        }
        if(other.gameObject.tag == "Libra")
        {
            isLibra =true;
            zodiacChose[1].SetActive(true);
        }
        if(other.gameObject.tag == "Scorpio")
        {
            isScorpio = true;
            zodiacChose[1].SetActive(true);
        }
        if(other.gameObject.tag == "Capricorn")
        {
            isCapricorn= true;
            zodiacChose[0].SetActive(true);
        }


        if (other.gameObject.tag == "Finish")
        {
            StartCoroutine(GameFinishWait());
        }
        if (other.gameObject.tag == "Npc")
        {
            StartCoroutine(NPCWait());
        }
    }
    IEnumerator GoodItemWait()
    {
        if(isSagittarius || isAquarius || isPisces || isAries || isCapricorn)
        {
            goodParticle.Play();
            if (AudioManager.instance)
            {
                AudioManager.instance.Play("power");
            }
        }
        else if(isLeo || isVirgo || isGemini || isLibra || isScorpio)
        {
            badParticle.Play();
        }

        plus2Text.SetActive(true);
        levelCash += 2;
        yield return new WaitForSeconds(.3f);
        //Cash.text = levelCash.ToString();
        plus2Text.SetActive(false);
        goodParticle.Stop();
        badParticle.Stop();
    }
    IEnumerator BadItemWait()
    {
        if(isLeo || isVirgo || isGemini || isLibra || isScorpio)
        {
            goodParticle.Play();
            if (AudioManager.instance)
            {
                AudioManager.instance.Play("power");
            }
        }
        else if(isSagittarius || isAquarius || isPisces || isAries || isCapricorn) 
        {
            badParticle.Play();
        }
        minus2Text.SetActive(true);
        levelCash -= 2;;
        yield return new WaitForSeconds(1.0f);
        minus2Text.SetActive(false);
        badParticle.Stop();
        goodParticle.Stop();
    }
    IEnumerator GoodDoorWait()
    {
        plus20Text.SetActive(true);
        PlayerAnim.SetBool("gate",true);
        levelCash += 20;
        if (AudioManager.instance)
        {
            AudioManager.instance.Play("power");
        }
        yield return new WaitForSeconds(.3f);
        PlayerAnim.SetBool("gate",false);
        plus20Text.SetActive(false);
    }
    IEnumerator BadDoorWait()
    {
        minus20Text.SetActive(true);
        PlayerAnim.SetBool("bad",true);
        levelCash -= 20;
        yield return new WaitForSeconds(.5f);
        PlayerAnim.SetBool("bad",false);
        minus20Text.SetActive(false);
    }
    IEnumerator DressChangeWait()
    {
        Debug.Log("good");
        PlayerAnim.SetBool("gate",true);
        yield return new WaitForSeconds(.3f);
        PlayerAnim.SetBool("gate",false);
    }

    IEnumerator MachineWait()
    {
        plus20Text.SetActive(true);
        levelCash += 20;
        PlayerAnim.SetTrigger("SlotMachineWin");
        yield return new WaitForSeconds(.5f);
        plus20Text.SetActive(false);
    }
    IEnumerator MachineLossWait()
    {
        minus20Text.SetActive(true);
        PlayerAnim.SetTrigger("SlotMachineLose");
        levelCash -= 20;
        yield return new WaitForSeconds(.5f);
        minus20Text.SetActive(false);
    }
  
    IEnumerator GameFinishWait()
    {
        isComplete = true;
        spline.followSpeed = 0;
        gaugeImg.transform.parent.gameObject.SetActive(false);
        statusText.gameObject.SetActive(false);;
        if (playerlvl)
        {
            if(playerlvl)
            {
                DoorAnim.SetTrigger("Open");
            }
            //levelCompleteParticle.Play();
            PlayerAnim.SetBool("win",true);
            //  reached
            UiManager.instance.LevelComplete();
        }
        else
        {
            PlayerAnim.SetBool("lose",true);
            UiManager.instance.playerfail();
        }
        yield return new WaitForSeconds(.2f);
        //game complete 
    }
    IEnumerator NPCWait()
    {
        minus10Text.SetActive(true);
        levelCash -= 10;
        PlayerAnim.SetBool("bad", true);
        yield return new WaitForSeconds(.5f);
        PlayerAnim.SetBool("bad", false);
        minus10Text.SetActive(false);
    }
}