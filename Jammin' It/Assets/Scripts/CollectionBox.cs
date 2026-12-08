using UnityEngine;

public class CollectionBox : MonoBehaviour
{
    // variables
    public GameObject boxModel;
    public GameObject placeholder;

    float bounceTimer = 1f;

    void Start() // for when someone makes model 
    {
        if (boxModel != null)
        {
            placeholder.SetActive(false);
            Instantiate(boxModel, transform);
        }
    }

    void Update() // handles bounce visuals for feedback
    {
        bounceTimer += Time.deltaTime;

        float punch = Mathf.Clamp01(1f - bounceTimer / 0.25f);
        transform.localScale = new Vector3(1f + 0.1f * punch, 1f - 0.2f * punch, 1f + 0.1f * punch); // actual movement
    }

    public void Bounce()
    {
        bounceTimer = 0f; // timer
    }
}
