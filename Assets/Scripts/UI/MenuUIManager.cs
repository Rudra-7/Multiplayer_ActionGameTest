using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Fusion;
using TMPro;
using System.Collections;

public class MenuUIManager : MonoBehaviour
{
    public Logger logger;
    [SerializeField] private MenuUI menuUI;

    private Coroutine errorPopupCoroutine;
    void Awake()
    {
        menuUI.errorPanel.SetActive(false);
        menuUI.hostButton.onClick.AddListener(HostGame);
        menuUI.joinButton.onClick.AddListener(JoinGame);
    }

    private void OnDisable()
    {
        menuUI.hostButton.onClick.RemoveListener(HostGame);
        menuUI.joinButton.onClick.RemoveListener(JoinGame);
    }

    private void HostGame()
    {
        logger.Log("Host Game Button Clicked");
        menuUI.errorPanel.SetActive(true);
        menuUI.errorMessageText.text = "Hosting Game Please Wait ...";
        FusionManager.Instance.StartGame(GameMode.Host);
    }

    private void JoinGame()
    {
        logger.Log("Join Game Button Clicked");
        menuUI.errorPanel.SetActive(true);
         menuUI.errorMessageText.text = "Joining Game Please Wait ...";
        FusionManager.Instance.StartGame(GameMode.Client);
    }

    public void ShowErrorPopup(string message)
    {
        menuUI.errorPanel.SetActive(true);
        menuUI.errorMessageText.text = message;
    }

    public void ShowMenuErrorAndHid(string message)
    {
        menuUI.errorPanel.SetActive(true);
        menuUI.errorMessageText.text = message;
        if(errorPopupCoroutine != null)
        {
            StopCoroutine(errorPopupCoroutine);
            errorPopupCoroutine = null;
        } 
        errorPopupCoroutine = StartCoroutine(IE_HideErrorPopup(5f));

    }

    private IEnumerator IE_HideErrorPopup(float timeLeft)
    {
        while (timeLeft > 0)
        {
            yield return new WaitForSeconds(1f);
            timeLeft -= 1f;
        }
        menuUI.errorPanel.SetActive(false);
    }

}

[System.Serializable]
public class MenuUI
{
    [Header("Game Objects")]
    public GameObject menuPanel;
    public GameObject errorPanel;

    [Header("Buttons")]
    public Button hostButton;
    public Button joinButton;

    [Header("Text")]
    public TMP_Text errorMessageText;
}
