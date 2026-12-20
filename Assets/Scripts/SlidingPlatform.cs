using UnityEngine;

public class SlidingPlatform : MonoBehaviour, Interaction.IInteraction
{
    [SerializeField] private Animator platformAnimation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PerformInteraction()
    {
        platformAnimation.SetBool("IsSliding", true);
        
    }
}
