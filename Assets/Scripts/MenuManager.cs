using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class MenuManager : MonoBehaviour
{
    // Singleton instance
    public static MenuManager Instance;

    // Variables
    public TMP_InputField playerName;

    public string savedPlayerName;

    void Start()
    {
        if(MenuManager.Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        // Save the player name
        PlayerPrefs.SetString("PlayerName", playerName.text);
        savedPlayerName = playerName.text;
    }
    public void Play()
    {
        // Load the game scene
        SceneManager.LoadScene(1);        
    }

    public void Quit()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    // Delete all data
    public void ClearData()
    {
        PlayerPrefs.DeleteAll();
    }
}
