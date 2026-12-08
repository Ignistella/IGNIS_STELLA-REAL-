using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu_Button : MonoBehaviour
{
    public void OnPlayButton()
    {
        SceneManager.LoadScene("WorldScene");
    }
}
