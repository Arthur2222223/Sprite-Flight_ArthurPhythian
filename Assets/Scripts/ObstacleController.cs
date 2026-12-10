/**************************************************************
- This script is attached to each obstacle in the scene
- Its purpose is to give each obstacle a random size and speed
*
- Arthur Phythian
- [12/07/26 v1.0
**************************************************************/
using UnityEngine;

public class ObstacleController : MonoBehaviour
{
    public float minScale = 0.7f;
    public float maxScale = 1.5f;
    public float minSpeed = 2f;
    public float maxSpeed = 6f;
    public float destroyX = -12f;

    private float speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float size = Random.Range(minScale, maxScale);
        transform.localScale = new Vector3(size, size, 1f);

        speed = Random.Range(minSpeed, maxSpeed);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);

        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }
}