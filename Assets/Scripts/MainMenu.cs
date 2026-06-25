using System.Collections;
using System.Collections.Generic;
using GoogleMobileAds.Api;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public Toggle audioIcon;
    private bool isAudioEnabled = true;
    public Image audioToggleImage;
    public Sprite spriteOn;
    public Sprite spriteOff;
    private void Start()
    {
        isAudioEnabled = PlayerPrefs.GetInt("AudioEnabled", 1) == 1;

        AudioListener.volume = isAudioEnabled ? 1f : 0f;
        audioToggleImage.sprite = isAudioEnabled ? spriteOn : spriteOff;
        if (audioIcon != null)
        {
            audioIcon.isOn = isAudioEnabled;
            audioIcon.onValueChanged.AddListener(OnAudioToggleChanged);
        }
        //

    }

    public void OnAudioToggleChanged(bool isOn)
    {
        isAudioEnabled = isOn;
        AudioListener.volume = isAudioEnabled ? 1f : 0f;
        audioToggleImage.sprite = isOn ? spriteOn : spriteOff;
        PlayerPrefs.SetInt("AudioEnabled", isOn ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void ReloadScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void ReloadCurrentScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


}
