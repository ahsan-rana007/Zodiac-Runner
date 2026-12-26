using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class levelnum : MonoBehaviour
{
    public Text levelnum1;
    public Text levelnum2;
    void Start()
    {

    }
        
    void Update()
    {
      //  levelnum1.text = (SceneManager.GetActiveScene().buildIndex).ToString();
     //   levelnum2.text= (SceneManager.GetActiveScene().buildIndex + 1).ToString();
        levelnum1.text = (PlayerPrefs.GetInt("level")).ToString();
        levelnum2.text= (PlayerPrefs.GetInt("level") + 1).ToString();
    }
}
