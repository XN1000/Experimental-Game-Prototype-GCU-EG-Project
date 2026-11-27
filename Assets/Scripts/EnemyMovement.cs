using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 7.5f;

    [SerializeField] private float movementLength = 1f;
    
    public Transform pointOfMovement;

    public GameObject bulletObj;

    public GameObject movementCue;

    private Vector2 movementCueOffsetX;

    private Vector2 movementCueOffsetY;

    private TurnManager turnManager;


    void Start()
    {
        pointOfMovement.parent = null;
        turnManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<TurnManager>();
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, pointOfMovement.position, movementSpeed * Time.deltaTime);
    }

    public void Move()
    {
        int randomChance = 0;
        randomChance = Random.Range(1, 4);

        if (Vector3.Distance(transform.position, pointOfMovement.position) <= movementLength)
        {
            if (randomChance == 1)
            {
                pointOfMovement.position = new Vector3(transform.position.x + movementLength, transform.position.y);
                Echolocation();
                turnManager.ChangeTurns();
            }
            else if (randomChance == 2)
            {
                pointOfMovement.position = new Vector3(transform.position.x, transform.position.y - movementLength);
                Echolocation();
                turnManager.ChangeTurns();
            }
            else if (randomChance == 3)
            {
                pointOfMovement.position = new Vector3(transform.position.x - movementLength, transform.position.y);
                Echolocation();
                turnManager.ChangeTurns();
            }
            /*else if (randomChance == 4)
            {
                pointOfMovement.position = new Vector3(transform.position.x, transform.position.y + movementLength);
                Echolocation();
                turnManager.ChangeTurns();
            }*/
        }
    }

    void Echolocation()
    {
        Vector2 enemyPos = pointOfMovement.position;

        GameObject echolocation = Instantiate(movementCue, enemyPos, Quaternion.identity);
        Destroy(echolocation, 2f);
    }

    void FakeEcholocationX()
    {
        Vector2 enemyPos = pointOfMovement.position;

        movementCueOffsetX = new Vector2(1f, 0f);

        int randomChance = 0;
        randomChance = Random.Range(1, 3);

        if (randomChance == 1)
        {
            GameObject fakeEcholocation = Instantiate(movementCue, enemyPos + movementCueOffsetX, Quaternion.identity);
            Destroy(fakeEcholocation, 1.1f);
        }
        else
        {
            GameObject fakeEcholocation = Instantiate(movementCue, enemyPos - movementCueOffsetX, Quaternion.identity);
            Destroy(fakeEcholocation, 1.1f);
        }
    }

    void FakeEcholocationY()
    {
        Vector2 enemyPos = pointOfMovement.position;

        movementCueOffsetY = new Vector2(0f, 1f);

        int randomChance = 0;
        randomChance = Random.Range(1, 3);

        if (randomChance == 1)
        {
            GameObject fakeEcholocation = Instantiate(movementCue, enemyPos + movementCueOffsetY, Quaternion.identity);
            Destroy(fakeEcholocation, 1.1f);
        }
        else
        {
            GameObject fakeEcholocation = Instantiate(movementCue, enemyPos - movementCueOffsetY, Quaternion.identity);
            Destroy(fakeEcholocation, 1.1f);
        }
    }

    public void FakeOut()
    {
        int randomChance = 0;
        randomChance = Random.Range(1, 3);

        if (randomChance == 1)
        {
            FakeEcholocationX();
            turnManager.ChangeTurns();
        }
        else
        {
            FakeEcholocationY();
            turnManager.ChangeTurns();
        }
    }

    public void Attack()
    {

        turnManager.ChangeTurns();
    }
}