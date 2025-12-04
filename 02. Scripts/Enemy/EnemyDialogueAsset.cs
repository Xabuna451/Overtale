using UnityEngine;

[CreateAssetMenu(menuName = "Battle/EnemyDialogue")]
public class EnemyDialogueAsset : ScriptableObject
{
    [Header("순서대로 출력할 대사들")]
    [TextArea(2, 3)]
    public string[] lines;
}
