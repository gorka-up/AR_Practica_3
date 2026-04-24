using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] Transform camera;

    [Header("Gems")]
    [SerializeField] GameObject gemPrefab;

    [Header("Info Text")]
    [SerializeField] TextMeshProUGUI missingVerticalPlanes_Text;
    [SerializeField] TextMeshProUGUI missingHorizontalPlanes_Text;
    [SerializeField] TextMeshProUGUI timeCountDown_Text;
    [SerializeField] TextMeshProUGUI missingGems_Text;
    [SerializeField] TextMeshProUGUI gameOver_Text;
    [SerializeField] TextMeshProUGUI win_Text;

    [Header("Occlusion component")]
    [SerializeField] AROcclusionManager occulsion;

    int time = 60;
    int neededVerticalGems = 5;
    int neededHorizontalGems = 5;
    bool occlusionIsActive = true;

    int neededTotalGems;
    int collectedGems;

    public List<Transform> verticalPlanes = new List<Transform>();
    public List<Transform> horizontalPlanes = new List<Transform>();

    bool canStart = false;
    float timer = 1f;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (PlayerPrefs.GetInt("time") != 0) time = PlayerPrefs.GetInt("time");
        if (PlayerPrefs.GetInt("neededVerticalGems") != 0) neededVerticalGems = PlayerPrefs.GetInt("neededVerticalGems");
        if (PlayerPrefs.GetInt("neededHorizontalGems") != 0) neededHorizontalGems = PlayerPrefs.GetInt("neededHorizontalGems");
        //if (PlayerPrefs.GetInt("occlusionIsActive") != 1) occlusionIsActive = false ; else occlusionIsActive = true;

        canStart = false;
        timer = 1f;

        collectedGems = 0;
        neededTotalGems = neededVerticalGems + neededHorizontalGems;

        occulsion.enabled = occlusionIsActive;

        missingVerticalPlanes_Text.gameObject.SetActive(true);
        missingVerticalPlanes_Text.text = "PLANOS VERTICALES: " + verticalPlanes.Count + "/" + neededVerticalGems;
        missingHorizontalPlanes_Text.gameObject.SetActive(true);
        missingHorizontalPlanes_Text.text = "PLANOS HORIZONTALES: " + horizontalPlanes.Count + "/" + neededHorizontalGems;

        timeCountDown_Text.gameObject.SetActive(false);
        missingGems_Text.gameObject.SetActive(false);
        gameOver_Text.gameObject.SetActive(false);
        win_Text.gameObject.SetActive(false);
    }

    void Update()
    {
        if (verticalPlanes.Count >= neededVerticalGems && horizontalPlanes.Count >= neededHorizontalGems)
        {
            StartScreen();
            InstantiateGems();
            while (collectedGems < neededTotalGems || time > 0)
            {
                timer -= Time.time;
                timeCountDown_Text.text = time.ToString();
                missingGems_Text.text = "GEMAS RESTANTES: " + collectedGems + "/" + neededTotalGems;
                
                if (timer <= 0f) 
                { 
                    time--;
                    timer = 1f;
                }
            }
            if (time <= 0)
            {
                GameOverScreen();
            }
            else
            {
                WinScreen();
            }
        }
        else
        {
            foreach (Transform child in camera.GetChild(0))
            {
                if (child.rotation.y > 179 || child.rotation.y < -179)
                {
                    verticalPlanes.Add(child);
                    missingVerticalPlanes_Text.text = "PLANOS VERTICALES: " + verticalPlanes.Count + "/" + neededVerticalGems;
                }
                else
                {
                    horizontalPlanes.Add(child);
                    missingHorizontalPlanes_Text.text = "PLANOS HORIZONTALES: " + horizontalPlanes.Count + "/" + neededHorizontalGems;
                }
            }
        }
    }

    public void ReturnButton()
    {
        if(Time.timeScale != 1) Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }

    public void AddGem()
    {
        collectedGems++;
    }

    private void GameOverScreen()
    {
        missingVerticalPlanes_Text.gameObject.SetActive(false);
        missingHorizontalPlanes_Text.gameObject.SetActive(false);
        timeCountDown_Text.gameObject.SetActive(false);
        missingGems_Text.gameObject.SetActive(false);
        gameOver_Text.gameObject.SetActive(true);
        win_Text.gameObject.SetActive(false);
        Time.timeScale = 0f;
    }

    private void WinScreen()
    {
        missingVerticalPlanes_Text.gameObject.SetActive(false);
        missingHorizontalPlanes_Text.gameObject.SetActive(false);
        timeCountDown_Text.gameObject.SetActive(false);
        missingGems_Text.gameObject.SetActive(false);
        gameOver_Text.gameObject.SetActive(false);
        win_Text.gameObject.SetActive(true);
        Time.timeScale = 0f;
    }

    private void StartScreen()
    {
        missingVerticalPlanes_Text.gameObject.SetActive(false);
        missingHorizontalPlanes_Text.gameObject.SetActive(false);
        timeCountDown_Text.gameObject.SetActive(true);
        missingGems_Text.gameObject.SetActive(true);
        gameOver_Text.gameObject.SetActive(false);
        win_Text.gameObject.SetActive(false);
    }

    private void InstantiateGems()
    {
        if (!canStart)
        {
            Shuffle(verticalPlanes);
            Shuffle(horizontalPlanes);
            int vGems = 0, hGems = 0;
            foreach (Transform t in verticalPlanes)
            {
                if (vGems == neededVerticalGems) break;
                Instantiate(gemPrefab, t.position, t.rotation);
                vGems++;
            }
            foreach (Transform t in horizontalPlanes)
            {
                if (hGems == neededHorizontalGems) break;
                Instantiate(gemPrefab, t.position, t.rotation);
                hGems++;
            }
            canStart = true;
        }
    }

    void Shuffle(List<Transform> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);

            Transform moved = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = moved;
        }
    }
}
