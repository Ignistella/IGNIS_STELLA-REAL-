using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [Header("Movement Settings")]
    public float baseSpeed = 5f;
    public float runMultiplier = 1.8f;

    [Header("Random Encounter Settings")]
    [SerializeField] private float stepDistance = 1.2f;

    private float distanceTraveled = 0f;
    private Vector3 lastPosition;

    private EncounterZone currentZone;

    private Rigidbody2D rb;
    private Vector2 input;

    private bool isRunning;
    private bool isInBattle;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        lastPosition = transform.position;

        // Se voltamos de uma batalha,
        // recuperamos a posição anterior.
        if (GameManager.Instance != null &&
            GameManager.Instance.ReturningFromBattle)
        {
            transform.position = GameManager.Instance.PlayerWorldPosition;

            GameManager.Instance.ClearBattleData();

            lastPosition = transform.position;
        }
    }

    private void FixedUpdate()
    {
        // Não movimenta o jogador durante a transição/batalha
        if (isInBattle)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float currentSpeed =
            isRunning
                ? baseSpeed * runMultiplier
                : baseSpeed;

        rb.linearVelocity = input * currentSpeed;

        HandleEncounterStepCheck();
    }

    private void HandleEncounterStepCheck()
    {
        // Só verifica encontros se estiver dentro
        // de uma zona de encontro.
        if (currentZone == null)
            return;

        // Não verifica encontro se o jogador está parado.
        if (input.sqrMagnitude == 0)
            return;

        // Mede quanto o jogador realmente andou.
        float distanceThisFrame =
            Vector3.Distance(transform.position, lastPosition);

        distanceTraveled += distanceThisFrame;

        lastPosition = transform.position;

        // Quando atingir a distância configurada,
        // faz uma tentativa de encontro.
        if (distanceTraveled >= stepDistance)
        {
            distanceTraveled = 0f;

            TryTriggerEncounter();
        }
    }

    private void TryTriggerEncounter()
    {
        // 1 até 100
        int roll = Random.Range(1, 101);

        Debug.Log(
            $"Encounter roll: {roll} / {currentZone.encounterRate}"
        );

        if (roll <= currentZone.encounterRate)
        {
            StartEncounter();
        }
    }

    private void StartEncounter()
    {
        // Impede múltiplas batalhas
        isInBattle = true;

        // Para o jogador
        input = Vector2.zero;
        rb.linearVelocity = Vector2.zero;

        // Escolhe o inimigo
        EnemyData chosenEnemy = currentZone.GetRandomEnemy().enemyData;

        if (chosenEnemy == null)
        {
            Debug.LogError(
                "Não foi possível iniciar a batalha porque nenhum inimigo foi encontrado."
            );

            isInBattle = false;
            return;
        }

        Debug.Log(
            $"<color=red>ENCOUNTER TRIGGERED!</color> " +
            $"Engaged: {chosenEnemy.enemyName}"
        );

        // Inicia a batalha
        if (GameManager.Instance == null)
        {
            Debug.LogError(
                "GameManager não encontrado na cena."
            );

            isInBattle = false;
            return;
        }

        GameManager.Instance.StartBattle(
            chosenEnemy,
            transform.position
        );
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<EncounterZone>(out EncounterZone zone))
        {
            currentZone = zone;

            lastPosition = transform.position;

            distanceTraveled = 0f;

            Debug.Log(
                "Entrou na zona de encontro: " +
                zone.gameObject.name
            );
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<EncounterZone>(out EncounterZone zone))
        {
            if (zone == currentZone)
            {
                currentZone = null;

                distanceTraveled = 0f;

                Debug.Log(
                    "Saiu da zona de encontro."
                );
            }
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        input = context.ReadValue<Vector2>();
    }

    public void Sprint(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isRunning = true;
        }
        else if (context.canceled)
        {
            isRunning = false;
        }
    }
}