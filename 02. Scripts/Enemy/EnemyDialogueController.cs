using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyDialogueController : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private BattleContext battleContext;
    public EnemyStatus enemy;
    public Text dialogueText;
    public GameObject dialoguePanel;

    [Header("죽음 횟수별 대사 묶음 (위에서부터 아래로 순서대로 적용)")]
    public List<PhaseDialogueSet> dialogueSets = new List<PhaseDialogueSet>();

    [Header("타이핑 설정")]
    public float charInterval = 0.03f;
    public int typingSfxIndex = 0;
    public bool playOnWhitespace = false;

    void Awake()
    {
        if (!battleContext) battleContext = FindFirstObjectByType<BattleContext>();
    }

    // 현재 상황에 맞는 대사 묶음 찾기
    PhaseDialogueSet GetCurrentDialogueSet()
    {
        int deaths = SaveManager.Instance?.GetDeathCount() ?? 0;
        int phase = enemy?.currentPhase ?? 1;

        // 죽음 횟수 조건에 맞는 마지막(가장 높은 우선순위) 대사 묶음 찾기
        PhaseDialogueSet selected = null;

        foreach (var set in dialogueSets)
        {
            if (deaths >= set.minDeathCount &&
                (set.maxDeathCount == -1 || deaths <= set.maxDeathCount))
            {
                selected = set;  // 나중에 온 게 덮어씌움 → 리스트 순서 중요!
            }
        }

        return selected;
    }

    EnemyDialogueAsset GetCurrentDialogueAsset()
    {
        var set = GetCurrentDialogueSet();
        if (set == null) return null;

        int phase = enemy?.currentPhase ?? 1;
        return set.GetDialogueForPhase(phase);
    }

    public IEnumerator PlayDialogueForCurrentPhase()
    {
        var asset = GetCurrentDialogueAsset();
        if (asset == null || asset.lines == null || asset.lines.Length == 0)
            yield break;

        var input = battleContext.Input;
        dialoguePanel.SetActive(true);

        foreach (string line in asset.lines)
        {
            yield return StartCoroutine(TypeLine(line));

            // 다음 줄 대기
            while (!input.confirm) yield return null;
            while (input.confirm) yield return null;  // 입력 소비
        }

        dialoguePanel.SetActive(false);
    }

    IEnumerator TypeLine(string line)
    {
        dialogueText.text = "";
        var input = battleContext.Input;

        for (int i = 0; i < line.Length; i++)
        {
            dialogueText.text += line[i];

            if (typingSfxIndex >= 0)
            {
                if (playOnWhitespace || !char.IsWhiteSpace(line[i]))
                    SoundManager.Instance.PlaySFX(typingSfxIndex);
            }

            if (input.confirm)
            {
                dialogueText.text = line;
                yield break;
            }

            float t = 0;
            while (t < charInterval)
            {
                if (input.confirm)
                {
                    dialogueText.text = line;
                    yield break;
                }
                t += Time.deltaTime;
                yield return null;
            }
        }
    }

}