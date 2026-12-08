using UnityEngine;

public class Jam : MonoBehaviour
{
    // variables
    public int lane;
    public float speed = 4f;
    public float destroyZ = -12f;
    public HitZone hitZone;
    public GameObject placeholder;
    public bool missed;
    public bool flying;
    public float flyTime = 0.5f;
    public float arcHeight = 3f;

    Transform box;
    Vector3 startPosition;
    float flyTimer;
    int coins;

    void Update()
    {
        if (flying) // if flying
        {
            Fly(); // run fly
            return; // stop 
        }

        transform.position += Vector3.back * speed * Time.deltaTime; // move down the belt

        float lateTime = (hitZone.transform.position.z - transform.position.z) / speed; // see if u missed it

        if (missed == false && lateTime > ScoreManager.instance.missWindow) // if they didnt miss but they are too late
        {
            missed = true; // they missed it 
            ScoreManager.instance.Miss(); // calls miss()
        }

        if (transform.position.z < destroyZ) // destroys it offscreen
        {
            Destroy(gameObject); // does the destroying
        }
    }

    public void Collect(Transform target, int coinAmount)  
    {
        flying = true; // fly it
        box = target; // the target is the box
        coins = coinAmount; // update coins
        startPosition = transform.position; // so it knows where to fly from
    }

    void Fly() // handles flying to the box
    {
        flyTimer += Time.deltaTime / flyTime; // counts up 
        float t = Mathf.Clamp01(flyTimer); //  clamped to never go past 1

        Vector3 position = Vector3.Lerp(startPosition, box.position, t); // positioning logic 
        position.y += Mathf.Sin(t * Mathf.PI) * arcHeight; // arcs it to be satisfying
        transform.position = position; // move it on the arc

        transform.Rotate(0f, 0f, 360f * Time.deltaTime); // spins it 
        transform.localScale = Vector3.one * Mathf.Lerp(1f, 0.3f, t); // shrinks it 

        if (t >= 1f) // the flight is over
        {
            Land(); // land it 
        }
    }

    void Land()
    {
        ScoreManager.instance.AddCoins(coins); // adds the coins to toatl

        CollectionBox collectionBox = box.GetComponentInParent<CollectionBox>(); // finds the script for the box

        if (collectionBox != null) // makes it suqash
        {
            collectionBox.Bounce();
        }

        if (coins > 0) // ran if a hit is worth something
        {
            CameraShake.instance.Shake(0.3f); // shakes camera
            SoundManager.instance.PlayLand(); // sfx
            Color gold = new Color(1f, 0.84f, 0f); // makes the gold colour used for the effects
            Effects.instance.Burst(box.position, gold, 20); // vfx
            Effects.instance.ShowText(box.position + Vector3.up * 0.5f, "+" + coins, gold); // shows the text
        }

        Destroy(gameObject); // goodbye jam
    }
}
