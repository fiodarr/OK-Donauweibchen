using System;
using UnityEngine;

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
