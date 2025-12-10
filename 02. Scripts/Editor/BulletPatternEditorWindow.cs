using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class BulletPatternEditorWindow : EditorWindow
{
    // ========= 공통 =========
    [SerializeField] private bool drawInScene = true;

    // 여러 Emitter 한 번에 보기용
    [SerializeField] private List<BulletEmitter> previewEmitters = new List<BulletEmitter>();

    [SerializeField] private float previewDuration = 2f;
    [SerializeField] private float previewStep = 0.02f;

    [SerializeField] private bool previewWave = true;

    // ========= Wave 프리뷰용 =========
    [SerializeField] private WaveAsset waveAsset;

    // ========= 미리보기용 Target =========
    [SerializeField] private Transform previewPlayer;
    [SerializeField] private Transform previewAuxTarget;

    // ========= 단일 패턴 프리뷰용(옵션) =========
    [SerializeField] private ShotPatternAsset pattern;
    [SerializeField] private BulletStatsAsset patternStats;
    [SerializeField] private BulletMoveAsset patternMove;

    SerializedObject windowSO;
    SerializedProperty emittersProp;

    [MenuItem("Tools/Bullet Pattern Editor")]
    public static void Open()
    {
        GetWindow<BulletPatternEditorWindow>("Bullet Pattern");
    }

    void OnEnable()
    {
        windowSO = new SerializedObject(this);
        emittersProp = windowSO.FindProperty("previewEmitters");

        SceneView.duringSceneGui += OnSceneGUI;
    }

    void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
    }

    void OnGUI()
    {
        windowSO.Update();

        // --- 공통 ---
        EditorGUILayout.LabelField("공통 설정", EditorStyles.boldLabel);
        drawInScene = EditorGUILayout.Toggle("Draw In Scene", drawInScene);

        // 여러 Emitter 리스트
        EditorGUILayout.PropertyField(emittersProp, new GUIContent("Preview Emitters"), true);

        previewDuration = EditorGUILayout.FloatField("Preview Duration (sec)", previewDuration);
        previewStep = EditorGUILayout.FloatField("Preview Step (sec)", previewStep);
        if (previewStep < 0.001f) previewStep = 0.001f;

        EditorGUILayout.Space();

        previewWave = EditorGUILayout.ToggleLeft("Preview Wave (bulletSets 사용)", previewWave);
        EditorGUILayout.Space();

        if (previewWave)
        {
            // --- Wave 모드 ---
            EditorGUILayout.LabelField("Wave Preview", EditorStyles.boldLabel);
            waveAsset = (WaveAsset)EditorGUILayout.ObjectField(
                "Wave Asset", waveAsset, typeof(WaveAsset), false);

            previewPlayer = (Transform)EditorGUILayout.ObjectField(
                "Preview Player", previewPlayer, typeof(Transform), true);
            previewAuxTarget = (Transform)EditorGUILayout.ObjectField(
                "Preview AuxTarget", previewAuxTarget, typeof(Transform), true);

            if (waveAsset != null)
            {
                using (var so = new SerializedObject(waveAsset))
                {
                    so.Update();
                    EditorGUILayout.PropertyField(so.FindProperty("duration"));
                    EditorGUILayout.PropertyField(so.FindProperty("fireInterval"));
                    EditorGUILayout.PropertyField(so.FindProperty("loop"));
                    EditorGUILayout.PropertyField(so.FindProperty("bulletSets"), true);
                    so.ApplyModifiedProperties();
                }
            }
        }
        else
        {
            // --- 패턴 단독 모드 ---
            EditorGUILayout.LabelField("Pattern Preview", EditorStyles.boldLabel);
            pattern = (ShotPatternAsset)EditorGUILayout.ObjectField(
                "Pattern", pattern, typeof(ShotPatternAsset), false);
            patternStats = (BulletStatsAsset)EditorGUILayout.ObjectField(
                "Stats", patternStats, typeof(BulletStatsAsset), false);
            patternMove = (BulletMoveAsset)EditorGUILayout.ObjectField(
                "Move", patternMove, typeof(BulletMoveAsset), false);

            previewPlayer = (Transform)EditorGUILayout.ObjectField(
                "Preview Player", previewPlayer, typeof(Transform), true);
            previewAuxTarget = (Transform)EditorGUILayout.ObjectField(
                "Preview AuxTarget", previewAuxTarget, typeof(Transform), true);
        }

        EditorGUILayout.Space();

        if (GUILayout.Button("Repaint Scene"))
        {
            SceneView.RepaintAll();
        }

        windowSO.ApplyModifiedProperties();
    }

    void OnSceneGUI(SceneView sceneView)
    {
        if (!drawInScene) return;

        if (previewEmitters == null || previewEmitters.Count == 0)
            return;

        Handles.zTest = UnityEngine.Rendering.CompareFunction.Always;

        try
        {
            foreach (var emitter in previewEmitters)
            {
                if (!emitter) continue;

                Vector2 origin = emitter.firePoint
                    ? (Vector2)emitter.firePoint.position
                    : (Vector2)emitter.transform.position;

                // 기준점
                Handles.color = Color.green;
                Handles.DrawSolidDisc(origin, Vector3.forward, 0.06f);

                var ctx = new BulletSpawnContext
                {
                    origin = origin,
                    player = previewPlayer,
                    auxTarget = previewAuxTarget,
                    moveTarget = null
                };

                if (previewWave)
                    DrawWavePreview(ctx);
                else
                    DrawPatternPreview(ctx);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[BulletPatternEditor] Preview Error: {e}");
        }
    }

    // ===== Wave / Pattern 프리뷰 =====

    void DrawWavePreview(BulletSpawnContext ctx)
    {
        if (!waveAsset || waveAsset.bulletSets == null) return;

        Vector2 origin = ctx.origin;

        foreach (var set in waveAsset.bulletSets)
        {
            if (!set.pattern) continue;

            var dirs = set.pattern.GetDirections(ctx);
            if (dirs == null) continue;

            // 방향선
            Handles.color = new Color(0f, 1f, 1f, 0.5f);
            foreach (var dir in dirs)
            {
                var end = origin + dir.normalized * 1.5f;
                Handles.DrawLine(origin, end);
            }

            // 이동 궤적
            if (set.stats && set.move)
            {
                foreach (var dir in dirs)
                {
                    DrawBulletPathPreview(origin, set.stats, set.move, dir.normalized,
                        previewDuration, previewStep);
                }
            }
        }
    }

    void DrawPatternPreview(BulletSpawnContext ctx)
    {
        if (!pattern) return;

        Vector2 origin = ctx.origin;

        var dirs = pattern.GetDirections(ctx);
        if (dirs == null) return;

        Handles.color = new Color(0f, 1f, 1f, 0.5f);
        foreach (var dir in dirs)
        {
            var end = origin + dir.normalized * 1.5f;
            Handles.DrawLine(origin, end);
        }

        if (patternStats && patternMove)
        {
            foreach (var dir in dirs)
            {
                DrawBulletPathPreview(origin, patternStats, patternMove, dir.normalized,
                    previewDuration, previewStep);
            }
        }
    }

    // ===== 궤적 샘플링 =====

    void DrawBulletPathPreview(
        Vector2 origin,
        BulletStatsAsset stats,
        BulletMoveAsset moveAsset,
        Vector2 dir,
        float duration,
        float dt)
    {
        if (!moveAsset || !stats) return;

        var go = new GameObject("BulletPreviewTemp");
        go.hideFlags = HideFlags.HideAndDontSave;
        var bullet = go.AddComponent<Bullet>();

        bullet.transform.position = origin;
        bullet.Init(stats, moveAsset, dir, null);

        bullet.lifeTimer = 0f;

        var points = new List<Vector3> { origin };

        float age = 0f;
        while (age < duration)
        {
            age += dt;
            moveAsset.Tick(bullet, dt);
            points.Add(bullet.Position);
        }

        if (points.Count >= 2)
        {
            Handles.color = Color.cyan;
            Handles.DrawAAPolyLine(points.ToArray());
        }

        GameObject.DestroyImmediate(go);
    }
}
