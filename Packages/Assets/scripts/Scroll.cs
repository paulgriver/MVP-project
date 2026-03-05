using UnityEngine;

public class Scroll : MonoBehaviour
{
    public float scrollSpeed = -10;
    public Rigidbody2D pipeRigidbody;

    void Start()
    {
        pipeRigidbody = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        pipeRigidbody.linearVelocity = new Vector2(scrollSpeed + GameManager.instance.globalspeed, 0);

        if (transform.position.x < -30)
        {
            Destroy(this.gameObject);
        }
    }
}
