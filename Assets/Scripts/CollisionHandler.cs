using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{

    [SerializeField] float levelLoadDelay = 2f;
    [SerializeField] AudioClip successSFX;
    [SerializeField] AudioClip crashSFX;
    [SerializeField] ParticleSystem successParticles;
    [SerializeField] ParticleSystem crashParticles;

    [Header("UI")]
    [SerializeField] GameObject levelCompletePanel;
    [SerializeField] TextMeshProUGUI currentTimeText;
    [SerializeField] TextMeshProUGUI bestTimeText;
    [SerializeField] GameObject nextButton;
    [SerializeField] GameObject victoryImage;
    [SerializeField] GameObject menuButton;


    AudioSource audioSource;

    bool isControllable = true;
    bool isCollidable = true;

    Timer timer;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        timer = UnityEngine.Object.FindFirstObjectByType<Timer>();
        levelCompletePanel.SetActive(false);
        if (victoryImage) victoryImage.SetActive(false);
        if (menuButton) menuButton.SetActive(false);
    }

    private void Update()
    {
        RespondToDebugKeys();
    }

    void RespondToDebugKeys()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            LoadNextLevel();
        }
        else if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            isCollidable = !isCollidable;

        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (!isControllable || !isCollidable)
        {
            return;
        }

        switch (other.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("Everything is looking good!");
                break;
            case "Finish":
                StartSuccessSequance();
                break;
            default:
                StartCrashSequence();
                break;

        }
    }

    void StartSuccessSequance()
    {
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(successSFX);
        successParticles.Play();
        GetComponent<Movement>().enabled = false;
        ShowLevelCompletePanel();
    }

    void StartCrashSequence()
    {
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(crashSFX);
        crashParticles.Play();
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadLevel", levelLoadDelay);
    }

    void ShowLevelCompletePanel()
    {
        Time.timeScale = 0f;
        timer.enabled = false;
        float elapsedTime = timer != null ? timer.ElapsedTime : 0f;
        float bestTime = PlayerPrefs.GetFloat(SceneManager.GetActiveScene().name + "_BestTime", float.MaxValue);

        if (elapsedTime < bestTime)
        {
            bestTime = elapsedTime;
            PlayerPrefs.SetFloat(SceneManager.GetActiveScene().name + "_BestTime", bestTime);
            PlayerPrefs.Save();
        }

        currentTimeText.text = $"Your Time: {elapsedTime:0.00}s";
        bestTimeText.text = $"Best Time: {bestTime:0.00}s";

        bool isLastLevel = SceneManager.GetActiveScene().buildIndex == SceneManager.sceneCountInBuildSettings - 1;

        if (isLastLevel)
        {
            victoryImage.SetActive(true);
            menuButton.SetActive(true);
            nextButton.SetActive(false);
        }
        else
        {
            victoryImage.SetActive(false);
            menuButton.SetActive(false);
            nextButton.SetActive(true);
        }

        levelCompletePanel.SetActive(true);
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        int nextScene = currentScene + 1;

        if (nextScene == SceneManager.sceneCountInBuildSettings)
        {
            nextScene = 0;
        }

        SceneManager.LoadScene(nextScene);
    }

    void ReloadLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }
    
    public void LoadMainMenu()
    {
    Time.timeScale = 1f;          
    SceneManager.LoadScene("Menu");
    }
}

