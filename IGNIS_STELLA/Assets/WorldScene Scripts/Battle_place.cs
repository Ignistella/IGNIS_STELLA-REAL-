using UnityEngine;
using UnityEngine.SceneManagement;

public class Battle_place : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        SceneManager.LoadScene("BattleScene");
    }
}
