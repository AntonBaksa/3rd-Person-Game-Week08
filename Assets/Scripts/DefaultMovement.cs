using UnityEngine;
using System.Collections.Generic;

namespace Actions
{
    public class DefaultMovement : Adventurer.AdventurerAction
    {
        private float speed = 0.0f;
        private float gravity = 0.0f;

        public DefaultMovement(Adventurer adventurer) : base(adventurer)
        {
        }

        public override void OnUpdate()
        {
            const float MOVE_SPEED = 5.0f;
            const float ROTATION_SPEED = 90.0f;

            base.OnUpdate();

            // gravity
            gravity = Adventurer.Controller.isGrounded ? 0.0f : gravity + 9.82f * Time.deltaTime;
            Vector3 gravityVelocity = gravity * Vector3.down;

            // update speed
            float fSpeedTarget = Input.GetKey(KeyCode.W) ? 1.0f : 0.0f;
            speed = Mathf.MoveTowards(speed, fSpeedTarget, Time.deltaTime * 2.0f);

            // Turn Left/Right
            int rotation = (Input.GetKey(KeyCode.A) ? -1 : 0) + (Input.GetKey(KeyCode.D) ? 1 : 0);

            if (rotation != 0)
            {
                Adventurer.transform.Rotate(Vector3.up, rotation * Time.deltaTime * ROTATION_SPEED);
            }

            // move
            Vector3 movement = Adventurer.transform.forward * speed * Time.deltaTime * MOVE_SPEED;
            Adventurer.Controller.Move(movement + gravityVelocity);

            if (Input.GetKey(KeyCode.E))
            {
                if (Adventurer.nearestInteractable == null) return;
                Adventurer.nearestInteractable.PerformInteraction();
            }
        }

        public override bool IsDone()
        {
            return false;
        }
    }
}
