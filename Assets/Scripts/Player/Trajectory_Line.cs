using System.Linq;
using UnityEngine;

public class Trajectory_Line : MonoBehaviour
{
    public GameObject player;

    public int numberOfPoints = 30;
    public Vector2[] points;
    public float curveLength = 3.5f;
    public LineRenderer lineRender;
    public Anchor_Point_Manager anchorPointManagerScript;
    public Anchor_Point2 anchorPointScript;
    public MouseLaunching mouseLaunching;
    public Movement playerMovement;
    public float playerLaunchSpeed;
    public float playerGravity;

    public const float timeCurveAddition = 0.5f;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        anchorPointManagerScript = player.GetComponent<Anchor_Point_Manager>();
        anchorPointScript = anchorPointManagerScript.anchor_Point2;
        mouseLaunching = player.GetComponent<MouseLaunching>();
        playerMovement = player.GetComponent<Movement>();
        points = new Vector2[numberOfPoints];
        lineRender = GetComponent<LineRenderer>();
        lineRender.positionCount = numberOfPoints;

        playerLaunchSpeed = mouseLaunching.launchForce / playerMovement.playerRb.mass;
        playerGravity = playerMovement.playerRb.gravityScale;
    }

    private void Update()
    {
        if (anchorPointManagerScript.anchor_Point2 == null)
        {
            return;
        }
        else
        {
            anchorPointScript = anchorPointManagerScript.anchor_Point2;
        }

        if (Input.GetMouseButton(0))
        {
            playerGravity = playerMovement.playerRb.gravityScale;
            lineRender.enabled = true;

            if (!mouseLaunching.onGround && !anchorPointScript.anchorPointActive)
            {
                lineRender.enabled = false;
            }

            if ((mouseLaunching.draggingLaunch && mouseLaunching.onGround) || (anchorPointScript.anchorPointActive && mouseLaunching.isLaunched))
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
        else if (Input.GetMouseButtonUp(0))
        {
            lineRender.enabled = false;
        }
    }

}
