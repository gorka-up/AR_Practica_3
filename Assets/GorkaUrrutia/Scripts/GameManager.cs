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

    [SerializeField] GameObject start_Button;

    [Header("Occlusion component")]
    [SerializeField] AROcclusionManager occulsiosn;

    int time = 60;
    int neededVerticalGems = 5;
    int neededHorizontalGems = 5;
    bool occlusionIsActive = true;

    int neededTotalGems;
    int collectedGems;

    public int verticalCount;
    public int horizontalCount;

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
        if (PlayerPrefs.GetInt("occlusionIsActive") != 1) occlusionIsActive = false ; else occlusionIsActive = true;

        canStart = false;
        timer = 1f;

        collectedGems = 0;
        neededTotalGems = neededVerticalGems + neededHorizontalGems;

        occulsiosn.enabled = occlusionIsActive;

        missingVerticalPlanes_Text.gameObject.SetActive(true);
        missingVerticalPlanes_Text.text = "PLANOS VERTICALES: " + verticalCount + "/" + neededVerticalGems;
        missingHorizontalPlanes_Text.gameObject.SetActive(true);
        missingHorizontalPlanes_Text.text = "PLANOS HORIZONTALES: " + horizontalCount + "/" + neededHorizontalGems;

        timeCountDown_Text.gameObject.SetActive(false);
        missingGems_Text.gameObject.SetActive(false);
        gameOver_Text.gameObject.SetActive(false);
        win_Text.gameObject.SetActive(false);

        start_Button.SetActive(canStart);
    }

    void FixedUpdate()
    {
        

        if (canStart)
        {
            if (time > 0)
            {
                timer -= Time.deltaTime;
                timeCountDown_Text.text = ""+time;
                missingGems_Text.text = "GEMAS RESTANTES: " + collectedGems + "/" + neededTotalGems;
                
                if (timer <= 0f) 
                { 
                    time--;
                    timer = 1f;
                }
                if (collectedGems >= neededTotalGems)
                {
                    WinScreen();
                }
            }
            if (time <= 0)
            {
                GameOverScreen();
            }

        }
        else
        {
            if (verticalCount <= neededVerticalGems || horizontalCount <= neededHorizontalGems) PlanesCount();
            else start_Button.SetActive(true);
        }
    }

    private void PlanesCount()
    {
        verticalCount = 0;
        horizontalCount = 0;
        foreach (Transform child in camera.GetChild(0))
        {
            if (child.GetComponent<ARPlane>().alignment == UnityEngine.XR.ARSubsystems.PlaneAlignment.Vertical)
            {
                verticalCount++;
                missingVerticalPlanes_Text.text = "VERTICALES: " + verticalCount + "/" + neededVerticalGems;
            }
            else
            {
                horizontalCount++;
                missingHorizontalPlanes_Text.text = "HORIZONTALES: " + horizontalCount + "/" + neededHorizontalGems;
            }
        }
    }

    public void ChangeStart()
    {
        canStart = true;
        StartScreen();
        InstantiateGems();
        start_Button.SetActive(false);
    }


    public void ReturnButton()
    {
        if(Time.timeScale != 1) Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }

    public void AddGem()
    {
        collectedGems++;
        print("add gem :" + collectedGems);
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
        canStart = false;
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
        canStart = false;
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
        int vGems = 0, hGems = 0;
        foreach (Transform child in camera.GetChild(0))
        {
            if (child.GetComponent<ARPlane>().alignment == UnityEngine.XR.ARSubsystems.PlaneAlignment.Vertical)
            {
                if (vGems < neededVerticalGems)
                {
                    Instantiate(gemPrefab, child.position, child.rotation);
                    vGems++;
                }
            }
            else
            {
                if (hGems < neededHorizontalGems)
                {
                    Instantiate(gemPrefab, child.position, child.rotation);
                    hGems++;
                }
            }
        }
    }
}
