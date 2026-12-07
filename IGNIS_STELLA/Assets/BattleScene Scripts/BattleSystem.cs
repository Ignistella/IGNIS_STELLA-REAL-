using UnityEngine;
using TMPro;
using System.Collections;
using System;
using JetBrains.Annotations;
using UnityEngine.SceneManagement;
using System.Security.Cryptography.X509Certificates;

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
    public TextMeshProUGUI timerText;
    public BattleHUD playerHUD;
    public BattleHUD enemyHUD;

    public BattleState state;
    Coroutine playerTurnTimer;
    int nextAttackDamageReductionPercent;
    int dodgeChancePercent;
    bool megattack;
    bool JustDefended;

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
        int playerdamage = UnityEngine.Random.Range(100, 301);
        bool isDead = enemyUnit.TakeDamage(playerdamage);

        enemyHUD.SetHP(enemyUnit.currentHP);
        dialogueText.text = enemyUnit.unitname + " takes " + playerdamage + " damage! ";

        if (playerUnit.currentMP + 10 > playerUnit.maxMP)
        {
            playerUnit.currentMP = playerUnit.maxMP;
        }else
        {
            playerUnit.currentMP += 10;
        }
        playerHUD.SetMP(playerUnit.currentMP);

        yield return new WaitForSeconds(2f);

        if(isDead)
        {
            state = BattleState.WON;
            yield return StartCoroutine(EndBattle());

        }
    }

    IEnumerator EnemyTurn()
    {
        int Enemyattack = UnityEngine.Random.Range(1,101);
        bool playerIsDead = false;
        bool enemyIsDead = false;
        if (megattack)
        {   
            megattack = false;

            if (JustDefended)
            {
                dialogueText.text = "Yaldabaoth cast sakla's blasphemy ";
                yield return new WaitForSeconds(2f);

                dialogueText.text = playerUnit.unitname + " PARRY IT!!!";
                yield return new WaitForSeconds(2f);

                int parrydamage = UnityEngine.Random.Range(2000, 3000);
                enemyIsDead = enemyUnit.TakeDamage(parrydamage);
                dialogueText.text = enemyUnit.unitname + " takes " + parrydamage + " damage from the parry!";
                yield return new WaitForSeconds(2f);
            }else
            {
                dialogueText.text = "Yaldabaoth cast sakla's blasphemy ";
                playerIsDead = playerUnit.TakeDamage(5000);

            }
        }
        else if (Enemyattack >= 1 && Enemyattack <= 75)
        {
            dialogueText.text = enemyUnit.unitname + "attacks!";

            yield return new WaitForSeconds(1f);
            int enemyDamage = UnityEngine.Random.Range(200, 600);
            bool dodged = UnityEngine.Random.Range(0, 101) < dodgeChancePercent;
            int damageTaken = 0;

            if (dodged)
            {
                playerUnit.Heal(40);
                playerUnit.currentMP = Mathf.Min(playerUnit.currentMP + 100, playerUnit.maxMP);
                dialogueText.text = playerUnit.unitname + " dodged the attack";
            }
            else
            {
                damageTaken = Mathf.RoundToInt(enemyDamage * (1f - nextAttackDamageReductionPercent / 100f));
                playerIsDead = playerUnit.TakeDamage(damageTaken);
                dialogueText.text = playerUnit.unitname + " takes " + damageTaken + " damage! ";
            }
        }
        else
        {
            megattack = true;
            dialogueText.text = "Yaldabaoth prepares a special attack";
            yield return new WaitForSeconds(2f);
        }

        dodgeChancePercent = 0;
        nextAttackDamageReductionPercent = 0;
        JustDefended = false;

        playerHUD.SetHP(playerUnit.currentHP);
        playerHUD.SetMP(playerUnit.currentMP);
        

        yield return new WaitForSeconds(1f);

        if (enemyIsDead)
        {
            state = BattleState.WON;
            yield return StartCoroutine(EndBattle());
        }
        else if (playerIsDead)
        {
            state = BattleState.LOST;
            yield return StartCoroutine(EndBattle());
        }else
        {
            yield return PlayerTurn();
        }
    }


    IEnumerator EndBattle()
    {
        if (state == BattleState.WON)
        {
            dialogueText.text = "You won...??";
        } else if (state == BattleState.LOST)
        {
            dialogueText.text = "how shameful that you thought you could win...";
        }
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("END");
    }

