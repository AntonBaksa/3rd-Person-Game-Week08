using Actions;
using UnityEngine;
using System.Collections.Generic;
using CameraActions;


[RequireComponent(typeof(Camera))]
public class CameraController : ActionStack
{
    public abstract class CameraAction : Action
    {
        private CameraController controller;

        #region Properties

        public CameraController Controller => controller;

        #endregion

        public CameraAction(CameraController controller)
        {
            this.controller = controller;
        }
    }

    [RequireComponent(typeof(Collider))]
    public abstract class CameraHint : ActionBehavior
    {
        protected virtual void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<Adventurer>() != null)
            {
                instance.PushAction(this);
            }
        }

        protected virtual void OnTriggerExit(Collider other)
        {
            if (other.GetComponent<Adventurer>() != null)
            {
                instance.RemoveAction(this);
            }
        }

        public override bool IsDone()
        {
            return false;
        }
    }

    [SerializeField, Range(3.0f, 20.0f)]
    public float cameraDistance = 6.0f;

    [SerializeField, Range(10.0f, 70.0f)]
    public float cameraAngle = 35.0f;

    [SerializeField, Range(0, 10)]
    public int smoothIterations = 0;

    private Camera camera;

    private static CameraController instance;

    #region Properties

    public Camera Camera => camera;

    public static CameraController Instance => instance;

    #endregion

    private void Awake()
    {
        instance = this;
        camera = GetComponent<Camera>();
    }

    private void Start()
    {
        PushAction(new DefaultCamera(this));
    }
}
