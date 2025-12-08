using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 버튼 뷰(View) 계층.
/// 하이라이트 UI와 액션 바인딩만 담당합니다.
/// </summary>
public class PlayerButton : MonoBehaviour
{

    private SpriteRenderer _sprite;
    private Color _originColor;
    [SerializeField] private Color highlightColor = Color.red;

    /// <summary>이 버튼에 바인딩된 액션</summary>
    void Awake()
    {
        _sprite = GetComponent<SpriteRenderer>();
        _originColor = _sprite.color;
    }

    /// <summary>하이라이트 상태 설정</summary>
    public void Highlight(bool on) => _sprite.color = on ? highlightColor : _originColor;
}
