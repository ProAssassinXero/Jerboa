using UnityEditor.ShaderKeywordFilter;
using UnityEngine;

public class CameraSystem : MonoBehaviour
{
    public Transform player;
    public float cameraStartSize = 10f;
    public bool returnedToSize;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cameraStartSize = Camera.main.orthographicSize;
    }

    // Update is called once per frame
    void Update()
    {
        gameObject.transform.position = new Vector3(player.position.x, player.position.y, gameObject.transform.position.z);

        if (Input.GetKey(KeyCode.R))
        {
            Camera.main.orthographicSize = Mathf.Lerp(Camera.main.orthographicSize, 20, Time.deltaTime * 10);
            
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
    }
}
