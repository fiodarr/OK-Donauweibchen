using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FMODUnity;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

//TODO: [TODO-3D-022] Migrate `UtilityItem` aiming rotation, hook direction math, and target indicator positioning from 2D XY (`Vector2`, Z-Euler) to 3D XZ (`Vector3`, Y-Yaw).
// Why: `UpdateLookupDirection` rotates the trigger cone around Z (`Quaternion.Euler(0f, 0f, angle)`), which swings the cone vertically into the floor/sky
// instead of horizontally across the 3D XZ ground plane; `(Vector2)` casts in `HookDefault`/`HookSmart` strip Z; and `UpdateChosenTargetSpritePosition`
// assigns `position + new Vector2(0, 1.5f)`, which implicitly zeroes `chosenTargetSprite.transform.position.z` to `0f`!
// Approach: Accept `Vector3 direction` (flattened on XZ) in `UpdateLookupDirection` and set `transform.rotation = Quaternion.LookRotation(directionXZ, Vector3.up)`,
// compute `Vector3` hook pull directions, and position `chosenTargetSprite` at `Vector3 position + Vector3.up * 1.5f` (with camera billboarding or a 3D target ring).
// Dependencies: IHookable, TargetChooseUtility, HookableObjectBase, PlayerCombat, PlayerInputHandler, UtilityItem.prefab.
[Serializable]
public class UtilityItem: MonoBehaviour
{
    [SerializeField] private TargetChooseUtility targetChooseDefault;
    [SerializeField] private TargetChooseUtility targetChooseSmart;
    
    [SerializeField] private GameObject chosenTargetSprite;
    
    [SerializeField] private float afterHookDistance;
    [SerializeField] private float pullSpeed;
    
    [SerializeField] private Transform pivot;

    [SerializeField] private Image fillImage;
    
    [SerializeField] private EventReference rodReadySound;
    
    public float swingTime = 0.2f;
    public float pullTime = 0.3f;
    
    public float cooldownTime = 3f;
    public float currentCooldown = 3f;

    private HashSet<IHookable> hookables = new HashSet<IHookable>();
    private HookableObjectBase focusedObject;
    private Coroutine cooldownCoroutine;

    public bool IsOnCooldown => currentCooldown < cooldownTime;
    
    public void UpdateLookupDirection(Vector2 direction)
    {
        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        this.transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    public void Hook(bool isSmart)
    {
        if (isSmart)
        {
            HookSmart(pivot);
        }
        else
        {
            HookDefault(pivot);
        }
        TriggerCooldown();
    }
    
    public void TriggerCooldown()
    {
        if (cooldownCoroutine != null)
            StopCoroutine(cooldownCoroutine);

        cooldownCoroutine = StartCoroutine(StartCooldown());
    }

    public void HookDefault(Transform point)
    {
        IHookable target = targetChooseDefault.GetTarget(point);
       
        if (target != null)
        {
            Vector2 direction =  target.GetPosition() - (Vector2) this.transform.position;
            target.Hook(this.transform.position,  direction, afterHookDistance, pullSpeed);
        }
    }

    public void HookSmart(Transform point)
    {
        IHookable target = targetChooseSmart.GetTarget(point);
        
        if (target != null)
        {
            Vector2 direction = target.GetPosition() - (Vector2) this.transform.position;
            target.Hook(this.transform.position,  direction, afterHookDistance, pullSpeed);
        }
        else
        {
            HookDefault(point);
        }
    }

    private IEnumerator StartCooldown()
    {
        currentCooldown = 0f;

        if (cooldownTime <= 0f)
        {
            if (fillImage != null)
                fillImage.fillAmount = 0f;

            cooldownCoroutine = null;
            yield break;
        }

        if (fillImage != null)
            fillImage.fillAmount = 1f;

        while (currentCooldown < cooldownTime)
        {
            currentCooldown += Time.deltaTime;

            if (fillImage != null)
                fillImage.fillAmount = 1f - Mathf.Clamp01(currentCooldown / cooldownTime);

            yield return null;
        }

        currentCooldown = cooldownTime;

        if (fillImage != null)
            fillImage.fillAmount = 0f;

        if (!rodReadySound.IsNull)
            RuntimeManager.PlayOneShot(rodReadySound, transform.position);

        cooldownCoroutine = null;
    }

    public void ShowChosenTargetSprite()
    {
        chosenTargetSprite.SetActive(true);
    }

    public void UpdateChosenTargetSpritePosition(bool isSmart)
    {
        IHookable target = null;
        if (isSmart)
        {
            target = targetChooseSmart.GetTarget(pivot);
        }

        if (target == null)
        {
            target = targetChooseDefault.GetTarget(pivot);
        }
        
        if(isSmart || target == null)
            UpdateFocusedObject(target);
        
        if (target != null && isSmart)
        {
            
            Vector2 position;
            if (focusedObject) 
                position = focusedObject.GetVisualPosition();
            else
                position = target.GetPosition();
            
            ShowChosenTargetSprite();
            chosenTargetSprite.transform.position = position + new Vector2(0, 1.5f);
            //chosenTargetSprite.transform.position = target.GetPosition() + target.GetOffset(); <- do this
        }
        else
        {
            HideChosenTargetSprite();
        }
    }
    
    private void UpdateFocusedObject(IHookable newFocus)
    {
        HookableObjectBase newObject = newFocus as HookableObjectBase;

        if (focusedObject == newObject)
            return;

        if (focusedObject != null)
            focusedObject.UnfoundObject();

        focusedObject = newObject;

        if (focusedObject != null)
            focusedObject.FoundObject();
        
    }

    public void HideChosenTargetSprite()
    {
        chosenTargetSprite.SetActive(false);
    }

    
    
}
