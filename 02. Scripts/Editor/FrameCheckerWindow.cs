#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 에디터 전용 Frame Checker 윈도우.
/// 플레이 모드에서 EditorApplication.update를 이용해 FPS를 샘플링.
/// </summary>
public class FrameCheckerWindow : EditorWindow
{
    const int MaxSamples = 300;   // 최근 300프레임(대략 5초 정도) 기록

    static List<float> fpsSamples = new List<float>(MaxSamples);
    static float lastTime = 0f;

    static bool collecting = true;

    [MenuItem("Tools/Frame Checker")]
    public static void Open()
    {
        GetWindow<FrameCheckerWindow>("Frame Checker");
    }

    void OnEnable()
    {
        EditorApplication.update -= OnEditorUpdate;
        EditorApplication.update += OnEditorUpdate;
    }

    void OnDisable()
    {
        EditorApplication.update -= OnEditorUpdate;
    }

    static void OnEditorUpdate()
    {
        if (!Application.isPlaying)
        {
            lastTime = 0f;
            return;
        }

        if (!collecting)
            return;

        float now = Time.realtimeSinceStartup;

        if (lastTime > 0f)
        {
            float dt = now - lastTime;
            if (dt > 0f)
            {
                float fps = 1f / dt;
                AddSample(fps);
            }
        }

        lastTime = now;
    }

    static void AddSample(float fps)
    {
        if (fpsSamples.Count >= MaxSamples)
            fpsSamples.RemoveAt(0);

        fpsSamples.Add(fps);
    }

    void OnGUI()
    {
        EditorGUILayout.LabelField("Frame Checker", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox("플레이 모드에서만 측정됩니다.", MessageType.Info);
            return;
        }

        if (fpsSamples.Count == 0)
        {
            EditorGUILayout.LabelField("샘플 수집 중... (조금만 움직여봐)");
        }
        else
        {
            GetStats(out float current, out float avg, out float min, out float max);

            EditorGUILayout.LabelField($"현재 FPS   : {current:0.0}");
            EditorGUILayout.LabelField($"평균 FPS   : {avg:0.0}");
            EditorGUILayout.LabelField($"최저 FPS   : {min:0.0}");
            EditorGUILayout.LabelField($"최고 FPS   : {max:0.0}");
            EditorGUILayout.LabelField($"샘플 수    : {fpsSamples.Count}");
        }

        EditorGUILayout.Space();

        EditorGUILayout.BeginHorizontal();
        bool newCollecting = GUILayout.Toggle(collecting, "수집 활성화");
        if (newCollecting != collecting)
        {
            collecting = newCollecting;
            lastTime = 0f;
        }

        if (GUILayout.Button("샘플 리셋", GUILayout.Width(100)))
        {
            fpsSamples.Clear();
            lastTime = 0f;
        }
        EditorGUILayout.EndHorizontal();

        // 간단 그래프 (옵션 느낌)
        if (fpsSamples.Count > 0)
        {
            EditorGUILayout.Space();
            DrawGraph();
        }
    }

    void GetStats(out float current, out float avg, out float min, out float max)
    {
        int count = fpsSamples.Count;
        current = fpsSamples[count - 1];

        float sum = 0f;
        min = float.MaxValue;
        max = float.MinValue;

        for (int i = 0; i < count; i++)
        {
            float v = fpsSamples[i];
            sum += v;
            if (v < min) min = v;
            if (v > max) max = v;
        }

        avg = sum / count;
    }

    void DrawGraph()
    {
        const float graphHeight = 80f;

        Rect rect = GUILayoutUtility.GetRect(10, 1000, graphHeight, graphHeight);
        if (Event.current.type != EventType.Repaint)
            return;

        // 배경
        EditorGUI.DrawRect(rect, new Color(0.15f, 0.15f, 0.15f));

        if (fpsSamples.Count < 2)
            return;

        GetStats(out _, out _, out float minFps, out float maxFps);

        float min = Mathf.Max(1f, minFps);    // 0 FPS 방지
        float max = Mathf.Max(min + 1f, maxFps);

        int count = fpsSamples.Count;
        float stepX = rect.width / (float)(count - 1);

        Vector3 prev = Vector3.zero;
        Handles.BeginGUI();
        for (int i = 0; i < count; i++)
        {
            float fps = fpsSamples[i];
            float t = Mathf.InverseLerp(min, max, fps);
            float x = rect.x + i * stepX;
            float y = rect.yMax - t * rect.height;
            Vector3 p = new Vector3(x, y, 0);

            if (i > 0)
                Handles.DrawLine(prev, p);

            prev = p;
        }
        Handles.EndGUI();

        // 기준선(60 FPS)
        float targetFps = 60f;
        if (targetFps >= min && targetFps <= max)
        {
            float t = Mathf.InverseLerp(min, max, targetFps);
            float y = rect.yMax - t * rect.height;
            Handles.BeginGUI();
            Handles.color = new Color(0f, 1f, 0f, 0.3f);
            Handles.DrawLine(new Vector3(rect.x, y), new Vector3(rect.xMax, y));
            Handles.EndGUI();
        }
    }
}
#endif
