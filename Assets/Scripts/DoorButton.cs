using UnityEngine;

public class DoorButton : MonoBehaviour, Interaction.IInteraction
{
    [SerializeField] private GameObject door;
    [SerializeField] private Animator buttonPress;

    public void PerformInteraction()
    {
        buttonPress.SetTrigger("TriggerButton");
        door.GetComponent<Animator>().SetTrigger("DoorTrigger");
    }
}
