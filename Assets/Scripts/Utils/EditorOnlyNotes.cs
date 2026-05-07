using System;
using UnityEngine;

#if UNITY_EDITOR
public class EditorOnlyNotes : MonoBehaviour
{
    [Serializable]
    private struct Note
    {
        public string name;
        [TextArea] public string note;
    }
    
    [SerializeField] private Note[] notes;
}
#endif