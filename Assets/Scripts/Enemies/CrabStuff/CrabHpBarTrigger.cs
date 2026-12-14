using UnityEngine;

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
