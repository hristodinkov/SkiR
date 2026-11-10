using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{   

    public void LoadLevel(int sceneNumber) 
    {
        SceneManager.LoadSceneAsync(sceneNumber);
    }

    public void QuitGame() 
    {
        Application.Quit();
    }
    
}
