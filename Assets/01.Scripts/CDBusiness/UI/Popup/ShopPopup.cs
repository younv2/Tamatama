using CD.Core;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 유저 전용 프리미엄 상점 팝업
/// 인앱 결제(IAP), 한정 패키지, 유료 재화 상품 등을 판매합니다.
/// </summary>
public class ShopPopup : BasePopup
{
    [Header("[Shop Category]")]
    [SerializeField] private TabPageController m_TabController;

    public override void OnPopupInit()
    {
        // 탭 구성 및 상품 리스트 초기화 로직 (추후 구현)
    }

    public override void Show()
    {
        base.Show();
        UpdateUI();
    }

    public override void UpdateUI()
    {
        // 상품 목록 및 유저 유료 재화 잔액 표시
    }
}
