using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;

public class PlaySceneUI : MonoBehaviour
{
    #region SerializeField Variables
    [SerializeField] private Dropdown choiceScene = null;
    #endregion

    #region Variables
    #endregion

    #region UnityFunctions
    void Awake()
    {
        // Set DropDown options with all scenes names in build and get the current scene index
        int sceneCount = SceneManager.sceneCountInBuildSettings;
        string crtSceneName = SceneManager.GetActiveScene().name;
        for (int i = 0; i < sceneCount; i++)
        {
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));
            choiceScene.options.Add(new Dropdown.OptionData(sceneName));
            if (crtSceneName == sceneName)
                choiceScene.SetValueWithoutNotify(i);
        }
    }
    #endregion

    #region Functions
    public void ChangeSceneSimulation(int _index)
    {
        EditorSceneManager.LoadScene(_index, LoadSceneMode.Single);
    }
    #endregion
}