
//  GameManager.cs  — Final Version
//  Fixes: Player teleport, Zombie clone handling, Save/Load


using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[System.Serializable]
public class HBG_GameSave
{
    public float playerX, playerY, playerZ, playerRotY;
    public float npcX, npcY, npcZ, npcRotY;
    public bool  npcAlive;
    public List<bool>  zombieAlive = new List<bool>();
    public List<float> zombieX     = new List<float>();
    public List<float> zombieY     = new List<float>();
    public List<float> zombieZ     = new List<float>();
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("── UI Panels ─────────────────────────────────────")]
    public GameObject panelMainMenu;
    public GameObject panelSettings;

    [Header("── Player ────────────────────────────────────────")]
    public GameObject playerObject;
    public Transform  playerSpawn;

    [Header("── NPC ───────────────────────────────────────────")]
    public GameObject npcObject;
    public Transform  npcSpawn;

    [Header("── Pre-Placed Zombies ────────────────────────────")]
    public List<GameObject> placedZombies  = new List<GameObject>();
    public List<Transform>  zombieSpawns   = new List<Transform>();

    [Header("── Zombie Spawners ───────────────────────────────")]
    public List<GameObject> zombieSpawners = new List<GameObject>();

    [Header("── Settings UI (optional) ────────────────────────")]
    public UnityEngine.UI.Slider   volumeSlider;
    public UnityEngine.UI.Dropdown resolutionDropdown;

    const string KEY_SAVE   = "HBG_Save";
    const string KEY_EXISTS = "HBG_SaveExists";

    private Resolution[] resolutions;

    // ── Awake / Start ──────────────────────────────────────────
    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        ShowMainMenu();
        Time.timeScale = 0f;

        if (volumeSlider != null)
        {
            volumeSlider.value   = PlayerPrefs.GetFloat("Volume", 1f);
            AudioListener.volume = volumeSlider.value;
        }

        SetupResolutionDropdown();
        RefreshContinueButton();
    }

    
    //  1. NEW GAME
    
    public void OnNewGame()
    {
        PlayerPrefs.DeleteKey(KEY_SAVE);
        PlayerPrefs.DeleteKey(KEY_EXISTS);
        PlayerPrefs.Save();

        // Reset Player
        TeleportCharacter(playerObject, playerSpawn);

        
       // ── Reset NPC — properly revive even if she died ──
            if (npcObject != null)
        {
           npcObject.SetActive(true);

           FemaleFollower follower = npcObject.GetComponent<FemaleFollower>();
           if (follower != null)
          follower.ResetNPC();

          TeleportCharacter(npcObject, npcSpawn);
        }
        
        //  Destroy all zombie clones spawned at runtime
        // (Zombie_Cap(Clone) objects created by spawners)
        GameObject[] allZombieClones = GameObject.FindGameObjectsWithTag("SpawnedZombie");
        foreach (GameObject clone in allZombieClones)
            Destroy(clone);

        //  Reset pre-placed zombies 
        for (int i = 0; i < placedZombies.Count; i++)
        {
            if (placedZombies[i] == null) continue;
            placedZombies[i].SetActive(true);
            if (i < zombieSpawns.Count && zombieSpawns[i] != null)
                TeleportCharacter(placedZombies[i], zombieSpawns[i]);
        }

        //  Restart all spawners
        foreach (GameObject s in zombieSpawners)
        {
            if (s == null) continue;
            s.SetActive(false);
            s.SetActive(true);
        }

        RefreshContinueButton();
        ResumeGame();

        Debug.Log("[HBG] NEW GAME — all characters reset.");
    }

    
    //  2. CONTINUE
    
    public void OnContinue()
    {
        if (PlayerPrefs.HasKey(KEY_EXISTS))
        {
            LoadGame();
            Debug.Log("[HBG] CONTINUE — save loaded.");
        }
        else
        {
            Debug.Log("[HBG] CONTINUE — no save, resuming.");
        }

        ResumeGame();
    }

   
    //  3. SETTINGS

    public void OnSettings()
    {
        if (panelMainMenu != null) panelMainMenu.SetActive(false);
        if (panelSettings != null) panelSettings.SetActive(true);
    }

    public void OnSettingsBack()
    {
        if (panelSettings != null) panelSettings.SetActive(false);
        if (panelMainMenu != null) panelMainMenu.SetActive(true);
    }

    public void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("Volume", value);
        PlayerPrefs.Save();
    }

    public void OnResolutionChanged(int index)
    {
        if (resolutions == null || index >= resolutions.Length) return;
        Resolution r = resolutions[index];
        Screen.SetResolution(r.width, r.height, Screen.fullScreen);
        PlayerPrefs.SetInt("ResolutionIndex", index);
        PlayerPrefs.Save();
    }

    public void OnFullscreenToggle(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    
    //  4. SAVE
    
    public void OnSave()
    {
        HBG_GameSave data = new HBG_GameSave();

        if (playerObject != null)
        {
            data.playerX    = playerObject.transform.position.x;
            data.playerY    = playerObject.transform.position.y;
            data.playerZ    = playerObject.transform.position.z;
            data.playerRotY = playerObject.transform.eulerAngles.y;
        }

        if (npcObject != null)
        {
            data.npcX     = npcObject.transform.position.x;
            data.npcY     = npcObject.transform.position.y;
            data.npcZ     = npcObject.transform.position.z;
            data.npcRotY  = npcObject.transform.eulerAngles.y;
            data.npcAlive = npcObject.activeSelf;
        }

        foreach (GameObject z in placedZombies)
        {
            if (z == null) continue;
            data.zombieAlive.Add(z.activeSelf);
            data.zombieX.Add(z.transform.position.x);
            data.zombieY.Add(z.transform.position.y);
            data.zombieZ.Add(z.transform.position.z);
        }

        PlayerPrefs.SetString(KEY_SAVE,   JsonUtility.ToJson(data));
        PlayerPrefs.SetInt   (KEY_EXISTS, 1);
        PlayerPrefs.Save();

        RefreshContinueButton();
        Debug.Log("[HBG] GAME SAVED!");
    }

   
    //  5. QUIT
    
    public void OnQuit()
    {
        Debug.Log("[HBG] QUIT.");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

   
    //  PAUSE
    
    public void OpenPauseMenu()
    {
        ShowMainMenu();
        Time.timeScale = 0f;
    }

    
    //  LOAD GAME
    
    void LoadGame()
    {
        if (!PlayerPrefs.HasKey(KEY_SAVE)) return;

        HBG_GameSave data = JsonUtility.FromJson<HBG_GameSave>(
            PlayerPrefs.GetString(KEY_SAVE));

        if (playerObject != null)
            TeleportToPosition(playerObject,
                new Vector3(data.playerX, data.playerY, data.playerZ),
                data.playerRotY);

        if (npcObject != null)
        {
            npcObject.SetActive(data.npcAlive);
            if (data.npcAlive)
                TeleportToPosition(npcObject,
                    new Vector3(data.npcX, data.npcY, data.npcZ),
                    data.npcRotY);
        }

        for (int i = 0; i < placedZombies.Count; i++)
        {
            if (placedZombies[i] == null) continue;
            if (i >= data.zombieAlive.Count) continue;
            placedZombies[i].SetActive(data.zombieAlive[i]);
            if (data.zombieAlive[i])
                TeleportToPosition(placedZombies[i],
                    new Vector3(data.zombieX[i], data.zombieY[i], data.zombieZ[i]),
                    0f);
        }
    }

    
    //  HELPERS
        void ShowMainMenu()
    {
        if (panelMainMenu != null) panelMainMenu.SetActive(true);
        if (panelSettings != null) panelSettings.SetActive(false);
    }

    void ResumeGame()
    {
        if (panelMainMenu != null) panelMainMenu.SetActive(false);
        if (panelSettings != null) panelSettings.SetActive(false);
        Time.timeScale = 1f;
    }

    void TeleportCharacter(GameObject character, Transform spawnPoint)
    {
        if (character == null || spawnPoint == null) return;
        TeleportToPosition(character, spawnPoint.position, spawnPoint.eulerAngles.y);
    }

    void TeleportToPosition(GameObject character, Vector3 position, float rotY)
    {
        if (character == null) return;

        // ── Disable CharacterController (blocks teleport if enabled) ──
        CharacterController cc = character.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        // ── Disable NavMeshAgent (prevents fighting against position change) ──
        NavMeshAgent agent = character.GetComponent<NavMeshAgent>();
        if (agent != null) agent.enabled = false;

        // ── Teleport ──
        character.transform.position = position;
        character.transform.rotation = Quaternion.Euler(0f, rotY, 0f);

        // ── Re-enable components ──
        if (cc    != null) cc.enabled    = true;
        if (agent != null) agent.enabled = true;
    }

    void RefreshContinueButton()
    {
        GameObject obj = GameObject.Find("Btn_Continue");
        if (obj == null) return;
        var btn = obj.GetComponent<UnityEngine.UI.Button>();
        if (btn != null)
            btn.interactable = PlayerPrefs.HasKey(KEY_EXISTS);
    }

    void SetupResolutionDropdown()
    {
        if (resolutionDropdown == null) return;
        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();
        List<string> options = new List<string>();
        int currentIndex = 0;
        for (int i = 0; i < resolutions.Length; i++)
        {
            options.Add(resolutions[i].width + " x " + resolutions[i].height);
            if (resolutions[i].width  == Screen.currentResolution.width &&
                resolutions[i].height == Screen.currentResolution.height)
                currentIndex = i;
        }
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = PlayerPrefs.GetInt("ResolutionIndex", currentIndex);
        resolutionDropdown.RefreshShownValue();
    }
}
