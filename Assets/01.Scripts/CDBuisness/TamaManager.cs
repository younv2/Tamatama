using UnityEngine;
using CD.Core;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

public class TamaManager : Singleton<TamaManager>, IInitializable
{
    private List<TamaObject> m_TamaList = new();
    private Transform m_TamaRoot;
    private bool m_IsInit = false;
    public bool IsInit => m_IsInit;

    public async UniTask InitAsync()
    {
        // 타마들이 모여있을 루트 오브젝트 생성
        m_TamaRoot = new GameObject("TamaRoot").transform;
        Object.DontDestroyOnLoad(m_TamaRoot);

        // 초기 소환 (이미 저장된 캐릭터들)
        SpawnAllCharacters();

        m_IsInit = true;
        CDLogger.Log("TamaManager 초기화 완료", CDLogType.System);
        await UniTask.CompletedTask;
    }

    public void SpawnAllCharacters()
    {
        if (DataManager.Instance.PlayerData == null) return;

        var characters = DataManager.Instance.PlayerData.Characters;
        foreach (var data in characters)
        {
            SpawnTama(data);
        }
    }

    public void SpawnTama(CharacterData _data)
    {
        GameObject go = new GameObject($"Tama_{_data.Name}");
        go.transform.SetParent(m_TamaRoot);
        
        // 랜덤한 시작 위치 (0~3 범위 내)
        go.transform.position = new Vector3(Random.Range(-3f, 3f), Random.Range(-3f, 3f), 0);
        
        TamaObject tama = go.AddComponent<TamaObject>();
        tama.Init(_data);
        
        m_TamaList.Add(tama);
    }

    public void ClearAll()
    {
        foreach (var tama in m_TamaList)
        {
            if (tama != null) Object.Destroy(tama.gameObject);
        }
        m_TamaList.Clear();
    }
}
