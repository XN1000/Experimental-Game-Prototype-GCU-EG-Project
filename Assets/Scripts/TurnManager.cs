using System.Collections;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public bool isPlayersTurn;
    private EnemyMovement enemyMovement;

    private PlayerMovement playerMovement;


    void Start()
    {
        isPlayersTurn = true;
        enemyMovement = GameObject.FindGameObjectWithTag("Enemy").GetComponent<EnemyMovement>();
        playerMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
    }

    void Update()
    {
        
    }

    public void ChangeTurns()
    {
        isPlayersTurn = !isPlayersTurn;

        if (!isPlayersTurn)
        {
            StartCoroutine(EnemysTurn());
        }
        else if (isPlayersTurn)
        {
            playerMovement.choiceTimer = 15f;
        }
    }

    private IEnumerator EnemysTurn()
    {
        yield return new WaitForSeconds(2);

        int randomChance = 0;
        randomChance = Random.Range(1, 5);

        if (randomChance == 1)
        {
            enemyMovement.Move();
        }
        else if (randomChance == 2)
        {
            enemyMovement.Attack();
        }
        else if (randomChance == 3)
        {
            enemyMovement.FakeOut();
        }
        else
        {
            enemyMovement.SkipTurn();
        }
    }
}