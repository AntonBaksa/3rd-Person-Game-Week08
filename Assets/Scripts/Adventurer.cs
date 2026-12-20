using UnityEngine;
using Actions;

public class Adventurer : ActionStack
{
    [SerializeField] private float radius = 2f;
    [SerializeField] private LayerMask layer;

    public Interaction.IInteraction nearestInteractable;
    public abstract class AdventurerAction : Action
    {
        private Adventurer adventurer;

        public Adventurer Adventurer => adventurer;

        public AdventurerAction(Adventurer adventurer)
        {
            this.adventurer = adventurer;
        }
    }

    private static Adventurer instance;

    public static Adventurer Instance => instance;

    private CharacterController controller;

    public CharacterController Controller => controller;

    private void Awake()
    {
        instance = this;
        controller = GetComponent<CharacterController>();
    }

    public void Start()
    {
        PushAction(new DefaultMovement(this));
    }

    private void FixedUpdate()
    {
        float nearestHitDist = 100;

        Collider[] hits = Physics.OverlapSphere(transform.position, radius, layer);

        foreach (Collider hit in hits)
        {
            if(hit.TryGetComponent(out Interaction.IInteraction interactable))
            {
                float distance = (hit.transform.position - transform.position).magnitude;

                if (distance < nearestHitDist)
                {
                    nearestHitDist = distance;
                    nearestInteractable = interactable;
                    Debug.Log(nearestInteractable.ToString());

                }
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
    }

    private void OnGUI()
    {
        Rect r1 = new Rect(10, 10, 600, 64);
        Rect r2 = new Rect(10, 40, 600, 64);
        Rect r3 = new Rect(10, 70, 600, 64);

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 30;
        style.fontStyle = FontStyle.Bold;

        GUI.Label(r1, "W to Move", style);
        GUI.Label(r2, "A & D to Rotate", style);
        GUI.Label(r3, "E to Interact", style);
    }
}
