using UnityEditor;
using UnityEngine;
using System.IO;

public class BulletAssetCreatorWindow : EditorWindow
{
    string baseName = "NewBullet";
    bool createStats = true;
    bool createMove = true;
    bool createPattern = true;
    bool createWave = false;

    Object targetFolder;   // SO를 만들 폴더

    [MenuItem("Tools/Bullet/Asset Creator")]
    public static void Open()
    {
        var window = GetWindow<BulletAssetCreatorWindow>("Bullet Asset Creator");
        window.minSize = new Vector2(350, 200);
    }

    void OnEnable()
    {
        // 기본 폴더는 현재 선택된 폴더/에셋 기준
        if (targetFolder == null)
            targetFolder = Selection.activeObject;
    }

    void OnGUI()
    {
        EditorGUILayout.LabelField("Bullet 관련 ScriptableObject 묶음 생성", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        baseName = EditorGUILayout.TextField("Base Name", baseName);

        EditorGUILayout.Space(5);

        EditorGUILayout.LabelField("생성할 에셋 타입", EditorStyles.boldLabel);
        createStats = EditorGUILayout.ToggleLeft("BulletStatsAsset", createStats);
        createMove = EditorGUILayout.ToggleLeft("BulletMoveProfile", createMove);
        createPattern = EditorGUILayout.ToggleLeft("BulletPatternAsset", createPattern);
        createWave = EditorGUILayout.ToggleLeft("WaveAsset", createWave);

        EditorGUILayout.Space(5);

        EditorGUILayout.LabelField("생성 위치", EditorStyles.boldLabel);
        targetFolder = EditorGUILayout.ObjectField("Folder", targetFolder, typeof(Object), false);

        string folderPath = GetFolderPath(targetFolder);
        using (new EditorGUI.DisabledScope(true))
        {
            EditorGUILayout.TextField("Path", string.IsNullOrEmpty(folderPath) ? "Assets/" : folderPath);
        }

        EditorGUILayout.Space(10);

        using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(baseName)))
        {
            if (GUILayout.Button("Create Selected Assets"))
            {
                CreateAssets(folderPath);
            }
        }

        EditorGUILayout.Space();
        EditorGUILayout.HelpBox(
            "1) Base Name 입력\n" +
            "2) 생성할 타입 체크\n" +
            "3) Folder 지정 후 버튼을 누르면\n" +
            "   BaseName_Stats / BaseName_Move / BaseName_Pattern / BaseName_Wave 식으로 에셋 생성됨.",
            MessageType.Info);
    }

    string GetFolderPath(Object obj)
    {
        if (obj == null)
            return "Assets";

        string path = AssetDatabase.GetAssetPath(obj);

        if (string.IsNullOrEmpty(path))
            return "Assets";

        if (File.Exists(path))
            return Path.GetDirectoryName(path).Replace("\\", "/");

        // 폴더면 그대로
        return path;
    }

    void CreateAssets(string folderPath)
    {
        if (string.IsNullOrEmpty(folderPath))
            folderPath = "Assets";

        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            Debug.LogError($"유효하지 않은 폴더 경로: {folderPath}");
            return;
        }

        AssetDatabase.StartAssetEditing();
        try
        {
            if (createStats)
            {
                CreateAssetInstance<BulletStatsAsset>(folderPath, baseName + "_Stats");
            }

            if (createMove)
            {
                CreateAssetInstance<BulletMoveProfile>(folderPath, baseName + "_Move");
            }

            if (createPattern)
            {
                CreateAssetInstance<BulletPatternAsset>(folderPath, baseName + "_Pattern");
            }

            if (createWave)
            {
                var wave = CreateAssetInstance<WaveAsset>(folderPath, baseName + "_Wave");
                // Wave 기본값 세팅 (패턴/스탯/무브는 나중에 인스펙터에서 연결)
                if (wave != null)
                {
                    wave.duration = 5f;
                    wave.fireInterval = 0.2f;
                    wave.maxFireCount = -1;
                }
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }

    T CreateAssetInstance<T>(string folderPath, string assetName)
        where T : ScriptableObject
    {
        string path = AssetDatabase.GenerateUniqueAssetPath(
            Path.Combine(folderPath, assetName + ".asset"));

        var asset = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }
}
