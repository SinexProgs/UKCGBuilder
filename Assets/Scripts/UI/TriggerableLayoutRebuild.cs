using UnityEngine;
using UnityEngine.UI;

public class TriggerableLayoutRebuild : MonoBehaviour
{
    public RectTransform rectTransform;
    
    private bool rebuild;

    void OnValidate()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    
    void LateUpdate()
    {
        if (rebuild)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
            rebuild = false;
        }
    }

    public void MarkForRebuild() => rebuild = true;
}
