// using System.Collections;
// using UnityEngine;
// using UnityEngine.UI;

// public class EnemyDialogueController : MonoBehaviour
// {
//     [Header("참조")]
//     public EnemyStatus enemy;
//     public Text dialogueText;
//     public GameObject dialoguePanel;

//     [Header("사망 횟수 기준")]
//     public int mockThreshold1 = 1;
//     public int mockThreshold2 = 2;
//     public int mockThreshold3 = 3;
//     public int mockThreshold4 = 4;
//     public int mockThreshold5 = 5;
//     public int mockThreshold6 = 6;

//     [Header("페이즈별 대사 SO (죽음 횟수 2회)")]
//     public EnemyDialogueAsset phase1_Normal;
//     public EnemyDialogueAsset phase2_Normal;
//     public EnemyDialogueAsset phase3_Normal;

//     [Header("페이즈별 대사 SO (죽음 횟수 1회)")]
//     public EnemyDialogueAsset phase1_Mock1;
//     public EnemyDialogueAsset phase2_Mock1;
//     public EnemyDialogueAsset phase3_Mock1;

//     [Header("페이즈별 대사 SO (죽음 횟수 2회)")]
//     public EnemyDialogueAsset phase1_Mock2;
//     public EnemyDialogueAsset phase2_Mock2;
//     public EnemyDialogueAsset phase3_Mock2;

//     [Header("페이즈별 대사 SO (죽음 횟수 3회)")]
//     public EnemyDialogueAsset phase1_Mock3;
//     public EnemyDialogueAsset phase2_Mock3;
//     public EnemyDialogueAsset phase3_Mock3;

//     [Header("페이즈별 대사 SO (죽음 횟수 4회)")]
//     public EnemyDialogueAsset phase1_Mock4;
//     public EnemyDialogueAsset phase2_Mock4;
//     public EnemyDialogueAsset phase3_Mock4;

//     [Header("페이즈별 대사 SO (죽음 횟수 5회)")]
//     public EnemyDialogueAsset phase1_Mock5;
//     public EnemyDialogueAsset phase2_Mock5;
//     public EnemyDialogueAsset phase3_Mock5;

//     [Header("페이즈별 대사 SO (죽음 횟수 6회)")]
//     public EnemyDialogueAsset phase1_Mock6;
//     public EnemyDialogueAsset phase2_Mock6;
//     public EnemyDialogueAsset phase3_Mock6;

//     [Header("타이핑 설정")]
//     public float charInterval = 0.2f;
//     public int typingSfxIndex = 0;           // ← SoundManager의 sfx[] 배열 인덱스!
//     public bool playOnWhitespace = false;    // 공백에도 소리 낼지

//     private void Update()
//     {
//         if (enemy == null)
//             enemy = FindObjectOfType<EnemyStatus>();
//     }

//     EnemyDialogueAsset GetCurrentDialogueAsset()
//     {
//         int deaths = 0;
//         if (SaveManager.Instance != null)
//             deaths = SaveManager.Instance.GetDeathCount();

//         int phase = enemy ? enemy.currentPhase : 1;

//         // 어떤 “라인 묶음”을 쓸지 결정
//         EnemyDialogueAsset asset = null;

//         if (deaths < mockThreshold1)
//         {
//             // 기본 대사
//             asset = GetPhaseAsset_Normal(phase);
//         }
//         else if (deaths < mockThreshold2)
//         {
//             // 죽음 1
//             asset = GetPhaseAsset_Mock1(phase);
//         }
//         else if (deaths < mockThreshold3)
//         {
//             // 죽음 2
//             asset = GetPhaseAsset_Mock2(phase);
//         }
//         else if (deaths < mockThreshold4)
//         {
//             // 죽음 3
//             asset = GetPhaseAsset_Mock3(phase);
//         }
//         else if (deaths < mockThreshold5)
//         {
//             // 죽음 4
//             asset = GetPhaseAsset_Mock4(phase);
//         }
//         else if (deaths < mockThreshold6)
//         {
//             // 죽음 5
//             asset = GetPhaseAsset_Mock5(phase);
//         }
//         else if (deaths > mockThreshold6)
//         {
//             // 죽음 2
//             asset = GetPhaseAsset_Mock6(phase);
//         }

//         return asset;
//     }

//     EnemyDialogueAsset GetPhaseAsset_Normal(int phase)
//     {
//         switch (phase)
//         {
//             case 1: return phase1_Normal;
//             case 2: return phase2_Normal;
//             case 3: return phase3_Normal;
//             default: return phase1_Normal;
//         }
//     }

