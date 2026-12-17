using System;
using System.Collections;
using FMODUnity;
using Scene.ScriptedObjects;
using UnityEngine;

//TODO: [TODO-3D-056] Update `Trigger(Collider2D other)` override to `Trigger(Collider other)` and pair with 3D ship assets on `FallingShip.prefab`.
// Why: `TriggerableObject.Trigger` is migrating from `Collider2D` to 3D `Collider`, and `FallingShip.prefab` currently uses a 2D `SpriteRenderer`, `Collider2D`, and 2D sprite animation.
// Approach: Change signature to `public override void Trigger(Collider other)` (filtering for `other.CompareTag("Player")` if needed) and replace the 2D ship sprite/collider with a 3D ship mesh, 3D fall animation, and 3D blocking collider.
// Dependencies: TriggerableObject (TODO-3D-054), EventTrigger (TODO-3D-055), RestSpotManager, FallingShip.prefab.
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
