using UnityEngine;
using Actions;

public class Adventurer : ActionStack
{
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

    private void OnGUI()
    {
        Rect r1 = new Rect(10, 10, 600, 64);
        Rect r2 = new Rect(10, 40, 600, 64);

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 30;
        style.fontStyle = FontStyle.Bold;

        GUI.Label(r1, "W to Move", style);
        GUI.Label(r2, "A & D to Rotate", style);
    }
}
