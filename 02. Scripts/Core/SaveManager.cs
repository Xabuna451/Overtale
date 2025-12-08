using System.ComponentModel;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    public GameSaveData Data { get; private set; }
    [TextArea(1, 10)]
    [SerializeField] private string projectName;   // 인스펙터에 표시용

    [TextArea(1, 10)]
    [SerializeField] private string fileData;      // 인스펙터에 표시용

    string SavePath => Path.Combine(Application.persistentDataPath, "save.json");

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        Load();
    }

    // 자동 갱신
    void OnValidate()
    {
        projectName = Application.productName;
        fileData = SavePath;
    }

    public void Load()
    {
        if (File.Exists(SavePath))
        {
            string json = File.ReadAllText(SavePath);
            try
            {
                Data = JsonUtility.FromJson<GameSaveData>(json);
                if (Data == null) Data = new GameSaveData();
            }
            catch
            {
                Debug.LogWarning("[SaveManager] 세이브 파일 파싱 실패. 새로 생성.");
                Data = new GameSaveData();
            }
        }
        else
        {
            Data = new GameSaveData();
        }

        Debug.Log($"[SaveManager] 로드 완료. deathCount = {Data.deathCount}");
    }

    public void Save()
    {
        if (Data == null) Data = new GameSaveData();

        string json = JsonUtility.ToJson(Data, true);
        File.WriteAllText(SavePath, json);
        Debug.Log($"[SaveManager] 저장 완료. path = {SavePath}");
    }

    // ==== 여기부터 death 관련 편의 함수 ====

    public void AddDeath()
    {
        if (Data == null) Data = new GameSaveData();

        Data.deathCount++;
        Debug.Log($"[SaveManager] Death {Data.deathCount - 1} → {Data.deathCount}");

        Save();
    }

    public int GetDeathCount()
    {
        return Data != null ? Data.deathCount : 0;
    }
}
