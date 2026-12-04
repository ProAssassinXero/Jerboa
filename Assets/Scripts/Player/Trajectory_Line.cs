using UnityEngine;

public class Trajectory_Line : MonoBehaviour
{
    public GameObject player;

    public int numberOfPoints = 50;
    public Vector2[] points;
    public float curveLength = 3.5f;
    public LineRenderer lineRender;
    public MouseLaunching mouseLaunching;
    public Movement playerMovement;
    public float playerLaunchSpeed;
    public float playerGravity;

    public const float timeCurveAddition = 0.5f;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        mouseLaunching = player.GetComponent<MouseLaunching>();
        playerMovement = player.GetComponent<Movement>();
        points = new Vector2[numberOfPoints];
        lineRender = GetComponent<LineRenderer>();
        lineRender.positionCount = numberOfPoints;

        playerLaunchSpeed = mouseLaunching.launchForce / playerMovement.playerRb.mass;
        playerGravity = playerMovement.playerRb.gravityScale;
    }

    void OnMouseDrag()
    {
        playerGravity = playerMovement.playerRb.gravityScale;

        if (mouseLaunching.draggingLaunch && !mouseLaunching.isLaunched && mouseLaunching.onGround)
        {
            Vector2 startPos = player.transform.position;
            points[0] = startPos;
            lineRender.SetPosition(0, startPos);

            Vector2 launchDirection = (startPos - mouseLaunching.launchDirection).normalized;
            Vector2 startVelocity = launchDirection * playerLaunchSpeed * Time.fixedDeltaTime;

            for (int i = 1; i < numberOfPoints; i++)
            {
                float timeOffset = i * Time.fixedDeltaTime * curveLength;
                Vector2 gravityOffset = timeCurveAddition * Physics2D.gravity * playerGravity * timeOffset * timeOffset;

                points[i] = startPos + startVelocity * timeOffset + gravityOffset;
                lineRender.SetPosition(i, points[i]);
            }
        }

    }
}
