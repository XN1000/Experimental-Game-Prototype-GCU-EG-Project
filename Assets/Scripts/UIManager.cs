using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public TMP_Text playerKillText;

    public TMP_Text enemyKillText;

    public TMP_Text controlsTipText;

    public TMP_Text controlsLayoutText;

    public TMP_Text tutorialText;

    public TMP_Text turnText;

    public TMP_Text turnCountdownText;

    public Image canShootIndicator;

    private bool controlsToggle = false;

    public PlayerMovement playerMovement;

    public EnemyMovement enemyMovement;

    public TurnManager turnManager;

    void Start()
    {
        enemyMovement = GameObject.FindGameObjectWithTag("Enemy").GetComponent<EnemyMovement>();
        playerMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        turnManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<TurnManager>();
        canShootIndicator.GetComponent<Image>();

        playerKillText.text = "You have been killed.";
        enemyKillText.text = "You have survived.";
        controlsTipText.text = "Press F1 for instructions";
        controlsLayoutText.text = "Left Mouse: Shoot\nWASD: Move\nF: Distraction";
        tutorialText.text = "The enemy is in the room with you.\nNeither of you can see each other.\nUse your abilities to outsmart it.";
    }

    void Update()
    {
        PlayerWin();

        PlayerLoss();

        ControlsToggle();

        TurnNotice();

        CountdownNotice();

        ShootingNotice();
    }

    void PlayerWin()
    {
        if (playerMovement.enemyIsHit == true)
        {
            playerKillText.enabled = true;
            StartCoroutine(PauseTime());
            controlsToggle = false;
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
            controlsToggle = false;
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

    void ControlsToggle()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            controlsToggle = !controlsToggle;
        }

        if (controlsToggle == true)
        {
            controlsTipText.enabled = false;
            controlsLayoutText.enabled = true;
            tutorialText.enabled = true;
        }
        else
        {
            controlsTipText.enabled = true;
            controlsLayoutText.enabled = false;
            tutorialText.enabled = false;
        }
    }

    void TurnNotice()
    {
        if (turnManager.isPlayersTurn)
        {
            turnText.text = "Your Move.";
            turnCountdownText.enabled = true;
        }
        else
        {
            turnText.text = "Its Move.";
            turnCountdownText.enabled = false;
        }
    }

    void CountdownNotice()
    {
        turnCountdownText.text = Mathf.RoundToInt(playerMovement.choiceTimer).ToString();
    }

    void ShootingNotice()
    {
        if (playerMovement.canFire)
        {
            canShootIndicator.GetComponent<Image>().color = Color.white;
        }
        else
        {
            canShootIndicator.GetComponent<Image>().color = Color.dimGray;
        }
    }
}