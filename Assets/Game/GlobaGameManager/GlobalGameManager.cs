using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Networking;
using UnityEngine.Video;


public class GlobalGameManager : MonoBehaviour
{
    private string jsonUrl = "https://raw.githubusercontent.com/YassirXDEV/JsonLive/main/Live.json";
    public RawImage MainTexture;
    public JsonData dataObject;
    public string Link;
    public bool WillLoadScene;

    void Awake()
    {

    }
 



    public void Call()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            StartCoroutine(CheckJson());
        }else
        {
            OnClose();
        }
    }

    IEnumerator CheckJson()
    {
        using (UnityWebRequest www = UnityWebRequest.Get(jsonUrl))
        {
            Debug.Log("Start Dowl");
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
            {

                OnClose();
                yield return 0;
            }
            else
            {
                string json = www.downloadHandler.text;

               

                dataObject = JsonUtility.FromJson<JsonData>(json);

                if (dataObject.Value == "True")
                {
                    transform.GetChild(0).gameObject.SetActive(true);
                    transform.GetChild(1).gameObject.SetActive(true);
                    GetComponent<Animator>().SetTrigger("Execute");
                    GameObject btn = transform.GetChild(1).GetChild(0).gameObject;
                    if(dataObject.ShowClose == "True")
                    {
                        // showclose button-
                        btn.SetActive(true);
                    }
                    else
                    {
                        // not showclose button-
                        btn.SetActive(false);
                    }
                    Link = dataObject.LinkToGame;
                    
                    UnityWebRequest request = UnityWebRequestTexture.GetTexture(dataObject.InterbuttomImageUrl);
                    yield return request.SendWebRequest();
                    if (request.isDone)
                    {
                        MainTexture.texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
                    }
                 
                }
                else
                {
                    OnClose();
                }


            }
        }

    }

    public class JsonData
    {
        public string Value;
        public string LinkToGame;
        public string InterbuttomImageUrl;
        public string PopUpbuttomImageUrl;
        public string ShowClose;
    }

    public void OpenLink()
    {
        Application.OpenURL(Link);
    }
    
    public void OnClose()
    {
        if (WillLoadScene) {
            SceneManager.LoadScene(1);
        }
        transform.GetChild(0).gameObject.SetActive(false);
        transform.GetChild(1).gameObject.SetActive(false);
        if (PlayerPrefs.GetInt("level") >= 5)
        {
            SceneManager.LoadScene(Random.Range(1, 5));
            // Debug.Log(PlayerPrefs.GetInt("level"));
        }
        else
        {
            if (PlayerPrefs.GetInt("level") == 0)
            {
                PlayerPrefs.SetInt("level", 1);
            }
            SceneManager.LoadScene(PlayerPrefs.GetInt("level", 1));
        }

    }

}
