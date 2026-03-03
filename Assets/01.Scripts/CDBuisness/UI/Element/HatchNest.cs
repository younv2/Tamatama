using UnityEngine;

public class HatchNest : MonoBehaviour
{
    [SerializeField] private HatchSlot m_EggPrefab;

    private SimpleObjectPool<HatchSlot> m_EggPool = new();

    public void Init()
    {
        m_EggPool.Init(m_EggPrefab, transform);
        for(int i =0; i < DataManager.Instance.GameData.GlobalConfigData.MaxHatchEggAmountInNest; i++)
        {
            var hatchSlot = m_EggPool.Get();
            hatchSlot.Init();
            if (i == 3)
                hatchSlot.SetHatchState(HatchSlot.HatchState.Locked);
            if (i == 4)
                hatchSlot.SetHatchState(HatchSlot.HatchState.Hatching);
            if (i == 5)
                hatchSlot.SetHatchState(HatchSlot.HatchState.EndHatch);
        }
        
    }
}

