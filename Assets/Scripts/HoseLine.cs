using UnityEngine;

// Hose from the fire truck to the firefighter (put this on the "Hose" object inside the Fire Truck).
// It draws a Line Renderer that leaves the truck, lies on the ground, and rises up to the
// firefighter's hands, so the water no longer comes out of thin air.
[RequireComponent(typeof(LineRenderer))]
public class HoseLine : MonoBehaviour
{
    public Transform truck;
    public Transform player;
    public Vector2 truckOffset = new Vector2(3.1f, -0.75f); // where the hose leaves the truck (x flips to the player's side)
    public Vector2 handOffset = new Vector2(-0.35f, -0.06f); // the back of the hose nozzle, from the player's centre
    public float feetBelowPlayer = 1.2f;                    // how far below the player's centre the ground is
    public int points = 40;

    LineRenderer line;
    SpriteRenderer playerSprite;

    void Start()
    {
        line = GetComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.positionCount = points;
        playerSprite = player.GetComponent<SpriteRenderer>();
    }

    void LateUpdate()
    {
        float facing = playerSprite.flipX ? -1f : 1f;
        Vector3 hand = player.position + new Vector3(handOffset.x * facing, handOffset.y, 0f);

        float side = player.position.x >= truck.position.x ? 1f : -1f; // leave from the side facing the player
        Vector3 start = truck.position + new Vector3(truckOffset.x * side, truckOffset.y, 0f);

        float groundY = player.position.y - feetBelowPlayer;

        for (int i = 0; i < points; i++)
        {
            float t = (float)i / (points - 1);
            float x = Mathf.Lerp(start.x, hand.x, t);

            // close to the truck the hose hangs from the truck, close to the player it rises to the hands,
            // and in between it lies on the ground
            float fromStart = Mathf.Abs(x - start.x);
            float fromHand = Mathf.Abs(x - hand.x);
            float liftStart = (start.y - groundY) * (1f - Mathf.SmoothStep(0f, 1f, fromStart / 1.4f));
            float liftHand = (hand.y - groundY) * (1f - Mathf.SmoothStep(0f, 1f, fromHand / 1.1f));
            float y = groundY + Mathf.Max(liftStart, liftHand, 0f);

            line.SetPosition(i, new Vector3(x, y, 0f));
        }
    }
}
