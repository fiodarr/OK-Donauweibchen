using System;
using FMOD.Studio;
using UnityEngine;

//TODO: [TODO-3D-058] Migrate `OnTriggerEnter2D(Collider2D)` to 3D `OnTriggerEnter(Collider)`.
// Why: `OnTriggerEnter2D` does not detect the 3D player collider, preventing FMOD music parameter automation across 3D level regions.
// Approach: Replace `Rigidbody2D`/`Collider2D` on `MusicParameterChangeTrigger.prefab` with a 3D `BoxCollider` (`isTrigger = true`) and implement `OnTriggerEnter(Collider other)`.
// Dependencies: EnvironmentDirector, Assets/Prefabs/Scene/MusicTriggers/MusicParameterChangeTrigger.prefab.
public class ParameterChangeTrigger: MonoBehaviour
{
    [SerializeField] private string parameter;
    [SerializeField] private float value;
    [SerializeField] private bool isOneTime = true;
    
    private bool isUsed = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isOneTime && isUsed)
            return;
        
        if (other.CompareTag("Player"))
        {
            EventInstance currentMusic = EnvironmentDirector.Instance.GetCurrentMusic();
            currentMusic.setParameterByName(parameter, value);
            isUsed = true;
        }
    }
}
