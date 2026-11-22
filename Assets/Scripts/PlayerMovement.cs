using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 7.5f;

    [SerializeField] private float movementLength = 1f;

    [SerializeField] private bool hasHitWall = false;
    
    public Transform pointOfMovement;

    private TurnManager turnManager;

    private EnemyMovement enemyMovement;


    void Start()
    {
        pointOfMovement.parent = null;
        turnManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<TurnManager>();
        enemyMovement = GameObject.FindGameObjectWithTag("Enemy").GetComponent<EnemyMovement>();
    }

    void Update()
    {
        Movement();

        if (hasHitWall)
        {
            return;
        }
    }

    void Movement()
    {
        transform.position = Vector3.MoveTowards(transform.position, pointOfMovement.position, movementSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, pointOfMovement.position) <= movementLength)
        {
            if (Mathf.Abs(Input.GetAxisRaw("Horizontal")) == 1f && turnManager.isPlayersTurn)
            {
                pointOfMovement.position += new Vector3(Input.GetAxisRaw("Horizontal"), 0f, 0f);
                turnManager.ChangeTurns();
            }
            else if (Mathf.Abs(Input.GetAxisRaw("Vertical")) == 1f)

            if (Mathf.Abs(Input.GetAxisRaw("Vertical")) == 1f && turnManager.isPlayersTurn)
            {
                pointOfMovement.position += new Vector3(0f, Input.GetAxisRaw("Vertical"), 0f);
                turnManager.ChangeTurns();
            }
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.tag == "Wall")
        {
            hasHitWall = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Wall")
        {
            hasHitWall = false;
        }
    }
}