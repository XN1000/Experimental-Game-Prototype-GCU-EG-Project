using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 7.5f;

    [SerializeField] private float movementLength = 1f;
    
    public Transform pointOfMovement;

    private TurnManager turnManager;


    void Start()
    {
        pointOfMovement.parent = null;
        turnManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<TurnManager>();
    }

    void Update()
    {
        
    }

    public void Move()
    {
        int randomChance = 0;
        randomChance = Random.Range(1, 3);

        /*transform.position = Vector3.MoveTowards(transform.position, pointOfMovement.position, movementSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, pointOfMovement.position) <= movementLength)
        {
            if (!turnManager.isPlayersTurn)
            {
                if (randomChance == 1)
                {
                    pointOfMovement.position += new Vector3(Input.GetAxisRaw("Horizontal"), 0f, 0f);
                    turnManager.ChangeTurns();
                }
                else
                {
                    pointOfMovement.position += new Vector3(0f, Input.GetAxisRaw("Vertical"), 0f);
                    turnManager.ChangeTurns();
                }
            }
        }*/
    }

    public void Attack()
    {
        
    }
}