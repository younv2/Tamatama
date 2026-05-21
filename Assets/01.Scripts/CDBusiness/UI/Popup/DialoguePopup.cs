using CD.Core;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Cysharp.Threading.Tasks;

public class DialoguePopup : BasePopup
{
    [Header("[UI Components]")]
    [SerializeField] private TextUI m_SpeakerText;
    [SerializeField] private TextUI m_ContentText;
    [SerializeField] private Image m_Portrait;
    [SerializeField] private GameObject m_NextIndicator;
    [SerializeField] private Button m_ClickArea;

    private bool m_IsTyping = false;
    private string m_TargetContent;
    private Tween m_TypeTween;

    public override void OnPopupInit()
    {
        m_ClickArea.onClick.AddListener(OnClickArea);
    }

    public override void Show()
    {
        // [추가] 팝업 자체의 등장 애니메이션 속도 강제 조정 (0.2초)
        var anims = GetComponentsInChildren<DOTweenAnimation>(true);
        foreach (var anim in anims)
        {
            anim.duration = 0.2f;
        }

        base.Show();
        // 리스너 등록 전에 기존 리스너 제거 (안전장치)
        DialogueManager.Instance.OnLineStarted -= UpdateLine;
        DialogueManager.Instance.OnLineStarted += UpdateLine;
    }

    public override void Hide()
    {
        DialogueManager.Instance.OnLineStarted -= UpdateLine;
        m_TypeTween?.Kill();
        base.Hide();
    }

    private void UpdateLine(DialogueSettingDataElement _line)
    {
        // [수정] SpeakerName 필드를 키로 사용하여 로컬라이징된 이름 가져오기
        m_SpeakerText.text = LocalizingManager.Instance.GetText(LocalizationCategory.DialogueSpeaker, _line.SpeakerName);
        
        // [수정] GroupId_Step 형식을 키로 사용하여 로컬라이징 텍스트 가져오기
        string contentKey = $"{_line.GroupId}_{_line.Step}";
        m_TargetContent = LocalizingManager.Instance.GetText(LocalizationCategory.DialogueContent, contentKey);
        
        // 초상화 처리
        UpdatePortrait(_line.PortraitPath).Forget();

        // 타이핑 효과 시작
        StartTyping();
    }

    private async UniTaskVoid UpdatePortrait(string _path)
    {
        if (m_Portrait == null) return;

        if (string.IsNullOrEmpty(_path) || _path == "None")
        {
            m_Portrait.gameObject.SetActive(false);
            return;
        }

        // 스프라이트 로드 완료 전까지 숨겨두어 None 이미지 노출 방지
        m_Portrait.gameObject.SetActive(false);
        var sprite = await ResourcesSystem.Instance.LoadResourceAsync<Sprite>(_path);
        if (sprite != null)
        {
            m_Portrait.sprite = sprite;
            m_Portrait.gameObject.SetActive(true);
        }
    }

    private void StartTyping()
    {
        m_TypeTween?.Kill();
        m_ContentText.text = "";
        m_IsTyping = true;
        m_NextIndicator?.SetActive(false);

        // [수정] 타이핑 속도 대폭 향상 (최소 0.2초, 글자당 0.015초)
        float duration = Mathf.Max(0.2f, m_TargetContent.Length * 0.015f);

        m_TypeTween = DOTween.To(() => 0, x => {
            int len = Mathf.FloorToInt(m_TargetContent.Length * x / duration);
            m_ContentText.text = m_TargetContent.Substring(0, len);
        }, duration, duration)
        .SetEase(Ease.Linear)
        .OnComplete(() => {
            FinishTyping();
        });
    }

    private void FinishTyping()
    {
        m_TypeTween?.Kill();
        m_ContentText.text = m_TargetContent;
        m_IsTyping = false;
        m_NextIndicator?.SetActive(true);
    }

    private void OnClickArea()
    {
        if (m_IsTyping)
        {
            // 타이핑 중이면 즉시 완료
            FinishTyping();
        }
        else
        {
            // 완료 상태면 다음 대사로
            DialogueManager.Instance.NextLine();
        }
    }

    public override void UpdateUI() { }
}
