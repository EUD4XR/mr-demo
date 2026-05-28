using System;
using TMPro;
using UnityEngine;

public class FingerstrengthText : MonoBehaviour
{
    public OVRHand rightHand;
    private TextMeshPro _textMesh;
    // public AudioSource audioSource;
    
    private void Start()
    {
        _textMesh = GetComponent<TextMeshPro>();
    }

    public  float thrIndex = 0.4f;
    public  float thrMiddle = 0.2f;
    // public  float thrAnular = 0f;
    // public float thrPinky = 0f;

    // Update is called once per frame
    void Update()
    {
        if (_textMesh == null)
        {
            Debug.LogError("DDD TextMeshPro component not found on this GameObject.");
            return;
        }

        float indexStrength = rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Index);
        float middleStrength = rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Middle);
        float ringStrength = rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Ring);
        float pinkyStrength = rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Pinky);

        var indexColor = indexStrength > thrIndex ? "green" : "red";
        var middleColor = middleStrength > thrMiddle ? "green" : "red";
        // var anularColor = ringStrength > thrAnular ? "green" : "red";
        // var pinkyColor = pinkyStrength > thrPinky ? "green" : "red";

        if (indexColor == "green" && middleColor == "green")
        {
            // audioSource.Play();
        }
        var text =
            $"finger strengths:\n" +
            $"Ind:<color={indexColor}>{indexStrength}</color>\n" +
            $"Med:<color={middleColor}>{middleStrength}</color>";
            // $"Anu:<color={anularColor}>{ringStrength}</color>\n" +
            // $"Mig:<color={pinkyColor}>{pinkyStrength}</color>";
        _textMesh.text = text;
    }
}