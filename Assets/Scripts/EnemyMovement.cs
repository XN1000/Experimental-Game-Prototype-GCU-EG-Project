using UnityEngine;
using UnityEngine.Audio;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 7.5f;

    [SerializeField] private float movementLength = 1f;

    [SerializeField] private float bulletSpeed = 100f;
    
    public Transform pointOfMovement;

    public Transform bulletPoint;

    public GameObject bulletObj;

    public GameObject movementCue;

    public GameObject playerShotCue;

    public GameObject muzzleFlash;

    private GameObject playerMovementCue;

    private Vector2 movementCuePos;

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
        randomChance = Random.Range(1, 5);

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
            else
            {
                pointOfMovement.position = new Vector3(transform.position.x, transform.position.y + movementLength);
                Echolocation();
                turnManager.ChangeTurns();
            }
        }
    }

    void Echolocation()
    {
        Vector2 enemyPos = pointOfMovement.position;

        GameObject echolocation = Instantiate(movementCue, enemyPos, Quaternion.identity);
        Destroy(echolocation, 3f);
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
            Destroy(fakeEcholocation, 3f);
        }
        else
        {
            GameObject fakeEcholocation = Instantiate(movementCue, enemyPos - movementCueOffsetX, Quaternion.identity);
            Destroy(fakeEcholocation, 3f);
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
            Destroy(fakeEcholocation, 3f);
        }
        else
        {
            GameObject fakeEcholocation = Instantiate(movementCue, enemyPos - movementCueOffsetY, Quaternion.identity);
            Destroy(fakeEcholocation, 3f);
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
        playerMovementCue = GameObject.FindGameObjectWithTag("PlayerMovementCue");

        if (playerMovementCue == null)
        {
            AlternateChoice();
            turnManager.ChangeTurns();
        }
        else
        {
            Shoot();
            turnManager.ChangeTurns();
        }

        //playerShotCue = GameObject.FindGameObjectWithTag("ShotFiredCue");

        /*if (playerShotCue == null)
        {
            AlternateChoice();
            turnManager.ChangeTurns();
        }
        else
        {
            Shoot();
            turnManager.ChangeTurns();
        }*/
    }

    void Shoot()
    {
        /*GameObject boolet = Instantiate(bulletObj, bulletPoint.position, bulletPoint.rotation);
        Rigidbody2D bulletRB = boolet.GetComponent<Rigidbody2D>();
        bulletRB.AddForce(bulletPoint.up * bulletSpeed, ForceMode2D.Impulse);
        Destroy(boolet, 1f);*/

        GameObject boolet = Instantiate(bulletObj, bulletPoint.position, bulletPoint.rotation);
        Rigidbody2D bulletRB = boolet.GetComponent<Rigidbody2D>();
        Vector2 bulletDirection = playerMovementCue.transform.position - transform.position;
        bulletRB.linearVelocity = new Vector2 (bulletDirection.x, bulletDirection.y).normalized * bulletSpeed;
        Destroy(boolet, 1f);

        GameObject flash = Instantiate(muzzleFlash, bulletPoint.position, bulletPoint.rotation);
        Destroy(flash, 0.05f);
    }

    void AlternateChoice()
    {
        int randomChance = 0;
        randomChance = Random.Range(1, 3);

        if (randomChance == 1)
        {
            Move();
        }
        else
        {
            FakeOut();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "PlayerBullet")
        {
            Debug.Log("Enemy hit by bullet!");
            //Destroy(other.gameObject);
            PlayerWin();
        }
    }

    void PlayerWin()
    {
        Debug.Log("Player Win!");
    }
}