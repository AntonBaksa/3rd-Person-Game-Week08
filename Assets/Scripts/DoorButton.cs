using UnityEngine;

public class DoorButton : MonoBehaviour, Interaction.IInteraction
{
    [SerializeField] private GameObject door;
    [SerializeField] private Animator buttonPress;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public Interaction.InteractionType Type => Interaction.InteractionType.Instant;

    public void PerformInteraction()
    {
        buttonPress.SetTrigger("TriggerButton");
        door.GetComponent<Animator>().SetTrigger("DoorTrigger");
    }
}
