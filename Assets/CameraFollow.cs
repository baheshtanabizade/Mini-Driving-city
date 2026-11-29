using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private float minX = -3f;
    [SerializeField] private float maxX = 3f;

    [SerializeField] private float minY = -10f;
    [SerializeField] private float maxY = 2f;
    public Transform player;
    
    private Vector3 playerStartingPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Camera Is Following!");
        playerStartingPosition = player.position;
    }

    // Update is called once per frame
    void Update()
{
    if (player != null)
    {
        if (player.position != playerStartingPosition)
        {
            float x = Mathf.Clamp(player.position.x, minX, maxX);
            float y = Mathf.Clamp(player.position.y, minY, maxY);

            transform.position = new Vector3(x, y, -10f);
        }
    }
}
}
