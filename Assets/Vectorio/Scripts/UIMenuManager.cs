using UnityEngine;
using UnityEngine.SceneManagement;

public class UIMenuManager : MonoBehaviour
{
    void Start()
    {
        
    }
    public void LoadScenebyIndex(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);

    }
}
