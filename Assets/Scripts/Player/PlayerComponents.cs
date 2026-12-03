using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerComponents : MonoBehaviour
{
    public PlayerInputHandler inputHandler;
    public PlayerInteractor interactor;
    public PlayerStatus status;
    public PlayerCombat combat;
    public PlayerController controller;
    public Lantern lantern;
    public CameraController cameraController;
    public PlayerUpgrades playerUpgrades;
    public PlayerInventory inventory;
    public Animator animator;

    public void PickUpLantern()
    {
        lantern.gameObject.SetActive(true);
        lantern.enabled = true;
        lantern.PickUp();
    }
}