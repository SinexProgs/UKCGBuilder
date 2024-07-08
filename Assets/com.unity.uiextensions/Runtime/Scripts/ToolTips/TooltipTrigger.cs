using System.Collections;
///Credit Martin Nerurkar // www.martin.nerurkar.de // www.sharkbombs.com
///Sourced from - http://www.sharkbombs.com/2015/02/10/tooltips-with-the-new-unity-ui-ugui/
using UnityEngine.EventSystems;

namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(RectTransform))]
    [AddComponentMenu("UI/Extensions/Tooltip/Tooltip Trigger")]
    public class TooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        [TextArea(5, 10)]
        public string text;

        public enum TooltipPositioningType {
            mousePosition,
            mousePositionAndFollow,
            transformPosition
        }

        [Tooltip("Defines where the tooltip will be placed and how that placement will occur. Transform position will always be used if this element wasn't selected via mouse")]
        public TooltipPositioningType tooltipPositioningType = TooltipPositioningType.mousePosition;

        /// <summary>
        /// This info is needed to make sure we make the necessary translations if the tooltip and this trigger are children of different space canvases
        /// </summary>
        private bool isChildOfOverlayCanvas = false;

        private bool hovered = false;

        public Vector3 offset;

        public float delay
        {
            get => delayField;
            set
            {
                if (value == delayField) return;
                delayField = value;
                delayWFS = new WaitForSeconds(delayField);
            }
        }
        [SerializeField]private float delayField = 0.5f;

        void Start() {
            //attempt to check if our canvas is overlay or not and check our "is overlay" accordingly
            Canvas ourCanvas = GetComponentInParent<Canvas>();
            if (ourCanvas && ourCanvas.renderMode == RenderMode.ScreenSpaceOverlay) {
                isChildOfOverlayCanvas = true;
            }

            delayWFS = new WaitForSeconds(delay);
        }

        /// <summary>
        /// Checks if the tooltip and the transform this trigger is attached to are children of differently-spaced Canvases
        /// </summary>
        public bool WorldToScreenIsRequired
        {
            get
            {
                return (isChildOfOverlayCanvas && ToolTip.Instance.guiMode == RenderMode.ScreenSpaceCamera) ||
                    (!isChildOfOverlayCanvas && ToolTip.Instance.guiMode == RenderMode.ScreenSpaceOverlay);
            }
        }

        private WaitForSeconds delayWFS;

        public void OnPointerEnter(PointerEventData eventData)
        {
            switch (tooltipPositioningType) {
                case TooltipPositioningType.mousePosition:
                    //StartHover(UIExtensionsInputManager.MousePosition + offset, true);
                    StartCoroutine(HoverDelay(UIExtensionsInputManager.MousePosition + offset, true));
                    break;
                case TooltipPositioningType.mousePositionAndFollow:
                    //StartHover(UIExtensionsInputManager.MousePosition + offset, true);
                    StartCoroutine(HoverDelay(UIExtensionsInputManager.MousePosition + offset, true));
                    hovered = true;
                    StartCoroutine(HoveredMouseFollowingLoop());
                    break;
                case TooltipPositioningType.transformPosition:
                    /*StartHover((WorldToScreenIsRequired ? 
                        ToolTip.Instance.GuiCamera.WorldToScreenPoint(transform.position) :
                        transform.position) + offset, true);*/
                    StartCoroutine(HoverDelay((WorldToScreenIsRequired ? 
                        ToolTip.Instance.GuiCamera.WorldToScreenPoint(transform.position) :
                        transform.position) + offset, true));
                    break;
            }
        }

        IEnumerator HoveredMouseFollowingLoop() {
            yield return delayWFS;
            while (hovered) {
                StartHover(UIExtensionsInputManager.MousePosition + offset);
                yield return null;
            }
        }

        public void OnSelect(BaseEventData eventData)
        {
            StartHover((WorldToScreenIsRequired ? 
                ToolTip.Instance.GuiCamera.WorldToScreenPoint(transform.position) :
                        transform.position) + offset, true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            StopHover();
        }

        public void OnDeselect(BaseEventData eventData)
        {
            StopHover();
        }

        public void OnDestroy()
        {
            StopHover();
        }

        public void OnDisable()
        {
            StopHover();
        }

        IEnumerator HoverDelay(Vector3 position, bool shouldCanvasUpdate = false)
        {
            yield return delayWFS;
            if (hovered)
                StartHover(position, shouldCanvasUpdate);
        }
        
        void StartHover(Vector3 position, bool shouldCanvasUpdate = false)
        {
            ToolTip.Instance.SetTooltip(text, position, gameObject, shouldCanvasUpdate);
        }

        void StopHover()
        {
            hovered = false;
            ToolTip.Instance.HideTooltip(gameObject);
        }
    }
}
