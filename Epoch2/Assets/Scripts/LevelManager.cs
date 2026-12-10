using UnityEngine; using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager current;
    public EnemySpawner enemySpawner;
    public string nextLevel; 

    public int currentStageScore = 0;
    void Awake() {
        if (current) { Destroy(current.gameObject); }
        current = this;
    }

    void Start() {
        if (!Player.Singleton) {
            GameManager.Singleton.CreatePlayer(); // create a new player
        }
        GameManager.Singleton.gameState = GameState.Running;
    }

    public void NextLevel() {
        if (nextLevel=="") {
            GameManager.Singleton.NewGame();
            MainMenu(); // go to titlescreen
            return;
        };
        SceneManager.LoadScene(nextLevel, LoadSceneMode.Single);
        
        GameManager.Singleton.currentSave.level = nextLevel;
        GameManager.Singleton.currentSave.score+=currentStageScore;
        GameManager.Singleton.SaveGame();
    }

    public void MainMenu() {
        Destroy(Player.Singleton.gameObject);
        SceneManager.LoadScene("sceneMenu", LoadSceneMode.Single);
    }
}
