using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

//TODO: [TODO-3D-059] Migrate `OnTriggerEnter2D(Collider2D)` and `OnTriggerExit2D(Collider2D)` to 3D `OnTriggerEnter(Collider)` and `OnTriggerExit(Collider)`.
// Why: Dynamic FMOD combat music intensity relies on `IntensityMonitor` (on `Player.prefab`) detecting nearby `IIntensityEmitter` enemies and arena zones;
// 2D trigger callbacks will never fire once enemies and `ArenaIntensityEmitter.prefab` use 3D `Collider` components.
// Approach: Replace the 2D circle trigger on `Player.prefab`'s `IntensityMonitor` child with a 3D `SphereCollider` (`isTrigger = true`) and `ArenaIntensityEmitter.prefab`
// with a 3D `BoxCollider`/`SphereCollider`, use `OnTriggerEnter(Collider)` / `OnTriggerExit(Collider)` with `other.GetComponentInParent<IIntensityEmitter>()`,
// and prune destroyed/disabled emitters safely.
// Dependencies: EnvironmentDirector, IIntensityEmitter, BaseEnemy, ArenaStaticIntensityEmitter, Player.prefab, ArenaIntensityEmitter.prefab.
public class IntensityMonitor: MonoBehaviour
{
    public enum IntensityLevel
    {
        None = 0,
        Low = 1,
        High = 2
    }
    
    private HashSet<IIntensityEmitter> emitters = new HashSet<IIntensityEmitter>();
    
    public IntensityLevel Intensity
    {
        get
        {
            IntensityLevel level = IntensityLevel.None;
            
            foreach (var emitter in emitters)
            {
                IntensityLevel newLevel = emitter.GetIntensity();
                if (newLevel > level)
                {
                    level = newLevel;
                }
                
            }
            
            return level;
        }
    }
    
    public Action OnIntensityChange;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out IIntensityEmitter intensityEmitter))
        {
            
            Debug.Log(other.name + " entered to monitor");
            emitters.Add(intensityEmitter);
            OnIntensityChange?.Invoke();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out IIntensityEmitter intensityEmitter))
        {
            
            Debug.Log(other.name + " exited entered the monitor");
            emitters.Remove(intensityEmitter);
            OnIntensityChange?.Invoke();
        }
    }
}
