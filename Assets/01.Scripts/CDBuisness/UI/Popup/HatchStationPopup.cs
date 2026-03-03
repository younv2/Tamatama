using CD.Core;
using UnityEngine;

public class HatchStationPopup : BasePopup
{
    
    [SerializeField] private HatchNest m_NestPrefab;
    [SerializeField] private Transform m_NestContainer;

    private SimpleObjectPool<HatchNest> m_NestPool = new();
    

    public override void OnPopupInit()
    {
        m_NestPool.Init(m_NestPrefab, m_NestContainer);
    }

    public override void UpdateUI()
    {
        var nest = m_NestPool.Get();

        nest.Show();
    }
}
