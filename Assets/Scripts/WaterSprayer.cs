using UnityEngine;

// MEMBER B - Water spray
// Put this on the Player, together with a Line Renderer (draws the water)
// and an Audio Source (the spray sound, with Loop ticked).
// PlayerMovement.cs tells it when Space is held (isSpraying) and where to aim (aimDirection).
public class WaterSprayer : MonoBehaviour
{
    [Header("Where the water comes out (the HosePoint object on the Player)")]
    public Transform hosePoint;

    [Header("Water length")]
    public float waterRange = 4f;        // how far the water reaches with no upgrades
    public float rangePerUpgrade = 1.5f; // extra length for each Longer Hose upgrade (max 3 -> 8.5)

    [Header("Water look")]
    public float waterWidth = 0.22f;     // how thick the stream is
    public float streamSpeed = 30f;      // how fast the water shoots out

    [Header("Spray sound")]
    public AudioSource sprayAudio;

    [Header("Water drops and splash (particle systems)")]
    public ParticleSystem drops;   // little drops that fly out of the nozzle and fall
    public ParticleSystem splash;  // splash where the water hits a fire
    public float waterFall = 0.006f; // how much the stream bends down at the far end

    [HideInInspector] public bool isSpraying;                      // set by PlayerMovement (Space)
    [HideInInspector] public Vector2 aimDirection = Vector2.right; // set by PlayerMovement (W/S)

    LineRenderer waterLine;
    int points = 48;      // the water line is drawn with this many points (more = smoother curve)
    Vector2 smoothDirection = Vector2.right; // the stream turns smoothly instead of jumping when aiming
    float frontOfWater;   // how far the front of the water has travelled
    float backOfWater;    // the back of the water (moves forward after Space is let go)
    Vector2 lastStart;    // where the water was coming from when Space was let go
    Vector2 lastDirection;
    bool hitSomething;    // true when the water is stopped by a fire

    void Start()
    {
        waterLine = GetComponent<LineRenderer>();
        waterLine.positionCount = points + 1;
        waterLine.numCapVertices = 6;     // round ends
        waterLine.numCornerVertices = 4;  // smooth bends
        waterLine.useWorldSpace = true;

        // SPRAY SHAPE: narrow at the nozzle, then wider further out
        waterLine.widthCurve = new AnimationCurve(
            new Keyframe(0f, 0.4f), new Keyframe(0.15f, 0.75f), new Keyframe(0.5f, 0.95f),
            new Keyframe(0.85f, 1f), new Keyframe(1f, 0.55f));
        waterLine.widthMultiplier = waterWidth;
        waterLine.enabled = false;
    }

    void Update()
    {
        // LONGER HOSE: every upgrade bought in the shop adds to the water length
        float maxLength = waterRange + GameState.hoseUpgrade * rangePerUpgrade;

        if (isSpraying && frontOfWater <= 0) smoothDirection = aimDirection;

        if (isSpraying)
        {
            // Space held: the water grows out of the nozzle until it reaches maxLength
            backOfWater = 0;
            frontOfWater = Mathf.Min(maxLength, frontOfWater + streamSpeed * Time.deltaTime);
            lastStart = hosePoint.position;
            smoothDirection = Vector2.Lerp(smoothDirection, aimDirection, 1f - Mathf.Exp(-18f * Time.deltaTime)).normalized;
            lastDirection = smoothDirection;
        }
        else if (frontOfWater > 0)
        {
            // Space let go: the last bit of water keeps flying forward until it is gone
            backOfWater += streamSpeed * Time.deltaTime;
            if (backOfWater >= frontOfWater)
            {
                frontOfWater = 0;
                backOfWater = 0;
            }
        }

        // spray sound plays only while spraying
        if (isSpraying && !sprayAudio.isPlaying) sprayAudio.Play();
        if (!isSpraying && sprayAudio.isPlaying) sprayAudio.Stop();

        // no water to draw
        if (frontOfWater <= 0)
        {
            waterLine.enabled = false;
            StopParticles();
            return;
        }
        waterLine.enabled = true;

        Vector2 start = isSpraying ? (Vector2)hosePoint.position : lastStart;
        Vector2 direction = isSpraying ? smoothDirection : lastDirection;

        // the water stops where it hits a fire (and puts it out)
        frontOfWater = HitFires(start, direction, frontOfWater);
        UpdateParticles(start, direction);

        // DRAW THE WATER: place each point of the line along the stream
        for (int i = 0; i <= points; i++)
        {
            float distance = Mathf.Lerp(backOfWater, frontOfWater, (float)i / points);
            Vector2 point = start + direction * distance;
            float wobble = Mathf.Clamp01(distance / 1.5f);                  // no wobble at the nozzle, gentle further out
            point.y += Mathf.Sin(Time.time * 14f - distance * 2.2f) * 0.012f * wobble; // soft wave so it looks like flowing water
            point.y -= waterFall * distance * distance;                     // the stream bends down a little, like real water
            waterLine.SetPosition(i, point);
        }
    }

    // checks along the water for a fire, puts it out a little, and returns where the water stops
    float HitFires(Vector2 start, Vector2 direction, float length)
    {
        float radius = waterWidth * 0.7f;
        RaycastHit2D[] hits = Physics2D.CircleCastAll(start, radius, direction, length);
        hitSomething = false;

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider.gameObject == gameObject) continue; // ignore the player

            Fire fire = hit.collider.GetComponent<Fire>();
            if (fire != null && isSpraying)
            {
                fire.HitWithWater();
            }
            hitSomething = true;
            return hit.distance; // the water stops here
        }
        return length; // nothing hit: the water reaches its full length
    }

    // drops fly out of the nozzle while spraying, and a splash plays where the water hits a fire
    void UpdateParticles(Vector2 start, Vector2 direction)
    {
        if (drops != null)
        {
            drops.transform.position = start;
            drops.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            var emission = drops.emission;
            emission.enabled = isSpraying;
        }
        if (splash != null)
        {
            Vector2 end = start + direction * frontOfWater;
            end.y -= waterFall * frontOfWater * frontOfWater;
            splash.transform.position = end;
            var emission = splash.emission;
            emission.enabled = isSpraying && hitSomething;
        }
    }

    void StopParticles()
    {
        if (drops != null) { var e = drops.emission; e.enabled = false; }
        if (splash != null) { var e = splash.emission; e.enabled = false; }
    }
}
