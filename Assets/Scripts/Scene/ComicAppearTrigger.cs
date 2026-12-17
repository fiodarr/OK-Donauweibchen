using UnityEngine;

//TODO: [TODO-3D-050] Migrate `OnTriggerEnter2D(Collider2D)` to 3D `OnTriggerEnter(Collider)`.
// Why: `OnTriggerEnter2D` does not detect the 3D player collider entering comic cutscene trigger zones (e.g., boss fight intro comic).
// Approach: Replace `Collider2D` on the trigger object with a 3D `BoxCollider` (`isTrigger = true`) and implement `OnTriggerEnter(Collider collision)` using `collision.CompareTag("Player")`.
// Dependencies: ComicSequence, BossFightComic.prefab, Player.prefab.
public class ComicAppearTrigger: MonoBehaviour
{
    [SerializeField] ComicSequence comicSequence;
    private bool isUsed = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isUsed && collision.tag == "Player")
        {
            comicSequence.Play();
            isUsed = true;
        }
    }
}
