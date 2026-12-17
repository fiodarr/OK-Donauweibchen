
using System.Collections.Generic;
using UnityEngine;

public class RestSpotManager : MonoBehaviour
{
    public static RestSpotManager Instance;

    public PlayerComponents playerComponents;
    public Transform player;
    public List<BaseEnemy> enemies;

    [SerializeField] private RestSpot lastRestSpot;
    private readonly List<CuttableGrass> grasses = new List<CuttableGrass>();
    private bool isResting = false;

    private void Awake()
    {
        Instance = this;

        CuttableGrass[] sceneGrasses = FindObjectsByType<CuttableGrass>(
            FindObjectsSortMode.None
        );

        foreach (CuttableGrass grass in sceneGrasses)
            RegisterGrass(grass);
    }

    private void Start()
    {
        //playerComponents.inputHandler.ExitRestSpot += ExitRestSpot;
    }

    public void RegisterGrass(CuttableGrass grass)
    {
        if (grass != null && !grasses.Contains(grass))
            grasses.Add(grass);
    }

    public void UnregisterGrass(CuttableGrass grass)
    {
        grasses.Remove(grass);
    }

    public void ActivateRestSpot(RestSpot restSpot)
    {
        restSpot.Activate();

        lastRestSpot = restSpot;

        PlayerPrefs.SetString("LastRestSpot", restSpot.restSpotID);
        PlayerPrefs.Save();
    }

    public void RestAtRestSpot(RestSpot restSpot)
    {
        if (!isResting)
        {
            isResting = true;
            playerComponents.lantern.Refill();

            if (lastRestSpot.upgradeMenu)
                lastRestSpot.upgradeMenu.DeactivateInputListening();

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
            RespawnGrass();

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

    public void FinishResting()
    {
        isResting = false;
        playerComponents.status.FinishRest();
    }

    private void RespawnEnemies()
    {
        foreach (BaseEnemy enemy in enemies)
        {
            if (enemy != null)
                enemy.Respawn();
        }
    }

    private void RespawnGrass()
    {
        for (int i = grasses.Count - 1; i >= 0; i--)
        {
            if (grasses[i] == null)
            {
                grasses.RemoveAt(i);
                continue;
            }

            grasses[i].ResetGrass();
        }
    }

    //TODO: [TODO-3D-047] Fix `RespawnPlayer()` 3D spawn offset (`+ Vector3.up`) and pass full `Vector3` coordinates to `CameraController.SetPosition`.
    // Why: In 2D XY, `lastRestSpot.transform.position + Vector3.up` spawned the player 1 unit "north" beside the rest spot; in 3D, `Vector3.up` is vertical
    // elevation (+Y), dropping the player in mid-air directly onto the 3D rest spot collider! Additionally, `CameraController.SetPosition` currently takes `Vector2`, discarding `.z`.
    // Approach: Add a dedicated `Transform spawnPoint` on `RestSpot` (or offset horizontally on the XZ plane, e.g., `lastRestSpot.transform.position + lastRestSpot.transform.forward * 1.5f`),
    // zero out any residual 3D `Rigidbody` velocity on respawn, and pass the full `Vector3` spawn position to `CameraController.SetPosition(Vector3)`.
    // Dependencies: RestSpot, RestSpot.prefab, CameraController (TODO-3D-007), PlayerController.
    public void RespawnPlayer()
    {
        if (lastRestSpot == null)
            return;

        playerComponents.transform.position =
            lastRestSpot.transform.position + Vector3.up;

        playerComponents.cameraController.SetPosition(lastRestSpot.transform.position);

        playerComponents.status.ResetStatus();
        playerComponents.lantern.RestoreLight();

        RespawnEnemies();
        RespawnGrass();
    }

    public void SetRestSpot(RestSpot restSpot)
    {
        lastRestSpot = restSpot;
    }
}
