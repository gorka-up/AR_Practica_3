using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsController : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI VerticalPlanesNumber_Text;
    [SerializeField] Slider VerticalPlanesSlider;
    [SerializeField] TextMeshProUGUI HorizontalPlanesNumber_Text;
    [SerializeField] Slider HorizontalPlanesSlider;
    [SerializeField] TextMeshProUGUI TimeNumber_Text;
    [SerializeField] Slider TimeSlider;

    bool occlusion = false;
    public void VerticalPlanesChange()
    {
        VerticalPlanesNumber_Text.text = VerticalPlanesSlider.value.ToString();
        
        PlayerPrefs.SetInt("neededVerticalGems", (int)VerticalPlanesSlider.value);
    }

    public void HorizontalPlanesChange()
    {
        HorizontalPlanesNumber_Text.text = HorizontalPlanesSlider.value.ToString();
        PlayerPrefs.SetInt("neededHorizontalGems", (int)HorizontalPlanesSlider.value);
    }

    public void TimeChange()
    {
        TimeNumber_Text.text = TimeSlider.value.ToString();
        PlayerPrefs.SetInt("time", (int)TimeSlider.value);
    }

    public void OcclusionChange()
    {
        occlusion = !occlusion;
        if (occlusion)
        {
            PlayerPrefs.GetInt("occlusionIsActive", 1);
        }
        else
        {
            PlayerPrefs.GetInt("occlusionIsActive", 0);
        }
    }

    public void ReturnButton()
    {
        SceneManager.LoadScene("Menu");
    }
}
