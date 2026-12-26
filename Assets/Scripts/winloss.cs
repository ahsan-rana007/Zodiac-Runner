using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class winloss : MonoBehaviour
{
    public GameObject winFX;
    //public ParticleSystem winSlot;

    public void Start()
    {
        //winFX.SetActive(false);
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            winFX.SetActive(true);
            //winSlot.Play();
        }
    }

}
