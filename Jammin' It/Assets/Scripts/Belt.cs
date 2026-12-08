using UnityEngine;

public class Belt : MonoBehaviour
{
    // variables
    public GameObject beltModel;
    public GameObject placeholder;
    public Transform[] slats;
    public float speed = 12f;
    public float length = 51f;

    void Start()
    {
        if (beltModel != null) // for when someone makes model 
        {
            placeholder.SetActive(false);
            Instantiate(beltModel, transform);
        }
    }

    void Update()
    {
        foreach (Transform slat in slats) // slat array
        {
            slat.localPosition += Vector3.back * speed * Time.deltaTime; // move it

            if (slat.localPosition.z < -length / 2f)
            {
                slat.localPosition += Vector3.forward * length;
            }
        }
    }
}
