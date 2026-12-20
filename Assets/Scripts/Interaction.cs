using UnityEngine;

public class Interaction : MonoBehaviour
{
    public enum InteractionType
    {
        Hold,
        Instant
    }

    public interface IInteraction
    {
        InteractionType Type { get; }

        public void PerformInteraction();
    }
}
