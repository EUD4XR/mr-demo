using System;
using ECARules4All_DLL.Taxonomies.Utils;
using UnityEngine;
using UnityEngine.UI;

public class TestOnGUI : MonoBehaviour
{
    private GameObject button;
    private void Awake()
    {
        /*button = GameObject.Find("ButtonTest");
        if (button == null)
        {
            throw new Exception("ButtonTest not found in the scene");
        }*/
    }

    private void OnGUI()
    {
        /*if (button == null)
        {
            Debug.LogError("ButtonTest not found in the scene");
            return;
        }*/
        if (GUI.Button(new Rect(Screen.width - 110, 10, 100, 30), "disable secchio"))
        {
            var go = GameObject.Find("Secchio");
            // Simulate a click on the button
            EUD4XR_Player_Object.Instance.ForceTriggerExit(go);
            go.SetActive(false);
        }
        
        
    }
}
