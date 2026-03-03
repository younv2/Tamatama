using CD.Core;
using System.Collections.Generic;
using UnityEngine;

public class HatchNest : BaseUI
{
    [SerializeField] private HatchSlot m_EggPrefab;

    private SimpleObjectPool<HatchSlot> m_EggPool = new();
    public override void OnInit()
    {
        m_EggPool.Init(m_EggPrefab, transform);
    }

    public override void UpdateUI()
    {
        m_EggPool.ReleaseAll();
        foreach (var eggData in DataManager.Instance.PlayerData.HatchData.Nests[0].Eggs)
        {
            var hatchSlot = m_EggPool.Get();

            hatchSlot.SetData(eggData);
        }
    }
}

