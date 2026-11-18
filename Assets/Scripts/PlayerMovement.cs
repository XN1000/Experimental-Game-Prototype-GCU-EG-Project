using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 10f;

    [SerializeField] private float movementLength = 1f;

    public Transform pointOfMovement;

    public LayerMask movementDenial;


    void Start()
    {
        pointOfMovement.parent = null;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, pointOfMovement.position, movementSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, pointOfMovement.position) <= movementLength)
        {
                if (Mathf.Abs(Input.GetAxisRaw("Horizontal")) == 1f)
                {
                    if (!Physics2D.OverlapCircle(pointOfMovement.position += new Vector3(Input.GetAxisRaw("Horizontal"), 0f, 0f), 0.2f, movementDenial))
                    {
                        pointOfMovement.position += new Vector3(Input.GetAxisRaw("Horizontal"), 0f, 0f);
                    }
                }
                else if (Mathf.Abs(Input.GetAxisRaw("Vertical")) == 1f)

                if (Mathf.Abs(Input.GetAxisRaw("Vertical")) == 1f)
                {
                    if (!Physics2D.OverlapCircle(pointOfMovement.position += new Vector3(0f, Input.GetAxisRaw("Vertical"), 0f), 0.2f, movementDenial))
                    {
                        pointOfMovement.position += new Vector3(0f, Input.GetAxisRaw("Vertical"), 0f);
                    }
                }
        }
    }
}