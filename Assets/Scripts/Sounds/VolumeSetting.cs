using UnityEngine;
using UnityEngine.UI;

public class VolumeSetting : MonoBehaviour
{
    [SerializeField] private Slider slider;           // Min 0, Max 1
    [SerializeField] private string parameterName = "MasterVolume";

    void Start()
    {
        float saved = PlayerPrefs.GetFloat(parameterName, 1f);
        slider.SetValueWithoutNotify(saved);
        Apply(saved);
        slider.onValueChanged.AddListener(Apply);
    }

    void Apply(float value)
    {
        AkUnitySoundEngine.SetRTPCValue(parameterName, value * 100f);
        PlayerPrefs.SetFloat(parameterName, value);
    }
}