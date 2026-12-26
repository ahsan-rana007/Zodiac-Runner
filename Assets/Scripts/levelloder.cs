using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class levelloder : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject Loading;
    void Start()
    {
       Loading.SetActive(false);
    }
    public void PlayGame()
    {
        Loading.SetActive(true);
        
    }
}