using UnityEngine;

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
