using UnityEngine; using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{   
    public static MenuScript Singleton;

    void Awake() {
        if (Singleton) {Destroy(Singleton); return;}
        Singleton = this;
    }
    
    //Scene settingsScene;
    Scene currentScene;

    void Start() {
        currentScene = SceneManager.GetActiveScene();
        GameManager.Singleton.gameState = GameState.TitleScreen; 
    }

    public void Play() {
        string nextLevel = GameManager.Singleton.currentSave.level;
        if (SceneUtility.GetBuildIndexByScenePath(nextLevel)==-1) {
            // only load valid scenes!
            GameManager.Singleton.NewGame();
            nextLevel = GameManager.Singleton.currentSave.level;
        }
        SceneManager.LoadScene(nextLevel, LoadSceneMode.Single);
        GameManager.Singleton.gameState = GameState.Running; 
    }
    public void Settings() {
        GameManager.Singleton.settingsMenu.SetActive(true);
    }
}
