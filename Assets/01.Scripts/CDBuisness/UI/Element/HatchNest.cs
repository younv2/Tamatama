using UnityEngine;

public class HatchNest : MonoBehaviour
{
    [SerializeField] private GameObject m_EggPrefab;

    private SimpleObjectPool<Transform> m_EggPool = new();

    public void Init()
    {
        m_EggPool.Init(m_EggPrefab.transform, transform);
        for(int i =0; i < DataManager.Instance.GameData.GlobalConfigData.MaxHatchEggAmountInNest; i++)
        {
            m_EggPool.Get();
        }
        
    }
}

