using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public AudioSource audioSource;
    public Toggle soundToggle;

    void Start()
    {
        bool soundOn = PlayerPrefs.GetInt("Sound", 1) == 1;

        if (soundToggle != null)
        {
            soundToggle.isOn = soundOn;
        }

        audioSource.mute = !soundOn;
    }

    public void ToggleSound()
    {
        if (soundToggle == null)
            return;

        bool soundOn = soundToggle.isOn;

        audioSource.mute = !soundOn;

        PlayerPrefs.SetInt("Sound", soundOn ? 1 : 0);
        PlayerPrefs.Save();
    }
}