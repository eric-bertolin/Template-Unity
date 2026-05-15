using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneController : MonoBehaviour
{   public static void ChangeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
        PauseController.SetPause(false);
    }

}
