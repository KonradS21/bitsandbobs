using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    [Tooltip("Name of the scene to load. It must be listed in Build Settings.")]
    [SerializeField] string nextSceneName = "scene2";

    public void LoadNextLevel()
    {
        // ScoreManager pauses the game when the level is complete, 
        Debug.Log("Loading next level: " + nextSceneName);
        // so unpause before loading 
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }
}