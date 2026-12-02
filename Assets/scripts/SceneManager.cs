using UnityEngine;
using UnityEngine.SceneManagement;
public class Scenemanager : MonoBehaviour
{
   public void Startcene()
    {
        SceneManager.LoadScene("startscene");
    }
   public void mainScene()
    {
        SceneManager.LoadScene("main");
    }
   public void Quit()
    {
        Application.Quit();
    }
}

