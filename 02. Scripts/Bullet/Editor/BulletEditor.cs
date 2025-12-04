using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Bullet))]
public class BulletEditor : Editor
{
    // SerializedProperty 캐시
    SerializedProperty statsProp;
    SerializedProperty moveProfileProp;
    SerializedProperty homingTargetProp;

    bool showRuntimeInfo = true;

    void OnEnable()
    {
        statsProp        = serializedObject.FindProperty("stats");
        moveProfileProp  = serializedObject.FindProperty("moveProfile");
        homingTargetProp = serializedObject.FindProperty("homingTarget");
    }

    public override void OnInspectorGUI()
    {
        // 항상 최신 상태 동기화
        serializedObject.Update();

        // Script 필드(읽기전용)
        using (new EditorGUI.DisabledScope(true))
        {
            EditorGUILayout.ObjectField(
                "Script",
                MonoScript.FromMonoBehaviour((Bullet)target),
                typeof(Bullet),
                false
            );
        }

        EditorGUILayout.Space();

        DrawStatsSection();
        EditorGUILayout.Space(5);
        DrawMoveSection();
        EditorGUILayout.Space(5);
        DrawTargetSection();
        EditorGUILayout.Space(10);
        DrawRuntimeSection();

        // 변경사항 적용
        serializedObject.ApplyModifiedProperties();
    }

    void DrawStatsSection()
    {
        EditorGUILayout.LabelField("Stats", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(statsProp);

        var stats = statsProp.objectReferenceValue as BulletStatsAsset;
        if (stats != null)
        {
            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.IntField("Damage", stats.damage);
                EditorGUILayout.FloatField("Speed", stats.speed);
                EditorGUILayout.FloatField("Lifetime", stats.lifetime);
            }
        }
        else
        {
            EditorGUILayout.HelpBox("BulletStatsAsset 이 할당되지 않았습니다.", MessageType.Warning);
        }
    }

    void DrawMoveSection()
    {
        EditorGUILayout.LabelField("Move Profile", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(moveProfileProp);

        var move = moveProfileProp.objectReferenceValue as BulletMoveProfile;
        if (move == null)
        {
            EditorGUILayout.HelpBox("BulletMoveProfile 이 할당되지 않았습니다.", MessageType.Warning);
            return;
        }

        // MoveProfile 내부 요약만 보여주고, 실제 값 편집은 MoveProfile 에셋에서 하게 둠
        using (new EditorGUI.DisabledScope(true))
        {
            EditorGUILayout.EnumPopup("Move Type", move.moveType);

            switch (move.moveType)
            {
                case BulletMoveType.Straight:
                    EditorGUILayout.LabelField("설명", "직선 이동");
                    break;

                case BulletMoveType.Sine:
                    EditorGUILayout.LabelField("설명", "사인파 이동");
                    EditorGUILayout.FloatField("Amplitude", move.sineAmplitude);
                    EditorGUILayout.FloatField("Frequency", move.sineFrequency);
                    break;

                case BulletMoveType.Accel:
                    EditorGUILayout.LabelField("설명", "가속 이동");
                    EditorGUILayout.FloatField("Accel", move.accel);
                    break;

                case BulletMoveType.Homing:
                    EditorGUILayout.LabelField("설명", "유도 이동");
                    EditorGUILayout.FloatField("Turn Speed", move.homingTurnSpeed);
                    break;
            }
        }

        EditorGUILayout.HelpBox("세부 파라미터 수정은 MoveProfile 에셋을 직접 선택해서 편집하세요.", MessageType.Info);
    }

    void DrawTargetSection()
    {
        EditorGUILayout.LabelField("Target", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(homingTargetProp);

        var move = moveProfileProp.objectReferenceValue as BulletMoveProfile;
        if (move != null && move.moveType == BulletMoveType.Homing && homingTargetProp.objectReferenceValue == null)
        {
            EditorGUILayout.HelpBox("Homing 타입인데 homingTarget 이 비어 있습니다.", MessageType.Warning);
        }
    }

    void DrawRuntimeSection()
    {
        showRuntimeInfo = EditorGUILayout.Foldout(showRuntimeInfo, "Runtime Info (Play Mode)");
        if (!showRuntimeInfo)
            return;

        using (new EditorGUI.DisabledScope(!Application.isPlaying))
        {
            if (!Application.isPlaying)
            {
                EditorGUILayout.HelpBox("플레이 모드에서만 런타임 정보를 볼 수 있습니다.", MessageType.Info);
                return;
            }

            var bullet = (Bullet)target;

            EditorGUILayout.Vector2Field("Position", bullet.Position);
            EditorGUILayout.Vector2Field("Direction", bullet.Direction);
            EditorGUILayout.FloatField("Current Speed", bullet.CurrentSpeed);
            EditorGUILayout.FloatField("Spawn Time", bullet.SpawnTime);
        }
    }
}
