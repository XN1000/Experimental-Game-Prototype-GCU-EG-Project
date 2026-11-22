using System.Collections;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public bool isPlayersTurn;
    private EnemyMovement enemyMovement;


    void Start()
    {
        isPlayersTurn = true;
        enemyMovement = GameObject.FindGameObjectWithTag("Enemy").GetComponent<EnemyMovement>();
    }

    void Update()
    {
        
    }

    private void EnemyAttack()
    {

        ChangeTurns();
    }

    private void EnemyMove()
    {

        ChangeTurns();
    }

    public void ChangeTurns()
    {
        isPlayersTurn = !isPlayersTurn;

        if (!isPlayersTurn)
        {
            StartCoroutine(EnemysTurn());
        }
    }

    private IEnumerator EnemysTurn()
    {
        yield return new WaitForSeconds(2);

        int randomChance = 0;
        randomChance = Random.Range(1, 3);

        if (randomChance == 1)
        {
            //enemyMovement.Move();
            EnemyMove();
        }
        else
        {
            //enemyMovement.Attack();
            EnemyAttack();
        }
    }
}