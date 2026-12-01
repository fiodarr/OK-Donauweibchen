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
        RuntimeManager.PlayOneShot("event:/BoatFall", transform.position);
    }
}
