using CD.Core;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 타마 관리 페이지 (전직, 퇴출 등)
/// </summary>
public class TamaManagePage : TabPage
{
    [Header("[Management]")]
    [SerializeField] private Button m_JobChangeButton;
    [SerializeField] private Button m_ExpelButton;

    private TamaData m_Data;

    public override void OnInit()
    {
        m_JobChangeButton?.onClick.AddListener(OnJobChangeClicked);
        m_ExpelButton?.onClick.AddListener(OnExpelClicked);
    }

    public override void OnInit(int _prevPageIndex, int _myPageIndex)
    {
        Init();
    }

    public void SetData(TamaData _data)
    {
        m_Data = _data;
        UpdateUI();
    }

    public override void UpdateUI()
    {
        if (m_Data == null) return;
    }

    private void OnJobChangeClicked() 
    { 
        CDLogger.Log($"{m_Data.Name} JobChange Clicked", CDLogType.UI); 
    }

    private void OnExpelClicked() 
    { 
        CDLogger.LogWarning($"{m_Data.Name} Expel Clicked!", CDLogType.UI); 
    }
}
