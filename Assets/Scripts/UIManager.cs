using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public TMP_Text playerKillText;

    public TMP_Text enemyKillText;

    public PlayerMovement playerMovement;

    public EnemyMovement enemyMovement;

    void Start()
    {
        playerKillText.text = "You have been killed.";
        enemyKillText.text = "You have survived.";

        enemyMovement = GameObject.FindGameObjectWithTag("Enemy").GetComponent<EnemyMovement>();
        playerMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
    }

    void Update()
    {
        PlayerWin();

        PlayerLoss();
    }

    void PlayerWin()
    {
        if (playerMovement.enemyIsHit == true)
        {
            playerKillText.enabled = true;
            StartCoroutine(PauseTime());
        }
        else
        {
            playerKillText.enabled = false;
        }
    }

    void PlayerLoss()
    {
        if (enemyMovement.playerIsHit == true)
        {
            enemyKillText.enabled = true;
            StartCoroutine(PauseTime());
        }
        else
        {
            enemyKillText.enabled = false;
        }
    }

    IEnumerator PauseTime()
    {
        yield return new WaitForSeconds(1.5f);
        Time.timeScale = 0f;
    }
}