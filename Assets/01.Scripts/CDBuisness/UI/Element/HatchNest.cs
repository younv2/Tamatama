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
        }
        
    }
}

