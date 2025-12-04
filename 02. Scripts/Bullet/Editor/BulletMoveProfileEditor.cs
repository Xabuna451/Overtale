// Assets/Editor/BulletMoveProfileEditor.cs

using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(BulletMoveProfile))]
public class BulletMoveProfileEditor : Editor
{
    SerializedProperty moveTypeProp;
    SerializedProperty baseSpeedProp;
    SerializedProperty RotateProp;
    SerializedProperty RotateSpeedProp;
    SerializedProperty sineAmplitudeProp;
    SerializedProperty sineFrequencyProp;
    SerializedProperty accelProp;
    SerializedProperty homingTurnSpeedProp;

    void OnEnable()
    {
        moveTypeProp        = serializedObject.FindProperty("moveType");
        baseSpeedProp       = serializedObject.FindProperty("baseSpeed");
        RotateProp          = serializedObject.FindProperty("rotateBullet");
        RotateSpeedProp     = serializedObject.FindProperty("rotateSpeed");
        sineAmplitudeProp   = serializedObject.FindProperty("sineAmplitude");
        sineFrequencyProp   = serializedObject.FindProperty("sineFrequency");
        accelProp           = serializedObject.FindProperty("accel");
        homingTurnSpeedProp = serializedObject.FindProperty("homingTurnSpeed");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        // Script 필드 (읽기 전용)
        using (new EditorGUI.DisabledScope(true))
        {
            EditorGUILayout.ObjectField("Script",
                MonoScript.FromScriptableObject((BulletMoveProfile)target),
                typeof(BulletMoveProfile),
                false);
        }

        EditorGUILayout.Space();

        // 공통
        EditorGUILayout.PropertyField(moveTypeProp, new GUIContent("Move Type"));
        EditorGUILayout.PropertyField(baseSpeedProp, new GUIContent("Base Speed"));
        GUILayout.Space(5);
        EditorGUILayout.PropertyField(RotateProp, new GUIContent("Rotate Bullet"));
        EditorGUILayout.PropertyField(RotateSpeedProp, new GUIContent("Rotate Speed"));



        EditorGUILayout.Space(5);

        // 선택된 타입에 따라 필요한 것만 표시
        var type = (BulletMoveType)moveTypeProp.enumValueIndex;

        switch (type)
        {
            case BulletMoveType.Straight:
                EditorGUILayout.HelpBox("직선 이동: 추가 파라미터 없음.", MessageType.Info);
                break;

            case BulletMoveType.Sine:
                EditorGUILayout.LabelField("Sine Settings", EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(sineAmplitudeProp, new GUIContent("Amplitude"));
                EditorGUILayout.PropertyField(sineFrequencyProp, new GUIContent("Frequency"));
                break;

            case BulletMoveType.Accel:
                EditorGUILayout.LabelField("Accel Settings", EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(accelProp, new GUIContent("Acceleration"));
                break;

            case BulletMoveType.Homing:
                EditorGUILayout.LabelField("Homing Settings", EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(homingTurnSpeedProp, new GUIContent("Turn Speed (deg/sec)"));
                break;
        }

        serializedObject.ApplyModifiedProperties();
    }
}
