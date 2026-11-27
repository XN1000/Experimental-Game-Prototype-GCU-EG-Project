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
        randomChance = Random.Range(1, 4);

        if (randomChance == 1)
        {
            enemyMovement.Move();
        }
        else if (randomChance == 2)
        {
            enemyMovement.Attack();
        }
        else
        {
            enemyMovement.FakeOut();
        }
    }
}