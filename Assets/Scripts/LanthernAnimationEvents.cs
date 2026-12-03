using UnityEngine;

public class LanternAnimationEvents : MonoBehaviour
{
    [SerializeField] private Lantern lantern;

    public void Flash()
    {
        lantern.Flash();
    }
}