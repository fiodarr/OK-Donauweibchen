using System;
using UnityEngine;

//TODO: [TODO-3D-051] Migrate `OnTriggerEnter2D(Collider2D)` to 3D `OnTriggerEnter(Collider)` (and evaluate merging with duplicate `CrabHpBarTrigger`).
// Why: `OnTriggerEnter2D` will not trigger against the 3D player collider, leaving the boss health bar hidden and the arena exit unblocked.
// Approach: Use a 3D `BoxCollider` (`isTrigger = true`), implement `OnTriggerEnter(Collider other)` with `other.CompareTag("Player")`, and ensure `blockingObject` has a 3D `Collider`.
// Dependencies: CrabHealthBar, CrabHpBarTrigger (TODO-3D-048), BossHealthBarTrigger.prefab.
public class CrabHealthbarTrigger: MonoBehaviour
{
    [SerializeField] private CrabHealthBar healthBar;
    [SerializeField] private GameObject blockingObject;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            if (!healthBar.gameObject.activeInHierarchy && !healthBar.crab.IsDead)
            {
                healthBar.gameObject.SetActive(true);
                blockingObject.SetActive(true);
                healthBar.crab.OnCrabDeath += SubOnDeath;
                healthBar.crab.OnCrabRespawn += SubOnDeath;
            }
        }
    }
    
    private void SubOnDeath()
    {
        healthBar.gameObject.SetActive(false);
        blockingObject.SetActive(false);
        healthBar.crab.OnCrabDeath -= SubOnDeath;
        healthBar.crab.OnCrabRespawn -= SubOnDeath;
    }
}
