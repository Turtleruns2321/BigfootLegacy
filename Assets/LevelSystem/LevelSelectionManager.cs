
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectionManager : MonoBehaviour
{
    public void SelectLevel(string levelName)
    {
        LevelSession.SelectedLevelName = levelName;

        SceneManager.LoadScene("Level");
    }
}

public static class LevelSession
{
    public static string SelectedLevelName = "Level_1";
}
