/// Credit Titinious (https://github.com/Titinious)
/// Sourced from - https://github.com/Titinious/CurlyUI

namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(RectTransform))]
#if FALSE // I don't want to replace legacy Text with TMP (lazy)
    [RequireComponent(typeof(TMPro.TMP_Text))]
#else
    [RequireComponent(typeof(Text))]
#endif
    [AddComponentMenu("UI/Effects/Extensions/Curly UI Text")]
    public class CUIText : CUIGraphic
    {
        public override void ReportSet()
        {
            if (uiGraphic == null)
            {
#if FALSE // I don't want to replace legacy Text with TMP (lazy)
                uiGraphic = GetComponent<TMPro.TMP_Text>();
#else
                uiGraphic = GetComponent<Text>();
#endif
            }

            base.ReportSet();
        }
    }
}