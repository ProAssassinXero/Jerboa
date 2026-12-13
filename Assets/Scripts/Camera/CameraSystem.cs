using UnityEngine;

public class CameraSystem : MonoBehaviour
{
    public GameObject player;
    public MouseLaunching mouseLaunching;
    public Anchor_Point_Manager anchorPointManagerScript;
    public Transform playerTransform;
    public float cameraStartSize = 10f;
    public float cameraLaunchSize = 15f;
    public bool returnedToSize;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cameraStartSize = Camera.main.orthographicSize;
        player = GameObject.FindGameObjectWithTag("Player");
        mouseLaunching = player.GetComponent<MouseLaunching>();
        anchorPointManagerScript = GameObject.FindGameObjectWithTag("Player").GetComponent<Anchor_Point_Manager>();
        playerTransform = player.transform;
    }

    // Update is called once per frame
    void Update()
    {
        gameObject.transform.position = new Vector3(Mathf.Lerp(gameObject.transform.position.x, playerTransform.position.x, Time.deltaTime * 5), Mathf.Lerp(gameObject.transform.position.y, playerTransform.position.y, Time.deltaTime * 5), gameObject.transform.position.z);

        if (Input.GetKey(KeyCode.R))
        {
            Camera.main.orthographicSize = Mathf.Lerp(Camera.main.orthographicSize, 30, Time.deltaTime * 10);
        }

        if (Input.GetKeyUp(KeyCode.R))
        {
            returnedToSize = false;
        }

        if (!returnedToSize)
        {
            Camera.main.orthographicSize = Mathf.Lerp(Camera.main.orthographicSize, cameraStartSize, Time.deltaTime * 10);
            if (Mathf.Abs(Camera.main.orthographicSize - cameraStartSize) < 0.1f)
            {
                returnedToSize = true;
            }
        }

        // if the manager script is null, return to avoid errors
        if (anchorPointManagerScript.anchor_Point2 == null)
        {
            return;
        }
        else
        {
            // Adjust camera size based on mouse launching and anchor point activity
            if (mouseLaunching.draggingLaunch || (anchorPointManagerScript.anchor_Point2.anchorPointActive && Input.GetMouseButton(0)))
            {
                Camera.main.orthographicSize = Mathf.Lerp(Camera.main.orthographicSize, cameraLaunchSize, Time.fixedUnscaledDeltaTime * 0.5f);
            }
            else
            {
                Camera.main.orthographicSize = Mathf.Lerp(Camera.main.orthographicSize, cameraStartSize, Time.fixedUnscaledDeltaTime * 0.5f);
            }
        }
    }
}
