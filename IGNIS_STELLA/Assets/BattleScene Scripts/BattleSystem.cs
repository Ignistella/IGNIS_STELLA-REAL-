using UnityEngine;
using TMPro;
using System.Collections;
using System;
using JetBrains.Annotations;

public enum BattleState { START, PLAYERTURN, ENEMYTURN, WON, LOST }

public class BattleSystem : MonoBehaviour
{
    
    public GameObject playerPrefab;
    public GameObject enemyPrefab;

    public Transform enemyBattleStation;
    public Transform playerBattleStation;

    Unit playerUnit;
    Unit enemyUnit;

    public TextMeshProUGUI dialogueText;
    public BattleHUD playerHUD;
    public BattleHUD enemyHUD;

    public BattleState state;
    Coroutine playerTurnTimer;

    void Start()
    {
        state = BattleState.START;
        StartCoroutine(SetupBattle());
    }

    IEnumerator SetupBattle()
    {
        GameObject playerGO = Instantiate(playerPrefab, playerBattleStation);
        playerUnit = playerGO.GetComponent<Unit>();

        GameObject enemyGO = Instantiate(enemyPrefab, enemyBattleStation);
        enemyUnit = enemyGO.GetComponent<Unit>();
        
        dialogueText.text = enemyUnit.unitname + "Challenges you! ";

        playerHUD.SetHUD(playerUnit);
        enemyHUD.SetHUD(enemyUnit);

        yield return new WaitForSeconds(2f);

        yield return PlayerTurn();

    }

    IEnumerator PlayerAttack()
    {
        bool isDead = enemyUnit.TakeDamage(playerUnit.damage);

        enemyHUD.SetHP(enemyUnit.currentHP);
        dialogueText.text = enemyUnit.unitname + " takes " + playerUnit.damage + " damage! ";

        yield return new WaitForSeconds(2f);

        if(isDead)
        {
            state = BattleState.WON;
            EndBattle(); 

        } else
        {
            yield return EnemyTurn();
        }
    }

    IEnumerator EnemyTurn()
    {
        dialogueText.text = enemyUnit.unitname + "attacks!";

        yield return new WaitForSeconds(1f);

        bool isDead = playerUnit.TakeDamage(enemyUnit.damage);

        playerHUD.SetHP(playerUnit.currentHP);
        dialogueText.text = playerUnit.unitname + " takes " + enemyUnit.damage + " damage! ";
        

        yield return new WaitForSeconds(1f);

        if(isDead)
        {
            state = BattleState.LOST;
            EndBattle();
        }else
        {
            yield return PlayerTurn();
        }
    }


    void EndBattle()
    {
        if (state == BattleState.WON)
        {
            dialogueText.text = "You won...??";
        } else if (state == BattleState.LOST)
        {
            dialogueText.text = "how shameful that you thought you could win...";
        }
    }

// TURNO DO PLAYER AQUI 
    IEnumerator PlayerTurn()
    {
        if (playerUnit.currentHP > playerUnit.maxHP)
        {
            playerUnit.currentHP -= 20;
            playerHUD.SetHP(playerUnit.currentHP);
            dialogueText.text = "the life excess slowly fades away.";
            yield return new WaitForSeconds(2f);
        }

        dialogueText.text = "Choose an action: ";
        state = BattleState.PLAYERTURN;
        playerTurnTimer = StartCoroutine(PlayerTurnTimer());
    }

    IEnumerator PlayerTurnTimer()
    {
        for (int seconds = 10; seconds > 0; seconds--)
        {
            dialogueText.text = "Choose an action: " + seconds;
            yield return new WaitForSeconds(1f);
        }

        playerTurnTimer = null;
        if (state != BattleState.PLAYERTURN)
            yield break;

        state = BattleState.ENEMYTURN;
        dialogueText.text = "Time is up!";
        yield return EnemyTurn();
    }

    void EndPlayerTurn()
    {
        state = BattleState.ENEMYTURN;
        if (playerTurnTimer != null)
        {
            StopCoroutine(playerTurnTimer);
            playerTurnTimer = null;
        }
    }

    IEnumerator PlayerHeal()
    {
        playerUnit.Heal(20);

        playerHUD.SetHP(playerUnit.currentHP);
        dialogueText.text = "you feel healthier! ";

        yield return new WaitForSeconds(2f);

        yield return EnemyTurn();
    }
//COMANDO DO BOTAO DE ATAQUE
    public void OnAttackButton()
    {
        if (state != BattleState.PLAYERTURN)
            return;

        EndPlayerTurn();
        StartCoroutine(PlayerAttack());

    }

        public void OnHealButton()
    {
        if (state != BattleState.PLAYERTURN)
            return;

        EndPlayerTurn();
        StartCoroutine(PlayerHeal());

    }

    
}
