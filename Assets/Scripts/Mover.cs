using UnityEngine;
using UnityEngine.InputSystem;

public class Mover : MonoBehaviour
{
    public Vector3 forward = Vector3.zero;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed = 3f;


    // Update is called once per frame
    void Update()
    {
        transform.Translate(forward * speed * Time.deltaTime);
    }

    public void onmove(InputValue value)
    {
        Vector2 direction = value.Get<Vector2>();
        forward.x = direction.x;
        forward.z = direction.y;
    }
}