//     EnemyDialogueAsset GetPhaseAsset_Mock1(int phase)
//     {
//         switch (phase)
//         {
//             case 1: return phase1_Mock1;
//             case 2: return phase2_Mock1;
//             case 3: return phase3_Mock1;
//             default: return phase1_Mock1;
//         }
//     }

//     EnemyDialogueAsset GetPhaseAsset_Mock2(int phase)
//     {
//         switch (phase)
//         {
//             case 1: return phase1_Mock2;
//             case 2: return phase2_Mock2;
//             case 3: return phase3_Mock2;
//             default: return phase1_Mock2;
//         }
//     }

//     EnemyDialogueAsset GetPhaseAsset_Mock3(int phase)
//     {
//         switch (phase)
//         {
//             case 1: return phase1_Mock3;
//             case 2: return phase2_Mock3;
//             case 3: return phase3_Mock3;
//             default: return phase1_Mock3;
//         }
//     }

//     EnemyDialogueAsset GetPhaseAsset_Mock4(int phase)
//     {
//         switch (phase)
//         {
//             case 1: return phase1_Mock4;
//             case 2: return phase2_Mock4;
//             case 3: return phase3_Mock4;
//             default: return phase1_Mock4;
//         }
//     }
//     EnemyDialogueAsset GetPhaseAsset_Mock5(int phase)
//     {
//         switch (phase)
//         {
//             case 1: return phase1_Mock5;
//             case 2: return phase2_Mock5;
//             case 3: return phase3_Mock5;
//             default: return phase1_Mock5;
//         }
//     }

//     EnemyDialogueAsset GetPhaseAsset_Mock6(int phase)
//     {
//         switch (phase)
//         {
//             case 1: return phase1_Mock6;
//             case 2: return phase2_Mock6;
//             case 3: return phase3_Mock6;
//             default: return phase1_Mock6;
//         }
//     }

//     /// <summary>
//     /// 적 턴 시작 시 호출: 현재 페이즈에 맞는 대사를 재생
//     /// </summary>
//     public IEnumerator PlayDialogueForCurrentPhase()
//     {
//         var asset = GetCurrentDialogueAsset();
//         if (asset == null || asset.lines == null || asset.lines.Length == 0)
//             yield break;

//         var input = BattleInputManager.Instance;
//         dialoguePanel.SetActive(true);

//         foreach (string line in asset.lines)
//         {
//             yield return StartCoroutine(TypeLine(line));

//             // 다음 줄로 넘어가기 위해 Z 누를 때까지 대기
//             while (!input.confirm)
//                 yield return null;

//             // 키 입력 소비 방지 (연속 넘어감 방지)
//             while (input.confirm)
//                 yield return null;
//         }

//         dialoguePanel.SetActive(false);
//     }

//     IEnumerator TypeLine(string line)
//     {
//         dialogueText.text = "";
//         var input = BattleInputManager.Instance;

//         for (int i = 0; i < line.Length; i++)
//         {
//             char c = line[i];
//             dialogueText.text += c;

//             // 타이핑 효과음 (SoundManager로 통일!)
//             if (typingSfxIndex >= 0)
//             {
//                 if (playOnWhitespace || !char.IsWhiteSpace(c))
//                 {
//                     SoundManager.Instance.PlaySFX(typingSfxIndex);
//                 }
//             }

//             // Z 누르면 즉시 완료
//             if (input.confirm)
//             {
//                 dialogueText.text = line;
//                 yield break;
//             }

//             // 글자 간 딜레이 (스킵 가능)
//             float timer = 0f;
//             while (timer < charInterval)
//             {
//                 if (input.confirm)
//                 {
//                     dialogueText.text = line;
//                     yield break;
//                 }
//                 timer += Time.deltaTime;
//                 yield return null;
//             }
//         }
//     }
// }

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyDialogueController : MonoBehaviour
{
    [Header("참조")]
    public EnemyStatus enemy;
    public Text dialogueText;
    public GameObject dialoguePanel;

    [Header("죽음 횟수별 대사 묶음 (위에서부터 아래로 순서대로 적용)")]
    public List<PhaseDialogueSet> dialogueSets = new List<PhaseDialogueSet>();

    [Header("타이핑 설정")]
    public float charInterval = 0.03f;
    public int typingSfxIndex = 0;
    public bool playOnWhitespace = false;

    private void Update()
    {
        if (enemy == null)
            enemy = FindObjectOfType<EnemyStatus>();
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

        var input = BattleInputManager.Instance;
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
        var input = BattleInputManager.Instance;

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