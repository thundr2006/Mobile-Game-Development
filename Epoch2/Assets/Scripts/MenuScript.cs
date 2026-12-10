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
        SceneManager.LoadScene("stage1-1", LoadSceneMode.Single);
        GameManager.Singleton.gameState = GameState.Running; 
    }
    public void Settings() {
        GameManager.Singleton.settingsMenu.SetActive(true);
    }
}
