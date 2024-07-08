using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BakeSkinnedMesh : MonoBehaviour
{
    public SkinnedMeshRenderer skinnedRenderer;
    public Mesh to;
    public bool buttonBake;

    private void OnValidate()
    {
        if (buttonBake)
        {
            buttonBake = false;
            skinnedRenderer.BakeMesh(to, true);
        }
    }
}
