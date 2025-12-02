using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialExit : MonoBehaviour
{

private void OnTriggerEnter(Collider other)
    {
        //Load scene depending on what level of the tutorial we are on
        if(SceneManager.GetActiveScene() == SceneManager.GetSceneByName("Tutorial 1"))
        {
            SceneManager.LoadScene("Tutorial 2");
        }
        if(SceneManager.GetActiveScene() == SceneManager.GetSceneByName("Tutorial 2"))
        {
            SceneManager.LoadScene("Tutorial 3");
        }
        if(SceneManager.GetActiveScene() == SceneManager.GetSceneByName("Tutorial 3"))
        {
            SceneManager.LoadScene(0);
        }

        
    }
    
}
