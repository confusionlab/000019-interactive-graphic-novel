using UnityEngine;

public class FrameRateSetter : MonoBehaviour
{
    void Start()
    {
        Application.targetFrameRate = 60; // or 120 for iPad Pro with ProMotion
    }
}