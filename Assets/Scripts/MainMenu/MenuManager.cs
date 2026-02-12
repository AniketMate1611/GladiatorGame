using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance;
    bool isAudioOn = true;
    [SerializeField]AudioMixer audioMixer;
    [SerializeField] TextMeshProUGUI audioButtonText;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        //DontDestroyOnLoad(gameObject);
    }


    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }
    public void QuitGame()
    {
        Application.Quit();
    }

    public void AudioToggle()
    {
        if (isAudioOn)
        {
            isAudioOn = false;
            audioMixer.SetFloat("MasterVolume", -80f); 
            if(audioButtonText != null)
            {
                audioButtonText.text = "Audio : ON";
            }
        }
        else
        {
            isAudioOn = true;
            audioMixer.SetFloat("MasterVolume", -10f);
            if (audioButtonText != null)
            {
                audioButtonText.text = "Audio : OFF";
            }
        }
    }

}
