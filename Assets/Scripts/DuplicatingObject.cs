using UnityEngine;

public class DuplicatingObject : MonoBehaviour


{
    [SerializeField] private Transform leftSide;
    [SerializeField] private Transform rightSide;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Collider2D leftCollider = leftSide.GetComponent<Collider2D>();
        Collider2D rightCollider = rightSide.GetComponent<Collider2D>();

        if (leftCollider.IsTouching(collision))
        {
            Instantiate(Resources.Load<GameObject>("RedCircle"),
                rightSide.position + Vector3.right,
                Quaternion.identity);
        }

        if (rightCollider.IsTouching(collision))
        {
            Instantiate(Resources.Load<GameObject>("RedCircle"),
                leftSide.position + Vector3.left,
                Quaternion.identity);
        }

        Destroy(leftSide.gameObject);
        Destroy(rightSide.gameObject);
    }
}



