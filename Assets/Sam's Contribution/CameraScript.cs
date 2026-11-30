using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public Camera camera;
    public GameObject Target;
    public float Speed = 5f;
    public Vector3 Offset = new Vector3(0,2.5f,0);

    void FixedUpdate()
    {
        if (Target != null && Speed != 0)
        {
            Vector3 targetPosition = Target.transform.position;

            // Keep the camera's Z position
            targetPosition.z = transform.position.z;

            // Move toward the target
            transform.position = Vector3.Lerp(
                transform.position,
                targetPosition+Offset,
                Speed * Time.fixedDeltaTime
            );
        }
    }
}
