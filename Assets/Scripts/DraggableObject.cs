using UnityEngine;

public class DraggableObject : MonoBehaviour
{
    Vector3 offset;
    Vector3 mousePosition;
    public float maxSpeed = 10;
    Vector2 mouseForce;
    Vector3 lastPosition;

    bool selected = false;
    Rigidbody2D rb2d;

    private void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Get mouse position in world coordinates
        mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f; // important for 2D

        // Calculate mouse force if an object is selected
        if (selected)
        {
            mouseForce = (mousePosition - lastPosition) / Time.deltaTime;
            mouseForce = Vector2.ClampMagnitude(mouseForce, maxSpeed);
            lastPosition = mousePosition;
        }

        // Mouse button down: select object
        if (Input.GetMouseButtonDown(0))
        {
            Collider2D targetObject = Physics2D.OverlapPoint(mousePosition);

            if (targetObject && targetObject.gameObject == gameObject)
            { 
                rb2d.freezeRotation = false;
                offset = transform.position - mousePosition;
                lastPosition = mousePosition; // initialize lastPosition
                selected = true;
            }
        }

        // Mouse button up: release object
        if (Input.GetMouseButtonUp(0) && selected)
        {
            rb2d.velocity = Vector2.zero;
            rb2d.freezeRotation = true;
            selected = false;
        }
    }

    private void FixedUpdate()
    {
        if (selected)
        {
            rb2d.MovePosition(mousePosition + offset);
        }
    }
}
