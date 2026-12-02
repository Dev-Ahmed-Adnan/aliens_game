using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadLevelButton : MonoBehaviour
{
    [SerializeField] string _levelName;

    public void LoadLevel()
    {
        GameData.Reset(); // new game from the menu starts with fresh player data
        SceneManager.LoadScene(_levelName);
    }
}