using UnityEngine;

public class CameraController : MonoBehaviour
{
    // Room Camera Movement
    [SerializeField] private float speed;
    private float currentPosX;
    private Vector3 velocity = Vector3.zero;

    // Follow player
    [SerializeField] private Transform player;
    [SerializeField] private float aheadDistance;
    [SerializeField] private float CameraSpeed;
    private float lookahead;

    void Start()
    {
        
    }

    void Update()
    {
        // Smoothly update lookahead based on player facing direction
        lookahead = Mathf.Lerp(lookahead, aheadDistance * player.localScale.x, Time.deltaTime * CameraSpeed);

        // Apply lookahead to camera position
        transform.position = new Vector3(player.position.x + lookahead, transform.position.y, transform.position.z);

        // Optional: Room movement (kept from your original code)
        // transform.position = Vector3.SmoothDamp(transform.position, new Vector3(currentPosX, transform.position.y, transform.position.z), ref velocity, speed);
    }

    public void Movetonewroom(Transform _newroom)
    {
        currentPosX = _newroom.position.x;
    }
}