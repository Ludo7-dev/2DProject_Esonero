using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    public Slider volumeSlider;

    void Start()
    {
        // Se c'è un AudioManager, imposta lo slider al valore salvato
        if (AudioManager.instance != null)
        {
            volumeSlider.value = AudioManager.instance.GetSavedVolume();
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
    }

    public void SetVolume(float value)
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.SetMusicVolume(value);
        }
    }
}