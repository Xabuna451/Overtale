using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

[CustomEditor(typeof(WaveAsset))]
public class WaveAssetEditor : Editor
{
    SerializedProperty durationProp;
    SerializedProperty fireIntervalProp;
    SerializedProperty loopProp;
    SerializedProperty bulletSetsProp;

    ReorderableList bulletSetList;

    void OnEnable()
    {
        if (serializedObject == null || target == null) return;

        durationProp = serializedObject.FindProperty("duration");
        fireIntervalProp = serializedObject.FindProperty("fireInterval");
        loopProp = serializedObject.FindProperty("loop");
        bulletSetsProp = serializedObject.FindProperty("bulletSets");

        if (bulletSetsProp == null) return;

        bulletSetList = new ReorderableList(serializedObject, bulletSetsProp, true, true, true, true);

        bulletSetList.drawHeaderCallback = rect =>
        {
            EditorGUI.LabelField(rect, "BulletSets (패턴 묶음들)");
        };

        bulletSetList.drawElementCallback = (rect, index, active, focused) =>
        {
            var element = bulletSetsProp.GetArrayElementAtIndex(index);
            rect.y += 2;

            var patternProp = element.FindPropertyRelative("pattern");
            var statsProp = element.FindPropertyRelative("stats");
            var moveProp = element.FindPropertyRelative("move");
            var maxProp = element.FindPropertyRelative("maxFireCount");

            float lineH = EditorGUIUtility.singleLineHeight;
            float w = rect.width;
            float col = w / 3f;

            // 1줄째: Pattern / Stats / Move
            var row1 = new Rect(rect.x, rect.y, rect.width, lineH);
            EditorGUI.PropertyField(
                new Rect(row1.x, row1.y, col - 2, lineH),
                patternProp, GUIContent.none);
            EditorGUI.PropertyField(
                new Rect(row1.x + col, row1.y, col - 2, lineH),
                statsProp, GUIContent.none);
            EditorGUI.PropertyField(
                new Rect(row1.x + col * 2, row1.y, col - 2, lineH),
                moveProp, GUIContent.none);

            // 2줄째: 발사 횟수
            var row2 = new Rect(rect.x, rect.y + lineH + 2, rect.width, lineH);
            maxProp.intValue = EditorGUI.IntField(
                row2,
                "발사 횟수 / -1 == 무한",
                maxProp.intValue);
        };

        // 2줄 쓰니까 높이 늘리기
        bulletSetList.elementHeight = EditorGUIUtility.singleLineHeight * 2 + 12;

        bulletSetList.onAddCallback = list =>
        {
            int index = bulletSetsProp.arraySize;
            bulletSetsProp.InsertArrayElementAtIndex(index);
            var elem = bulletSetsProp.GetArrayElementAtIndex(index);
            elem.FindPropertyRelative("pattern").objectReferenceValue = null;
            elem.FindPropertyRelative("stats").objectReferenceValue = null;
            elem.FindPropertyRelative("move").objectReferenceValue = null;
            elem.FindPropertyRelative("maxFireCount").intValue = -1;
        };
    }

    public override void OnInspectorGUI()
    {
        if (bulletSetsProp == null)
        {
            EditorGUILayout.HelpBox("bulletSets 필드를 찾을 수 없습니다.", MessageType.Error);
            return;
        }

        serializedObject.Update();

        EditorGUILayout.PropertyField(durationProp);
        EditorGUILayout.PropertyField(fireIntervalProp);
        EditorGUILayout.PropertyField(loopProp);

        EditorGUILayout.Space(10);
        bulletSetList.DoLayoutList();

        serializedObject.ApplyModifiedProperties();
    }
}
