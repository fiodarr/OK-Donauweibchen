using System.Collections.Generic;
using UnityEngine;

public class RestSpotManager : MonoBehaviour
{
    public static RestSpotManager Instance;

    public PlayerComponents playerComponents;
    public Transform player;
    public List<BaseEnemy> enemies;
    [SerializeField] private RestSpot lastRestSpot;
    private bool isResting = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        //playerComponents.inputHandler.ExitRestSpot += ExitRestSpot;
    }

    public void ActivateRestSpot(RestSpot restSpot)
    {
        restSpot.Activate();

        lastRestSpot = restSpot;

        PlayerPrefs.SetString("LastRestSpot", restSpot.restSpotID);
        PlayerPrefs.Save();
    }

    // Called when the player interacts with a RestSpot.
    public void RestAtRestSpot(RestSpot restSpot)
    {
        if(!isResting){
            isResting = true;
            playerComponents.lantern.Refill();
            if (lastRestSpot.upgradeMenu)
            {
                lastRestSpot.upgradeMenu.DeactivateInputListening();
            }
            ActivateRestSpot(restSpot);
            restSpot.HideInteractPrompt();
            playerComponents.status.Rest();
            GameManager.Instance.SetState(GameState.RestSpot);
            restSpot.ShowEndRestPrompt();
            if (restSpot.upgradeMenu)
            {
                restSpot.upgradeMenu.ActivateInputListening();
                restSpot.upgradeMenu.ShowOpenHint();
                restSpot.upgradeMenu.OnMenuOpen += restSpot.HideEndRestPrompt;
                restSpot.upgradeMenu.OnMenuClose += restSpot.ShowEndRestPrompt;
            }
            else
            {
                playerComponents.inputHandler.SavepointExitPressed += ExitRestSpot;
            }
        }
    }

    public void ExitRestSpot()
    {
        if (isResting)
        {
            FinishResting();
            RespawnEnemies();
            lastRestSpot.HideEndRestPrompt();
            lastRestSpot.ShowInteractPrompt();
            if (lastRestSpot.upgradeMenu)
            {
                lastRestSpot.upgradeMenu.DeactivateInputListening();
                lastRestSpot.upgradeMenu.HideOpenHint();
                lastRestSpot.upgradeMenu.OnMenuOpen -= lastRestSpot.HideEndRestPrompt;
                lastRestSpot.upgradeMenu.OnMenuClose -= lastRestSpot.ShowEndRestPrompt;
            }
            else
            {
                playerComponents.inputHandler.SavepointExitPressed -= ExitRestSpot;
            }
            GameManager.Instance.SetState(GameState.Gameplay);
        }
    }

    // Called when the player finishes resting and stands up.
    public void FinishResting()
    {
        isResting = false;
        playerComponents.status.FinishRest();
    }


    private void RespawnEnemies()
    {
        foreach (BaseEnemy enemy in enemies)
        {
            enemy.Respawn();
            Debug.Log("res");
        }
        
    }

    public void RespawnPlayer()
    {
        if (lastRestSpot == null) return;

        playerComponents.transform.position =
            lastRestSpot.transform.position + Vector3.up;
        playerComponents.cameraController.SetPosition(lastRestSpot.transform.position);

        playerComponents.status.ResetStatus();
        playerComponents.lantern.RestoreLight();
        RespawnEnemies();
    }

    public void SetRestSpot(RestSpot restSpot)
    {
        lastRestSpot = restSpot;
    }
}