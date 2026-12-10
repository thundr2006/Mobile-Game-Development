using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using TMPro;

public enum GameState {
    TitleScreen,
    Paused,
    Running,
    Loading,
    Saving
}

public class GameManager : MonoBehaviour
{
    public static GameManager Singleton;
    public GameState gameState;
    public GameObject playerPrefab;
    
    public SaveData currentSave;
    private SaveData defaultSave;

    public GameObject settingsMenu;
    public Image tiltControlsImage;
    public TMP_InputField fovInput;

    void Awake() {
        if (Singleton) {Destroy(gameObject); return;}
        Singleton = this;
        DontDestroyOnLoad(gameObject); //persist
    }

    void Start() {
        defaultSave = currentSave; // set default to the one in inspector
        //SaveGame(); // debug only

        LoadGame();
        defaultSave.highScore = currentSave.highScore; // load highscore
    }

    public void SaveGame() {
        GameState previousState = gameState;
        gameState = GameState.Saving;

        string jsonData = JsonUtility.ToJson(currentSave);
        string filePath = Application.persistentDataPath + "/saveData.json";
        System.IO.File.WriteAllText(filePath, jsonData);

        gameState = previousState;
    }

    public void NewGame() {
        if (currentSave.highScore < currentSave.score) {
            defaultSave.highScore = currentSave.score;
        }

        //save settings on default before overwriting save
        defaultSave.fov = currentSave.fov;
        defaultSave.tiltControls = currentSave.tiltControls;
        
        currentSave = defaultSave;
        SaveGame();
    }

    public void ToggleTiltControls() {
        if (GravitySensor.current == null) return;
        currentSave.tiltControls = !currentSave.tiltControls;
        tiltControlsImage.color = currentSave.tiltControls ? new Color(0.3f,0.82f,0.3f,1f) : new Color(0.82f,0.3f,0.3f,1f);
        if (currentSave.tiltControls && !GravitySensor.current.enabled) {
            InputSystem.EnableDevice(GravitySensor.current);
        } else if (GravitySensor.current.enabled) {
            InputSystem.DisableDevice(GravitySensor.current);
        }
    }

    public void UpdateFOV() {
        currentSave.fov = int.Parse(fovInput.text);
    }

    public void CloseSettings() {
        settingsMenu.SetActive(false);
        SaveGame();
    }

    public void CreatePlayer() {
        Instantiate(playerPrefab, new Vector3(0,0,0), Quaternion.identity);
    }

    public SaveData LoadGame() {
        GameState previousState = gameState;
        gameState = GameState.Loading;

        string filePath = Application.persistentDataPath + "/saveData.json";

        if (System.IO.File.Exists(filePath)) {
            string jsonData = System.IO.File.ReadAllText(filePath);
            if (jsonData!="") {
                currentSave = JsonUtility.FromJson<SaveData>(jsonData);
            }
        }

        fovInput.text = currentSave.fov.ToString();
        tiltControlsImage.color = currentSave.tiltControls ? new Color(0.3f,0.82f,0.3f,1f) : new Color(0.82f,0.3f,0.3f,1f);

        gameState = previousState;
        return currentSave;
    }
}

[System.Serializable]
public struct SaveData {
    public string version;
    public bool tiltControls; // is tilt controls enabled
    public int fov;
    public int highScore;
    public int score;
    public string level;

    public SaveData(string Version, bool TiltControls, int FOV, int HighScore, int Score, string Level) {
        version = Version;
        tiltControls = TiltControls;
        fov = FOV;
        highScore = HighScore;
        score = Score;
        level = Level;
    } 
}