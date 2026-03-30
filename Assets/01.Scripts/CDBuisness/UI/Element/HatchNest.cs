using CD.Core;
using CD.Core.UGUI;
using System.Collections.Generic;
using UnityEngine;

public class HatchNest : BaseUI
{
    [SerializeField] private HatchSlot m_EggPrefab;

    private SimpleObjectPool<HatchSlot> m_EggPool = new();
    private int m_NestIdx;

    public override void OnInit()
    {
        m_EggPool.Init(m_EggPrefab, transform);
    }

    public void SetData(int _nestIdx)
    {
        m_NestIdx = _nestIdx;
    }

    public override void UpdateUI()
    {
        m_EggPool.ReleaseAll();
        var nestData = DataManager.Instance.PlayerData.HatchData.Nests[m_NestIdx];
        
        for (int i = 0; i < nestData.Eggs.Count; i++)
        {
            var hatchSlot = m_EggPool.Get();
            hatchSlot.transform.SetAsLastSibling(); // 시각적 순서를 데이터 순서와 일치시킴
            hatchSlot.SetData(nestData.Eggs[i], m_NestIdx, i);
        }
    }
}
