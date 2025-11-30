using Fusion;
using UnityEngine.UI;
using UnityEngine;
using System;
using System.Collections;
using TMPro;

public class GameUIManager : NetworkBehaviour
{
    [SerializeField] private PlayerHUD playerHUD;
    [SerializeField] private RespawnUI respawnUI;
    public Logger logger;

    private HealthComponent localHealth;
    private Player player;
    private Coroutine respawnTimerCoroutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        
    }
    public override  void Spawned()
    {
       
        StartCoroutine(IE_Init());
    }

    private IEnumerator IE_Init()
    {
        yield return new WaitForSeconds(2f);
        
            PlayerRef localPlayer = Runner.LocalPlayer;
            if(localPlayer != null)
            {
                logger.Log("Local Player Found");

                NetworkObject playerNetworkObj = Runner.GetPlayerObject(localPlayer);
                if(playerNetworkObj != null)
                {
                    logger.Log("Local Player Network Object Found");
                    localHealth = playerNetworkObj.GetComponent<HealthComponent>();
                    player = playerNetworkObj.GetComponent<Player>();
                    if(localHealth != null)
                    {
                        logger.Log("Local Player Health Component Found");
                        localHealth.OnHealthChanged += OnHealthChanged;
                        localHealth.OnDied += OnPlayerDied;
                        localHealth.OnRespawn += OnPlayerRespawned;
                    }
                    else
                    {
                        logger.LogError($"Local Player Health Component Not Found {localHealth}");
                    }

                    if(player != null)
                    {
                        playerHUD.playerNameText.text = player.GetPlayerName();
                    }
                }
                else
                {
                    logger.LogError($"Local Player Network Object Not Found: {playerNetworkObj}");
                }

            }
            
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnHealthChanged(float currentHealth, float maxHealth)
    {
        if(playerHUD != null)
        {
            playerHUD.healthFillBarImage.fillAmount = currentHealth / maxHealth;
        }
    }
    private void OnPlayerDied()
    {
        ShowRespawnUI(true);
    }

    private void OnPlayerRespawned()
    {
        ShowRespawnUI(false);
    }

    private void ShowRespawnUI(bool show)
    {
        if(respawnUI == null) return;

        respawnUI.respawnUIPanel.SetActive(show);

        if (show)
        {
            if (respawnTimerCoroutine != null)
            {
                StopCoroutine(respawnTimerCoroutine);
            }
            respawnTimerCoroutine = StartCoroutine(IE_ResawpnTimerCountDown(localHealth.respawnDelay));
        }
        else
        {
            if (respawnTimerCoroutine != null)
            {
                StopCoroutine(respawnTimerCoroutine);
                respawnTimerCoroutine = null;
            }
        }
    }

    private IEnumerator IE_ResawpnTimerCountDown(float timeLeft)
    {
        while(timeLeft > 0)
        {
            UpdateRespawnTimer(timeLeft);
            yield return new WaitForSeconds(1f);    
            timeLeft -= 1f;
        }

        UpdateRespawnTimer(0);
    }

    private void UpdateRespawnTimer(float timeLeft)
    {
        if(respawnUI != null)
        {
            respawnUI.respawnTimerText.text = $"{Mathf.CeilToInt(timeLeft)}";
        }
    }

    public void UpdatePlayerName(string name)
    {
        playerHUD.playerNameText.text = name;
    }
}

[System.Serializable]
public class PlayerHUD
{
    [Header("GameObject")]
    public GameObject hudUIPanel;

    [Header("Images")]
    public Image healthFillBarImage;

    [Header("Text")]
    public TMP_Text playerNameText;
}

[System.Serializable]
public class RespawnUI
{
    [Header("GameObject")]
    public GameObject respawnUIPanel;

    [Header("Text")]
    public TMP_Text respawnTimerText;
}
