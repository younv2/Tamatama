using CD.Core;
using UnityEngine;

public class TamaMenuPage : TabPage
{
    [SerializeField] private CDButton m_RenameBtn;
    [SerializeField] private CDButton m_LockBtn;
    [SerializeField] private CDButton m_ReleaseBtn;

    private TamaData m_Data;

    public override void OnInit(int _prevPageIndex, int _myPageIndex)
    {
        if (m_RenameBtn != null) m_RenameBtn.onClick.AddListener(() => CDLogger.Log($"{m_Data?.Name} 이름 변경"));
        if (m_LockBtn != null) m_LockBtn.onClick.AddListener(() => CDLogger.Log($"{m_Data?.Name} 잠금 상태 변경"));
        if (m_ReleaseBtn != null) m_ReleaseBtn.onClick.AddListener(OnReleaseClicked);
    }

    public void SetData(TamaData _data)
    {
        m_Data = _data;
    }

    private void OnReleaseClicked()
    {
        if (m_Data == null) return;
        CDLogger.Log($"{m_Data.Name} 방출 확인 팝업 요청");
    }
}
