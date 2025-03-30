///Credit perchik
///Sourced from - http://forum.unity3d.com/threads/receive-onclick-event-and-pass-it-on-to-lower-ui-elements.293642/

namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(RectTransform), typeof(Button))]
    public class DropDownListButton
    {
        public RectTransform rectTransform;
        public Button btn;
#if FALSE // I don't want to replace legacy Text with TMP (lazy)
        public TMPro.TMP_Text txt;
#else
        public Text txt;
#endif
        public Image btnImg;
        public Image img;
        public GameObject gameobject;

        public DropDownListButton(GameObject btnObj)
        {
            gameobject = btnObj;
            rectTransform = btnObj.GetComponent<RectTransform>();
            btnImg = btnObj.GetComponent<Image>();
            btn = btnObj.GetComponent<Button>();
#if FALSE // I don't want to replace legacy Text with TMP (lazy)
            txt = rectTransform.Find("Text").GetComponent<TMPro.TMP_Text>();
#else
            txt = rectTransform.Find("Text").GetComponent<Text>();
#endif
            img = rectTransform.Find("Image").GetComponent<Image>();
        }
    }
}