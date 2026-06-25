using GoogleMobileAds.Api;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject menuBar;
    public BannerViewController bannerViewController;
    public InterstitialAdsController interstitialAdsController;
    public AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        menuBar.SetActive(false);
        Time.timeScale = 1f;

        MobileAds.Initialize((InitializationStatus initStatus) =>
        {
            bannerViewController.CreateBannerView();
        });
    }

    public void Home()
    {
        interstitialAdsController.LoadInterstitialAd().SetOnComplete(() =>
        {
            SceneManager.LoadScene(0);

           // Debug.Log("Completed");
        });
    }

    public void OpenMenuBar()
    {
        menuBar.SetActive(true);
        Time.timeScale = 0f; 
        audioSource.enabled = false;
    }
    public void Resume()
    {
        menuBar.SetActive(false);
        audioSource.enabled = true;
        Time.timeScale = 1f;
    }

    public void Restart()
    {
        interstitialAdsController.LoadInterstitialAd().SetOnComplete(() =>
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            Debug.Log("Restarted");
        });
    }
}
