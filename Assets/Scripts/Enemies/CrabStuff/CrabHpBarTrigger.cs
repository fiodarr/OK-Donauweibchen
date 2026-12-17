using UnityEngine;

//TODO: [TODO-3D-048] Migrate `OnTriggerEnter2D(Collider2D)` to 3D `OnTriggerEnter(Collider)` (and consider consolidating with duplicate `CrabHealthbarTrigger`).
// Why: `OnTriggerEnter2D` will never fire when a 3D `Player` (`CapsuleCollider` + 3D `Rigidbody`) enters the boss arena, preventing the boss health bar,
// checkpoint update, and arena `blockingObject` (which also needs a 3D `BoxCollider`!) from activating.
// Approach: Replace the prefab's 2D trigger with a 3D `BoxCollider` (`isTrigger = true`) spanning the arena entrance height, implement `OnTriggerEnter(Collider other)`
// checking `other.CompareTag("Player")`, and ensure `blockingObject` uses a 3D `Collider` on `Layers.Walls`.
// Dependencies: CrabHealthBar, CrabHealthbarTrigger (TODO-3D-051), RestSpotManager, BossHealthBarTrigger.prefab.
public class CrabHpBarTrigger: MonoBehaviour
{
    [SerializeField] private CrabHealthBar crabHealthBar;
    [SerializeField] private RestSpot newRestSpot;
    [SerializeField] private GameObject blockingObject;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" && !crabHealthBar.crab.IsDead)
        {
            crabHealthBar.gameObject.SetActive(true);
            RestSpotManager.Instance.SetRestSpot(newRestSpot);
            if (blockingObject)
            {
                blockingObject.SetActive(true);
                crabHealthBar.crab.OnCrabDeath += SubOnDeath;
                crabHealthBar.crab.OnCrabRespawn += SubOnDeath;
            }

        }
    }
    private void SubOnDeath()
    {
        crabHealthBar.gameObject.SetActive(false);
        blockingObject.SetActive(false);
        crabHealthBar.crab.OnCrabDeath -= SubOnDeath;
        crabHealthBar.crab.OnCrabRespawn -= SubOnDeath;
    }
}
