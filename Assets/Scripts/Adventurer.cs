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

    public static CharacterController Controller => Controller;

    private void Awake()
    {
        instance = this;
    }

    public void Start()
    {
        PushAction(new DefaultMovement(this));
    }
}
