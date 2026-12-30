using UnityEngine;

// Spreading fire (Level 4). Put this next to Fire.cs on a fire.
// If the player leaves this fire alone for too long, a new smaller fire starts next to it.
// Spraying the fire resets the countdown, so the player has to deal with it in time.
[RequireComponent(typeof(Fire))]
public class SpreadingFire : MonoBehaviour
{
    public float spreadDelay = 10f;                     // seconds without water before it spreads
    public Vector2 spreadOffset = new Vector2(1.8f, 0f); // where the new fire appears
    public float newFireScale = 0.6f;                   // the new fire is smaller
    public int maxSpreads = 1;                          // how many times this fire can spread

    Fire fire;
    float timer;
    int spreads;

    void Start()
    {
        fire = GetComponent<Fire>();
    }

    void Update()
    {
        if (GameState.gameOver || spreads >= maxSpreads) return;

        // being sprayed right now: no spreading
        if (Time.time - fire.lastHitTime < 0.25f)
        {
            timer = 0;
            return;
        }

        timer += Time.deltaTime;
        if (timer >= spreadDelay)
        {
            timer = 0;
            spreads++;
            Spread();
        }
    }

    void Spread()
    {
        Vector3 position = transform.position + (Vector3)spreadOffset;
        GameObject copy = Instantiate(gameObject, position, transform.rotation);
        copy.name = name + " (spread)";
        copy.transform.localScale = transform.localScale * newFireScale;

        Destroy(copy.GetComponent<SpreadingFire>()); // the new fire does not spread again
        copy.GetComponent<Fire>().smoke = null;      // it has no smoke of its own
        // Fire.Start() on the copy adds it to GameState.firesLeft, so the player must put it out too
    }
}
