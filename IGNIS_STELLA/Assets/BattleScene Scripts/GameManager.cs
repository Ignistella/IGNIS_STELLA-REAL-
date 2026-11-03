using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Scene Names")]
    [SerializeField] private string worldSceneName = "WorldScene";
    [SerializeField] private string battleSceneName = "BattleScene";

    // Inimigo que será enfrentado
    public EnemyData CurrentEnemy { get; private set; }
    
    // Posição do jogador antes da batalha
    public Vector3 PlayerWorldPosition { get; private set; }

    // Indica se estamos retornando de uma batalha
    public bool ReturningFromBattle { get; private set; }

    private void Awake()
    {
        // Impede a criação de dois GameManagers
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Mantém o GameManager quando trocamos de cena
        DontDestroyOnLoad(gameObject);
    }

    public void StartBattle(EnemyData enemy, Vector3 playerPosition)
    {
        if (enemy == null)
        {
            Debug.LogError("Tentativa de iniciar batalha sem inimigo.");
            return;
        }

        // Guarda o inimigo
        CurrentEnemy = enemy;

        // Guarda onde o jogador estava
        PlayerWorldPosition = playerPosition;

        ReturningFromBattle = false;

        Debug.Log("Iniciando batalha contra: " + enemy.enemyName);

        SceneManager.LoadScene(battleSceneName);
    }

    public void EndBattle()
    {
        Debug.Log("Batalha terminou.");

        ReturningFromBattle = true;

        SceneManager.LoadScene(worldSceneName);
    }

    public void ClearBattleData()
    {
        CurrentEnemy = null;
        ReturningFromBattle = false;
    }
    
}