using UnityEngine;

public class HatchNest : MonoBehaviour
{
    [SerializeField] private GameObject m_EggPrefab;

    private SimpleObjectPool<Transform> m_EggPool = new();


}

