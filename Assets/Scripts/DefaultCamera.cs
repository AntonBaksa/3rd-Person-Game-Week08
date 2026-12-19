using UnityEngine;

namespace CameraActions
{
    public class DefaultCamera : CameraController.CameraAction
    {
        int m_iLevelLayerMask;

        #region Properties

        public Vector3 LookTarget
        {
            get
            {
                if (Adventurer.Instance != null)
                {
                    return Adventurer.Instance.transform.position + Vector3.up * 1.4f;
                }

                return Vector3.zero; // :(
            }
        }

        public Vector3 EyeTarget
        {
            get
            {
                if (Adventurer.Instance == null)
                {
                    return Controller.transform.position;
                }

                Vector3 vDir = -Adventurer.Instance.transform.forward;
                Quaternion qRotation = Quaternion.AngleAxis(Controller.cameraAngle, Adventurer.Instance.transform.right);
                vDir = qRotation * vDir;
                return LookTarget + vDir * Controller.cameraDistance;
            }
        }

        #endregion


        public DefaultCamera(CameraController controller) : base(controller)
        {
            m_iLevelLayerMask = LayerMask.GetMask("Level");
        }

        public override void OnUpdate()
        {
            const float CAMERA_SPEED = 2.0f;    // Expose as variables?

            base.OnUpdate();

            // move camera towards Eye target
            Transform t = Controller.transform;
            t.position += (EyeTarget - t.position) * Time.deltaTime * CAMERA_SPEED;
            //t.position = Vector3.MoveTowards(t.position, EyeTarget, Time.deltaTime * CAMERA_SPEED);

            // look at the look target
            Vector3 vLookDirection = LookTarget - t.position;
            t.rotation = Quaternion.LookRotation(vLookDirection);   // TODO: could do smoothly over time

            // deal with issues here!
            //t.position = WallRaycast();
            //t.position = WallSpherecast();
            t.position = WallMultiSpherecast();
        }

        private Vector3 WallMultiSpherecast()
        {
            const int NUM_RAYS = 128;

            Transform t = Controller.transform;

            float[] rayDistances = new float[NUM_RAYS];
            Vector3[] directions = new Vector3[NUM_RAYS];

            for (int i = 0; i < NUM_RAYS; ++i)
            {
                // calculate the direction of the ray
                float fAngle = (i / (float)NUM_RAYS) * 360.0f;
                Quaternion qRotation = Quaternion.Euler(-Controller.cameraAngle, fAngle, 0.0f);
                Vector3 vDir = qRotation * Vector3.forward;

                // store for later
                directions[i] = vDir;

                // sphere cast along ray against the level collision and store distance
                Ray ray = new Ray(LookTarget, vDir);
                RaycastHit hit;
                if (Physics.SphereCast(ray, 0.25f, out hit, Controller.cameraDistance, m_iLevelLayerMask))
                {
                    rayDistances[i] = hit.distance;
                }
                else
                {
                    rayDistances[i] = Controller.cameraDistance;
                }
            }

            // temp drawing
            for (int i = 0; i < NUM_RAYS; ++i)
            {
                int iNext = (i + 1) % NUM_RAYS;
                Vector3 A = LookTarget + directions[i] * rayDistances[i];
                Vector3 B = LookTarget + directions[iNext] * rayDistances[iNext];
                Debug.DrawLine(A, B, Color.green);
                //Debug.DrawLine(LookTarget, A, Color.green);
            }

            // smooth the raydistances
            for (int iSmooth = 0; iSmooth < Controller.smoothIterations; ++iSmooth)
            {
                float[] newDistances = new float[NUM_RAYS];
                for (int i = 0; i < NUM_RAYS; ++i)
                {
                    int iPrev = (i + NUM_RAYS - 1) % NUM_RAYS;
                    int iNext = (i + 1) % NUM_RAYS;

                    float fPrev = rayDistances[iPrev];
                    float fCurr = rayDistances[i];
                    float fNext = rayDistances[iNext];

                    newDistances[i] = (fPrev + fCurr + fNext) / 3.0f;
                }
                rayDistances = newDistances;
            }

            // temp drawing (of smoothed blob)
            for (int i = 0; i < NUM_RAYS; ++i)
            {
                int iNext = (i + 1) % NUM_RAYS;
                Vector3 A = LookTarget + directions[i] * rayDistances[i];
                Vector3 B = LookTarget + directions[iNext] * rayDistances[iNext];
                Debug.DrawLine(A, B, Color.orange);
            }

            // get direction to camera
            Vector3 vToCamera = t.position - LookTarget;

            // get angle of camera [0, 360]
            float fCameraAngle = Mathf.Atan2(vToCamera.x, vToCamera.z) * Mathf.Rad2Deg;
            if (fCameraAngle < 0)
            {
                fCameraAngle += 360.0f;
            }

            // calculate the blended distance for the camera at fCameraAngle
            float fSegment = (fCameraAngle / 360.0f) * NUM_RAYS;
            int iSegment = (int)fSegment;
            int iNextSegment = (iSegment + 1) % NUM_RAYS;
            float fBlend = fSegment - iSegment;
            float fBlendedDistance = Mathf.Lerp(rayDistances[iSegment], rayDistances[iNextSegment], fBlend);

            // place camera on Green Blob (TM)
            t.position = LookTarget + vToCamera.normalized * fBlendedDistance;
            Debug.DrawLine(LookTarget, t.position, Color.red);

            return t.position;
        }

        public override bool IsDone()
        {
            return false;
        }
    }
}
