using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    [SerializeField] Slider shieldSlider;
    [SerializeField] Image[] lifesImages;
    [SerializeField] TMP_Text scoreText;

    //Menú de Game Over
    [SerializeField] GameObject GOMenu;
    [SerializeField] Button GO_retry;

    public void UpdateSlider(float shield)
    {
        if (shieldSlider != null)
        {

            shieldSlider.value = shield;
        }
        else
        {
            Debug.LogError("PON EL SLIDER BERZAS!!!!");
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GOMenu.SetActive(false);
    }

    public void ShowGO()
    {
        GOMenu.SetActive(true);
        GO_retry.Select();

    }

    public void CambiarEscena(int scene)
    {
        SceneManager.LoadScene(scene);
    }
}
