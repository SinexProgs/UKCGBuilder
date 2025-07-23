/// Credit FireOApache 
/// sourced from: http://answers.unity3d.com/questions/1149417/ui-button-onclick-sensitivity-for-high-dpi-devices.html#answer-1197307

/*USAGE:
Simply place the script on A Text control in the scene to display the current PPI / DPI of the screen*/

namespace UnityEngine.UI.Extensions
{
#if FALSE // I don't want to replace legacy Text with TMP (lazy)
    [RequireComponent(typeof(TMPro.TMP_Text))]
#else
    [RequireComponent(typeof(Text))]
#endif
    [AddComponentMenu("UI/Extensions/PPIViewer")]
    public class PPIViewer : MonoBehaviour
    {
#if FALSE // I don't want to replace legacy Text with TMP (lazy)
        private TMPro.TMP_Text label;
#else
        private Text label;
#endif

        void Awake()
        {
#if FALSE // I don't want to replace legacy Text with TMP (lazy)
            label = GetComponentInChildren<TMPro.TMP_Text>();
#else
            label = GetComponentInChildren<Text>();
#endif
        }

        void Start()
        {
            if (label != null)
            {
                label.text = "PPI: " + Screen.dpi.ToString();
            }
        }
    }
}