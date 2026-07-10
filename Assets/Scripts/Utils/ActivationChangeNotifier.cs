using UnityEngine;
using UnityEngine.Events;

public class ActivationChangeNotifier : MonoBehaviour
{
    public UnityAction<bool> OnChange;

    private void OnEnable()
    {
        OnChange?.Invoke(true);
    }

    private void OnDisable()
    {
        OnChange?.Invoke(false);
    }
}