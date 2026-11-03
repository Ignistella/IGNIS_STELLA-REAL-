using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class BattleManager : MonoBehaviour
{
    [Header("Enemy UI")]
    [SerializeField] private Image enemyImage;
    [SerializeField] private TMP_Text enemyNameText;
    [SerializeField] private TMP_Text enemyHPText;

    [Header("Battle UI")]
    [SerializeField] private TMP_Text battleMessageText;

    private EnemyData enemy;
    private int currentEnemyHP;

    private void Start()
    {
        // Verifica se existe GameManager
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager não encontrado.");
            return;
        }

        // Recupera o inimigo escolhido no mapa
        enemy = GameManager.Instance.CurrentEnemy;

        if (enemy == null)
        {
            Debug.LogError("BattleScene foi carregada sem um inimigo.");
            return;
        }

        // Define HP inicial
        currentEnemyHP = enemy.maxHP;

        SetupBattle();

        Debug.Log("Batalha iniciada contra " + enemy.enemyName);
    }

    private void Update()
    {
        // Pressionar Espaço encerra a batalha imediatamente para teste
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Tecla Espaço pressionada. Encerrando batalha para teste...");
            GameManager.Instance.EndBattle();
        }
    }

    private void SetupBattle()
    {
        // Nome
        if (enemyNameText != null)
        {
            enemyNameText.text = enemy.enemyName;
        }

        // Sprite
        if (enemyImage != null)
        {
            enemyImage.sprite = enemy.battleSprite;
        }

        // HP
        UpdateEnemyHP();

        // Mensagem
        if (battleMessageText != null)
        {
            battleMessageText.text = "Um " + enemy.enemyName + " apareceu! Aperte ESPAÇO para testar o retorno.";
        }
    }

    private void UpdateEnemyHP()
    {
        if (enemyHPText != null)
        {
            enemyHPText.text = $"HP: {currentEnemyHP} / {enemy.maxHP}";
        }
    }

    public void PlayerAttack()
    {
        if (enemy == null)
            return;

        int damage = CalculatePlayerDamage();

        currentEnemyHP -= damage;

        if (currentEnemyHP < 0)
        {
            currentEnemyHP = 0;
        }

        Debug.Log($"Jogador causou {damage} de dano.");

        if (battleMessageText != null)
        {
            battleMessageText.text = $"Você causou {damage} de dano!";
        }

        UpdateEnemyHP();

        if (currentEnemyHP <= 0)
        {
            EnemyDefeated();
        }
        else
        {
            EnemyTurn();
        }
    }

    private int CalculatePlayerDamage()
    {
        return Random.Range(10, 21);
    }

    private void EnemyTurn()
    {
        if (enemy == null)
            return;

        int damage = enemy.attack;

        Debug.Log($"{enemy.enemyName} atacou causando {damage} de dano.");

        if (battleMessageText != null)
        {
            battleMessageText.text = $"{enemy.enemyName} atacou!";
        }
    }

    private void EnemyDefeated()
    {
        Debug.Log($"{enemy.enemyName} foi derrotado!");

        if (battleMessageText != null)
        {
            battleMessageText.text = $"{enemy.enemyName} foi derrotado!";
        }

        Invoke(nameof(ReturnToWorld), 1.5f);
    }

    private void ReturnToWorld()
    {
        GameManager.Instance.EndBattle();
    }
}