using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
       public void StartGame()
    {
        SceneManager.LoadScene("Test_Map");
    }
}
