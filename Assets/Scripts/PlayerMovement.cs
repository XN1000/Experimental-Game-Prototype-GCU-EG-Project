using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 7.5f;

    [SerializeField] private float movementLength = 1f;

    [SerializeField] private float bulletSpeed = 75f;

    [SerializeField] private bool hasHitWall = false;
    
    public Transform pointOfMovement;

    public Transform bulletPoint;

    private Vector2 mousePosition;

    private Vector2 movementCueOffsetTotal;

    private Vector2 movementCueOffsetX;

    private Vector2 movementCueOffsetY;

    public GameObject bulletObj;

    public GameObject movementCue;

    public Camera mainCam;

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

        Shooting();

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
                Echolocation();
                turnManager.ChangeTurns();
            }
            else if (Mathf.Abs(Input.GetAxisRaw("Vertical")) == 1f)

            if (Mathf.Abs(Input.GetAxisRaw("Vertical")) == 1f && turnManager.isPlayersTurn)
            {
                pointOfMovement.position += new Vector3(0f, Input.GetAxisRaw("Vertical"), 0f);
                Echolocation();
                turnManager.ChangeTurns();
            }
        }

        mousePosition = mainCam.ScreenToWorldPoint(Input.mousePosition);
        Rigidbody2D playerRB = GetComponent<Rigidbody2D>();
        Vector2 aimDirection = mousePosition -playerRB.position;
        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg - 90f;
        playerRB.rotation = angle;
    }

    /*void EcholocationX()
    {
        int randomChance = 0;
        randomChance = Random.Range(1, 3);

        if (randomChance == 1)
        {
            movementCueOffsetX = new Vector2(1f, 0f);
        }
        else if (randomChance == 2)
        {
            movementCueOffsetX = new Vector2(-1f, 0f);
        }

        movementCueOffsetX = new Vector2(1f, 0f);

        Vector2 playerPos = pointOfMovement.position;

        GameObject echolocation = Instantiate(movementCue, playerPos * movementCueOffsetX, Quaternion.identity);
        Destroy(echolocation, 2f);
    }

    void EcholocationY()
    {
        int randomChance = 0;
        randomChance = Random.Range(1, 3);

        if (randomChance == 1)
        {
            movementCueOffsetY = new Vector2(0f, 1f);
        }
        else if (randomChance == 2)
        {
            movementCueOffsetY = new Vector2(0f, -1f);
        }

        movementCueOffsetY = new Vector2(0f, 1f);

        Vector2 playerPos = pointOfMovement.position;

        GameObject echolocation = Instantiate(movementCue, playerPos * movementCueOffsetY, Quaternion.identity);
        Destroy(echolocation, 2f);
    }*/

    void Echolocation()
    {
        Vector2 playerPos = pointOfMovement.position;

        GameObject echolocation = Instantiate(movementCue, playerPos, Quaternion.identity);
        Destroy(echolocation, 2f);
    }

    void FakeEcholocation()
    {

    }

    void Shooting()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && turnManager.isPlayersTurn)
        {
            GameObject boolet = Instantiate(bulletObj, bulletPoint.position, bulletPoint.rotation);
            Rigidbody2D bulletRB = boolet.GetComponent<Rigidbody2D>();
            bulletRB.AddForce(bulletPoint.up * bulletSpeed, ForceMode2D.Impulse);
            Destroy(boolet, 1f);
            turnManager.ChangeTurns();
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