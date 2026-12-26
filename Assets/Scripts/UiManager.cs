using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UiManager : MonoBehaviour
{
    public static UiManager instance;
    public GameObject winpanel;
    public GameObject losspanel;
   // public GameObject pop;
    public Text levelNo;
    int levelnumber;
    bool isAdShow;
    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        //pop.SetActive(false);
        winpanel.SetActive(false);
        losspanel.SetActive(false);
        isAdShow = false;
        levelnumber = PlayerPrefs.GetInt("levelNo",1);
        levelNo.text = "Level " + levelnumber.ToString();
    }
    public void nextlevel()
    {
        //Ads();
        if (PlayerPrefs.GetInt("level") > 5)
        {
            int levelno = Random.Range(1, 5);
            //
            PlayerPrefs.SetInt("level", PlayerPrefs.GetInt("level") + 1);
            SceneManager.LoadScene(levelno);
        }
        else
        {
            PlayerPrefs.SetInt("level", SceneManager.GetActiveScene().buildIndex + 1);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        ++levelnumber;
        PlayerPrefs.SetInt("levelNo",levelnumber);
    }
    public void restartlevel()
    {
       // Ads();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
   
    public void Ads()
    {
        // AdsManager.instance.showAd(adLocation.LevelComplete);
    }
    public void Vibrations()
    {
        //Vibration.Vibrate(20);
    }

    public void LevelComplete()
    {
        StartCoroutine(onwinpanel());
    }
    IEnumerator onwinpanel()
    {
        yield return new WaitForSeconds(3.5f);
        winpanel.SetActive(true);
        if (AudioManager.instance)
        {
            AudioManager.instance.Play("LevelCom");
            Vibrations();
        }
       //Ads();
    }


    public void playerfail()
    {
       
        StartCoroutine(onlosspanel());
       
    }
    IEnumerator onlosspanel()
    {

        yield return new WaitForSeconds(3f);
        if (AudioManager.instance)
        {
            AudioManager.instance.Play("LevelFail");
            Vibrations();
        }
        losspanel.SetActive(true);
        //Ads();
    }
}
