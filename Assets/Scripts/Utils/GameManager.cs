using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Assets")]
    public List<Transform> spawnPoints;
    [SerializeField] Sprite winImage;
    [SerializeField] Sprite loseImage;

    [Header("References")]
    [SerializeField] GameObject enemyPrefab;
    [SerializeField]GameObject wavePanel;
    [SerializeField]GameObject pausePanel;
    [SerializeField] GameObject gameFinishPanel;
    [SerializeField] Image gameFinishImage;

    public static GameManager Instance;


    //Wave Settings
    int currentWave = 1;
    int enemiesAlive = 0;
    [SerializeField]int maxWaves = 3;
    
    
    [HideInInspector]
    public bool isGamePaused=false;
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        wavePanel.SetActive(false);
        pausePanel.SetActive(false);
        Time.timeScale = 1.0f;
        StartWave(currentWave);
        gameFinishPanel.SetActive(false);
    }

    public void StartWave(int wave)
    {
        TextMeshProUGUI waveText = wavePanel.GetComponentInChildren<TextMeshProUGUI>();
        waveText.text = "Starting Wave " + wave;
        StartCoroutine(StartWaveAfterDelay(wave));
    }

    IEnumerator StartWaveAfterDelay(int wave)
    {
        wavePanel.SetActive(true);
        yield return new WaitForSeconds(1f);
        wavePanel.SetActive(false);
        yield return new WaitForSeconds(2f);

        List<Transform> availableSpawns = new List<Transform>(spawnPoints);

        for (int i = 0; i < availableSpawns.Count; i++)
        {
            Transform temp = availableSpawns[i];
            int randomIndex = Random.Range(i, availableSpawns.Count);
            availableSpawns[i] = availableSpawns[randomIndex];
            availableSpawns[randomIndex] = temp;
        }

        int spawnCount = Mathf.Min(wave, availableSpawns.Count);

        enemiesAlive = spawnCount;

        for (int i = 0; i < spawnCount; i++)
        {
            GameObject enemy = Instantiate(enemyPrefab, availableSpawns[i].position, Quaternion.identity);

            
            enemy.GetComponent<EnemyAI>().OnEnemyDeath += EnemyDied;
        }
    }

    void EnemyDied()
    {
        enemiesAlive--;

        if (enemiesAlive <= 0)
        {
            if (currentWave < maxWaves)
            {
                currentWave++;
                StartWave(currentWave);
            }
            else
            {
                EndGame();
            }
        }
    }

    void EndGame()
    {
        Debug.Log("Game Finished!");
        gameFinishImage.sprite = winImage;
        gameFinishPanel.SetActive(true);
       Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
       
    }
    public void GameOver()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        gameFinishImage.sprite = loseImage;
        gameFinishPanel.SetActive(true);
    }

    public void PauseGame()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        isGamePaused = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
       
    }
    public void ResumeGame()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        isGamePaused = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
    }
    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(1);
    }
}
