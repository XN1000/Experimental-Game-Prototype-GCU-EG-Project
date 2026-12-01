using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public TMP_Text playerKillText;

    public TMP_Text enemyKillText;

    public TMP_Text controlsTipText;

    public TMP_Text controlsLayoutText;

    public TMP_Text tutorialText;

    private bool controlsToggle = false;

    public PlayerMovement playerMovement;

    public EnemyMovement enemyMovement;

    void Start()
    {
        playerKillText.text = "You have been killed.";
        enemyKillText.text = "You have survived.";
        controlsTipText.text = "Press F1 for instructions";
        controlsLayoutText.text = "Left Mouse: Shoot\nWASD: Move\nF: Distraction";
        tutorialText.text = "The enemy is in the room with you.\nNeither of you can see each other.\nUse your abilities to outsmart it.";

        enemyMovement = GameObject.FindGameObjectWithTag("Enemy").GetComponent<EnemyMovement>();
        playerMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
    }

    void Update()
    {
        PlayerWin();

        PlayerLoss();

        ControlsToggle();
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
}