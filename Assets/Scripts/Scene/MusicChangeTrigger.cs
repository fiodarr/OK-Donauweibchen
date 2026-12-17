using FMOD.Studio;
using FMODUnity;
using UnityEngine;

//TODO: [TODO-3D-057] Migrate `OnTriggerEnter2D(Collider2D)` to 3D `OnTriggerEnter(Collider)`.
// Why: `OnTriggerEnter2D` does not detect the 3D player collider, preventing FMOD music track transitions between 3D level zones.
// Approach: Replace `Rigidbody2D`/`Collider2D` on `MusicChangeTrigger.prefab` with a 3D `BoxCollider` (`isTrigger = true`) and implement `OnTriggerEnter(Collider collision)`.
// Dependencies: EnvironmentDirector, Assets/Prefabs/Scene/MusicTriggers/MusicChangeTrigger.prefab, Assets/Prefabs/Overlay/MusicChangeTrigger.prefab.
public class MusicChangeTrigger: MonoBehaviour
{
    [SerializeField] private EventReference music;
    [SerializeField] private bool isOneTime = true;
   

    private bool isUsed = false;
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isOneTime && isUsed)
            return;
        
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Change Music");
            
            EventInstance newMusic = RuntimeManager.CreateInstance(music);
            EventInstance currentMusic = EnvironmentDirector.Instance.GetCurrentMusic();
            currentMusic.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            newMusic.start();
            EnvironmentDirector.Instance.SetMusic(newMusic);
            isUsed = true;
        }
    }
}
