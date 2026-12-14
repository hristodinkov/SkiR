using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class HeadsetDetector : MonoBehaviour
{
    [SerializeField] private GameObject[] cubes;

    void OnEnable() 
    { 
        InputDevices.deviceConnected += Refresh; 
        InputDevices.deviceDisconnected += Refresh;
        Refresh(default);
     
    }
    void OnDisable() 
    { 
        InputDevices.deviceConnected -= Refresh; 
        InputDevices.deviceDisconnected -= Refresh;
    }

    void Refresh(InputDevice _)
    {
        var devices = new List<InputDevice>();
        InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.HeadMounted, devices);
        print($"Headset detected: {devices.Count > 0}");
        foreach (var cube in cubes) cube.SetActive(devices.Count == 0);
    }
}
