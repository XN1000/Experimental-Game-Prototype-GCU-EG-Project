using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private float movementSpeed = 7.5f;

    private float movementLength = 1f;

    private float bulletSpeed = 80f;

    public float choiceTimer = 15f;

    private bool canFire = true;

    public bool enemyIsHit = false;
    
    public Transform pointOfMovement;

    public Transform bulletPoint;

    private Vector2 mousePosition;

    private Vector2 movementCueOffsetX;

    private Vector2 movementCueOffsetY;

    public GameObject bulletObj;

    public GameObject movementCue;

    public GameObject shotFiredCue;

    public GameObject muzzleFlash;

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

        FakeOut();

        ChoiceTiming();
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

    void Echolocation()
    {
        Vector2 playerPos = pointOfMovement.position;

        GameObject echolocation = Instantiate(movementCue, playerPos, Quaternion.identity);
        Destroy(echolocation, 3f);
    }

    void FakeEcholocationX()
    {
        Vector2 playerPos = pointOfMovement.position;

        movementCueOffsetX = new Vector2(1f, 0f);

        int randomChance = 0;
        randomChance = Random.Range(1, 3);

        if (randomChance == 1)
        {
            GameObject fakeEcholocation = Instantiate(movementCue, playerPos + movementCueOffsetX, Quaternion.identity);
            Destroy(fakeEcholocation, 3f);
        }
        else
        {
            GameObject fakeEcholocation = Instantiate(movementCue, playerPos - movementCueOffsetX, Quaternion.identity);
            Destroy(fakeEcholocation, 3f);
        }
    }

    void FakeEcholocationY()
    {
        Vector2 playerPos = pointOfMovement.position;

        movementCueOffsetY = new Vector2(0f, 1f);

        int randomChance = 0;
        randomChance = Random.Range(1, 3);

        if (randomChance == 1)
        {
            GameObject fakeEcholocation = Instantiate(movementCue, playerPos + movementCueOffsetY, Quaternion.identity);
            Destroy(fakeEcholocation, 3f);
        }
        else
        {
            GameObject fakeEcholocation = Instantiate(movementCue, playerPos - movementCueOffsetY, Quaternion.identity);
            Destroy(fakeEcholocation, 3f);
        }
    }

    void FakeOut()
    {
        if (Input.GetKeyDown(KeyCode.F) && turnManager.isPlayersTurn)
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
    }

    void Shooting()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && turnManager.isPlayersTurn && canFire)
        {
            GameObject boolet = Instantiate(bulletObj, bulletPoint.position, bulletPoint.rotation);
            Rigidbody2D bulletRB = boolet.GetComponent<Rigidbody2D>();
            bulletRB.AddForce(bulletPoint.up * bulletSpeed, ForceMode2D.Impulse);
            Destroy(boolet, 1f);

            GameObject flash = Instantiate(muzzleFlash, bulletPoint.position, bulletPoint.rotation);
            Destroy(flash, 0.05f);

            turnManager.ChangeTurns();

            canFire = false;

            if (canFire == false)
            {
                StartCoroutine(ResetFiringAbiltity());
            }
        }
    }

    IEnumerator ResetFiringAbiltity()
    {
        yield return new WaitForSeconds(17f);
        canFire = true;
    }

    void ChoiceTiming()
    {
        if (turnManager.isPlayersTurn)
        {
            if(choiceTimer > 0)
            {
                choiceTimer -= Time.deltaTime;
            }
            else if (choiceTimer < 0)
            {
                choiceTimer = 0;
                turnManager.ChangeTurns();
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("EnemyBullet"))
        {
            Destroy(other.gameObject);
            enemyIsHit = true;
        }
    }
}