// TURNO DO PLAYER AQUI 
    IEnumerator PlayerTurn()
    {
        if (playerUnit.currentHP > playerUnit.maxHP)
        {
            int overheal = playerUnit.currentHP - playerUnit.maxHP;
            int overhealLoss = Mathf.CeilToInt(overheal / 2f);
            playerUnit.currentHP -= overhealLoss;
            playerHUD.SetHP(playerUnit.currentHP);
            dialogueText.text = "the life excess slowly fades away.";
            yield return new WaitForSeconds(2f);
        }
        
        if (playerUnit.currentMP > playerUnit.maxMP)
        {
            playerUnit.currentMP = playerUnit.maxMP;
            playerHUD.SetMP(playerUnit.currentMP);
        }

        dialogueText.text = "ACT!!! ";
        state = BattleState.PLAYERTURN;
        playerTurnTimer = StartCoroutine(PlayerTurnTimer());
    }

    IEnumerator PlayerTurnTimer()
    {
        for (int seconds = 10; seconds > 0; seconds--)
        {
            timerText.text = "Time: " + seconds;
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
        if (playerUnit.currentMP < 20)
        {
            dialogueText.text = "you dont have enough mana";
        }else
        {  
        playerUnit.Heal(20);
        playerUnit.currentMP = Mathf.Max(playerUnit.currentMP - 20, 0);

        playerHUD.SetHP(playerUnit.currentHP);
        playerHUD.SetMP(playerUnit.currentMP);
        dialogueText.text = "you feel healthier! ";
        }
        yield return new WaitForSeconds(2f);

    }

    IEnumerator PlayerDefense()
    {
        JustDefended = true;
        nextAttackDamageReductionPercent = UnityEngine.Random.Range(20, 61);
        dialogueText.text = playerUnit.unitname + " protects yourself by "
            + nextAttackDamageReductionPercent + "%!";
        playerUnit.currentMP = Mathf.Min(playerUnit.currentMP + 150, playerUnit.maxMP);
        playerHUD.SetMP(playerUnit.currentMP);


        yield return new WaitForSeconds(2f);
        yield return EnemyTurn();
    }

    void Playerdodge()
    {
        dodgeChancePercent = Mathf.Min(dodgeChancePercent + 1, 100);
        dialogueText.text = "Dodge chance for the next attack: " + dodgeChancePercent + "%";
    }

    IEnumerator playertalk()
    {
        dialogueText.text = "there's no talking out of this battle";
        yield return new WaitForSeconds(2f);
        yield return EnemyTurn();
    }

//COMANDO DO BOTAO DE ATAQUE
    public void OnAttackButton()
    {
        if (state != BattleState.PLAYERTURN)
            return;


        StartCoroutine(PlayerAttack());
    }
    public void OndefenseButton()
    {
        if (state != BattleState.PLAYERTURN)
            return;

        EndPlayerTurn();
        StartCoroutine(PlayerDefense());
    }

        public void OnHealButton()
    {
        if (state != BattleState.PLAYERTURN)
            return;

        StartCoroutine(PlayerHeal());

    }

        public void OndodgeButton()
    {
        if (state != BattleState.PLAYERTURN)
            return;

        Playerdodge();
    }

    public void OntalkButton()
    {
        if (state != BattleState.PLAYERTURN)
        return;

        EndPlayerTurn();
        StartCoroutine(playertalk());
    }

    
}
