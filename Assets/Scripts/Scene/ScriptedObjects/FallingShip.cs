using System;
using System.Collections;
using FMODUnity;
using Scene.ScriptedObjects;
using UnityEngine;

public class FallingShip: TriggerableObject
{
    [SerializeField] private Animator anim;
    [SerializeField] private RestSpot newRestSpot;
    [SerializeField] private float soundDelay = 3f;
    [SerializeField] private EventReference boatFallSound;
    
    private bool used = false;

    public bool StartedFalling;
    public override void Trigger(Collider2D other)
    {
        if (!used)
        {
            Debug.Log("FallingShip");
            used = true;
            anim.SetTrigger("StartedFall");
            RestSpotManager.Instance.SetRestSpot(newRestSpot);
            StartCoroutine(PlayBoatFallSound());
        }
    }
    
    private IEnumerator PlayBoatFallSound()
    {
        yield return new WaitForSeconds(soundDelay);
        RuntimeManager.PlayOneShot(boatFallSound, transform.position);
    }
}
