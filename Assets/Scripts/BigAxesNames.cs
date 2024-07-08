using System;
using UnityEngine;

public class BigAxesNames : MonoBehaviour
{
    public GameObject axes;

    //private bool show = false;
    //private GameObject lastActivator;
    private bool prevShow = true;

    public static BigAxesNames instance;

    private void Awake()
    {
        instance = this;
    }

    private void Update()
    {
        //bool curShow = show || SettingsManager.values.alwaysShowAxes;
        bool curShow = SettingsManager.values.alwaysShowAxes ||
                       TransformPatternWindow.instance.gameObject.activeSelf ||
                       StairCreatorWindow.instance.gameObject.activeSelf;
        if (prevShow != curShow)
        {
            prevShow = curShow;
            axes.SetActive(curShow);
        }
    }

    /*public void SetShow(bool show, GameObject activator)
    {
        if (show)
        {
            this.show = true;
            lastActivator = activator;
        }
        else if (activator == lastActivator)
        {
            this.show = false;
        }
    }*/
}