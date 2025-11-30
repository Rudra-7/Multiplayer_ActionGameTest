using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LoadingScreenManager : MonoBehaviour
{
    public static LoadingScreenManager Instance;
    
    [Header("UI References")]
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private TextMeshProUGUI loadingText;
    [SerializeField] private Slider progressBar;
    [SerializeField] private TextMeshProUGUI progressPercentText;
    
    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        
        HideLoadingScreen();
    }
    
    public void ShowLoadingScreen(string message = "Loading...")
    {
        if(loadingPanel != null)
        {
            loadingPanel.SetActive(true);
            UpdateLoadingText(message);
            UpdateProgress(0f);
        }
    }
    
    public void HideLoadingScreen()
    {
        if(loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
    }
    
    public void UpdateLoadingText(string message)
    {
        if(loadingText != null)
        {
            loadingText.text = message;
        }
    }
    
    public void UpdateProgress(float progress)
    {
        if(progressBar != null)
        {
            progressBar.value = progress;
        }
        
        if(progressPercentText != null)
        {
            progressPercentText.text = $"{Mathf.RoundToInt(progress * 100)}%";
        }
    }
}