using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Audio Setup")]
    public AudioMixer audioMixer;
    private const string MUSIC_VOL_KEY = "MusicVolume";

    void Awake()
    {
        // Pattern Singleton per far sopravvivere l'audio al cambio scena
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Carica il volume salvato in precedenza (o usa 0.75 come default)
        float savedVolume = PlayerPrefs.GetFloat(MUSIC_VOL_KEY, 0.75f);
        SetMusicVolume(savedVolume);
    }

    public void SetMusicVolume(float volume)
    {
        // Converte il volume lineare (0.0 a 1.0) in decibel (logaritmico)
        float dB = volume > 0.001f ? Mathf.Log10(volume) * 20 : -80f;

        // "MusicVol" è il nome del parametro che esporremo nell'AudioMixer
        audioMixer.SetFloat("MusicVol", dB);

        // Salva il parametro per le prossime sessioni
        PlayerPrefs.SetFloat(MUSIC_VOL_KEY, volume);
    }

    public float GetSavedVolume()
    {
        return PlayerPrefs.GetFloat(MUSIC_VOL_KEY, 0.75f);
    }
}