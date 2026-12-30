using UnityEngine;

// Camera follow (put this on the Main Camera of every level).
// The camera follows the firefighter left and right, but never shows past the level edges.
// The level edges are also used by PlayerMovement so the player can't walk off the level.
public class CameraFollow : MonoBehaviour
{
    public Transform target;          // the Player
    public float levelLeft = -10f;    // left edge of the level (world x)
    public float levelRight = 30f;    // right edge of the level (world x)
    public float smoothSpeed = 6f;    // higher = camera catches up faster

    public static CameraFollow instance; // so PlayerMovement can read the level edges

    Camera cam;

    void Awake()
    {
        instance = this;
        cam = GetComponent<Camera>();
    }

    void Start()
    {
        // start already looking at the player, no slide at the beginning
        Vector3 p = transform.position;
        p.x = TargetX();
        transform.position = p;
    }

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 p = transform.position;
        p.x = Mathf.Lerp(p.x, TargetX(), 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime));
        transform.position = p;
    }

    // where the camera wants to be: on the player, but kept inside the level
    float TargetX()
    {
        float halfWidth = cam.orthographicSize * cam.aspect;
        float x = target != null ? target.position.x : transform.position.x;
        return Mathf.Clamp(x, levelLeft + halfWidth, levelRight - halfWidth);
    }
}
