using UnityEngine;

public class BackGroundController : MonoBehaviour
{

    private float startPos;
    public GameObject cam;
    public float parallaxEffect;
    private float lenght;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position.x;
        lenght = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float distance = cam.transform.position.x * parallaxEffect;
        transform.position = new Vector3(startPos + distance, transform.position.y,transform.position.z);
        float movement = cam.transform.position.x * (1-parallaxEffect);

        if (movement > startPos + lenght)
        {
            startPos += lenght;
        }
        else if (movement < startPos - lenght)
        {
            startPos -= lenght;
        }
    }
}
