using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class RandomCatWindow : MonoBehaviour
{
    public string URL = "https://cataas.com/cat";
    public string SiteURL = "https://cataas.com/";
    [Space]
    public RawImage image;
    public AspectRatioFitter imageAspectRatio;
    public GameObject loadingImage;
    public Button refreshButton;
    public Button visitButton;
    public Button cancelButton;
    public Text errorText;
    public GameObject errorParent;
    [Space]
    public Texture errorTexture;

    public static RandomCatWindow instance;

    void Awake()
    {
        instance = this;

        refreshButton.onClick.AddListener(RefreshCat);
        visitButton.onClick.AddListener(OpenCatSite);
        cancelButton.onClick.AddListener(Close);

        gameObject.SetActive(false);
    }

    void OpenCatSite()
    {
        Application.OpenURL(SiteURL);
    }

    public void Open()
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
        OpenCatSite();
        #else
        gameObject.SetActive(true);
        if (image.texture == errorTexture)
            RefreshCat();
        #endif
    }
    public void Close() => gameObject.SetActive(false);

    void RefreshCat()
    {
        if (!loadingCat)
            StartCoroutine(DownloadCat());
    }

    bool loadingCat = false;

    IEnumerator DownloadCat()
    {
        loadingImage.SetActive(true);
        loadingCat = true;
        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(URL))
        {
            request.SetRequestHeader("Access-Control-Allow-Credentials", "true");
            request.SetRequestHeader("Access-Control-Expose-Headers", "Content-Length, Content-Encoding");
            request.SetRequestHeader("Access-Control-Allow-Headers", "Access-Control-Allow-Origin, Access-Control-Allow-Headers, Accept, X-Access-Token, X-Application-Name, X-Request-Sent-Time, Content-Type, Access-Control-Request-Method, Access-Control-Request-Headers");
            //request.SetRequestHeader("Access-Control-Allow-Headers", headerInputField.text);
            //request.SetRequestHeader("Access-Control-Allow-Methods", "GET");
            request.SetRequestHeader("Access-Control-Allow-Origin", "*");
            yield return request.SendWebRequest();
            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError || request.result == UnityWebRequest.Result.DataProcessingError)
            {
                image.texture = errorTexture;
                imageAspectRatio.aspectRatio = (float)image.texture.width / (float)image.texture.height;
                errorText.text = request.error;
                errorParent.SetActive(true);
            }
            else
            {
                image.texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
                imageAspectRatio.aspectRatio = (float)image.texture.width / (float)image.texture.height;
                errorParent.SetActive(false);
            }
        }
        loadingImage.SetActive(false);
        loadingCat = false;
    }
}
