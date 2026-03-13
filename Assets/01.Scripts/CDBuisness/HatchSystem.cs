using CD.Core;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;

public class HatchSystem : Singleton<HatchSystem>, IInitializable
{
    private CancellationTokenSource m_Cts;

    private bool m_IsInit = false;

    public bool IsInit => m_IsInit;

    public async UniTask InitAsync()
    {
        m_Cts = new CancellationTokenSource();
        
        // DataManager가 초기화될 때까지 대기
        await UniTask.WaitUntil(() => DataManager.Instance != null && DataManager.Instance.IsInit);
        
        if (DataManager.Instance.PlayerData == null)
        {
            CDLogger.LogError("[HatchSystem] PlayerData가 Null입니다. 타이머를 재개할 수 없습니다.");
            return;
        }

        CheckAndResumeHatchingTimers();
        
        m_IsInit = true; // 초기화 완료 표시
        CDLogger.Log("HatchSystem 초기화 완료", CDLogType.System);
    }

    private void CheckAndResumeHatchingTimers()
    {
        var nests = DataManager.Instance.PlayerData.HatchData.Nests;
        for (int i = 0; i < nests.Count; i++)
        {
            for (int j = 0; j < nests[i].Eggs.Count; j++)
            {
                var egg = nests[i].Eggs[j];
                if (egg.State == HatchState.Hatching)
                {
                    // 이미 완료 시간이 지났다면 즉시 상태 업데이트
                    if (DateTime.Now >= egg.EndTime)
                    {
                        egg.State = HatchState.EndHatch;
                        EventBus.Publish(new HatchCompleteEvent { NestIdx = i, EggIdx = j });
                    }
                    else
                    {
                        // 아직 진행 중이면 타이머 다시 태움
                        StartHatchTimer(i, j, egg.EndTime).Forget();
                    }
                }
            }
        }
    }

    // 부화 시작 (성공 여부 반환)
    public bool StartHatch(string _itemId, int _nestIdx = -1, int _eggIdx = -1)
    {
        var playerData = DataManager.Instance.PlayerData;
        var eggDetail = DataManager.Instance.GameData.GetEggDetail(_itemId);

        if (eggDetail == null)
        {
            CDLogger.LogError($"알 상세 정보를 찾을 수 없습니다: {_itemId}");
            return false;
        }

        // 슬롯 자동 찾기 로직
        if (_nestIdx == -1 || _eggIdx == -1)
        {
            if (!FindFirstEmptySlot(out _nestIdx, out _eggIdx))
            {
                UIManager.Instance.ShowToastMessage("사용 가능한 빈 둥지가 없습니다!");
                return false; // 실패 반환
            }
        }

        var slotData = playerData.HatchData.Nests[_nestIdx].Eggs[_eggIdx];

        double duration = UnityEngine.Random.Range((float)eggDetail.MinHatchTime, (float)eggDetail.MaxHatchTime);
        
        slotData.State = HatchState.Hatching;
        slotData.StartTime = DateTime.Now;
        slotData.EndTime = DateTime.Now.AddSeconds(duration);

        CDLogger.Log($"{_itemId} 부화 시작! Nest[{_nestIdx}] Slot[{_eggIdx}], 완료 예정: {slotData.EndTime}", CDLogType.Gameplay);

        // 타이머 시작
        StartHatchTimer(_nestIdx, _eggIdx, slotData.EndTime).Forget();
        
        // 아이템 소모를 위해 인벤토리 갱신 이벤트 발행
        EventBus.Publish(new InventoryUpdateEvent { UpdatedItemId = _itemId });
        
        return true; // 성공 반환
    }

    private async UniTaskVoid StartHatchTimer(int _nestIdx, int _eggIdx, DateTime _endTime)
    {
        var remain = _endTime - DateTime.Now;
        if (remain.TotalMilliseconds > 0)
        {
            // 남은 시간만큼 대기 (Update 없이 한 번만!)
            await UniTask.Delay(remain, cancellationToken: m_Cts.Token);
        }

        // 상태 변경 및 저장
        var egg = DataManager.Instance.PlayerData.HatchData.Nests[_nestIdx].Eggs[_eggIdx];
        if (egg.State == HatchState.Hatching)
        {
            egg.State = HatchState.EndHatch;
            
            CDLogger.Log($"알 부화 완료! Nest[{_nestIdx}], Egg[{_eggIdx}]", CDLogType.Gameplay);
            
            // 완료 이벤트 발행 (DataManager가 감지하여 저장 + UI 갱신)
            EventBus.Publish(new HatchCompleteEvent { NestIdx = _nestIdx, EggIdx = _eggIdx });
        }
    }

    // 빈 슬롯 찾기 도우미
    private bool FindFirstEmptySlot(out int _nestIdx, out int _eggIdx)
    {
        var nests = DataManager.Instance.PlayerData.HatchData.Nests;
        for (int i = 0; i < nests.Count; i++)
        {
            for (int j = 0; j < nests[i].Eggs.Count; j++)
            {
                if (nests[i].Eggs[j].State == HatchState.Empty)
                {
                    _nestIdx = i;
                    _eggIdx = j;
                    return true;
                }
            }
        }
        _nestIdx = -1;
        _eggIdx = -1;
        return false;
    }

    // 모든 슬롯의 부화 완료 여부 체크 (수동 호출용 유지)
    public void CheckAllHatchingProgress()
    {
        // 초기화되지 않았거나 데이터가 아직 로드되지 않은 경우 실행 차단
        if (!m_IsInit || DataManager.Instance?.PlayerData?.HatchData?.Nests == null)
            return;

        var nests = DataManager.Instance.PlayerData.HatchData.Nests;

        for (int i = 0; i < nests.Count; i++)
        {
            if (nests[i].Eggs == null) continue;

            for (int j = 0; j < nests[i].Eggs.Count; j++)
            {
                var egg = nests[i].Eggs[j];
                if (egg != null && egg.State == HatchState.Hatching && DateTime.Now >= egg.EndTime)
                {
                    egg.State = HatchState.EndHatch;
                    CDLogger.Log($"알 부화 완료! Nest[{i}], Egg[{j}]", CDLogType.Gameplay);
                    EventBus.Publish(new HatchCompleteEvent { NestIdx = i, EggIdx = j });
                }
            }
        }
    }

    public void ClaimHatchResult(int _nestIdx, int _eggIdx)
    {
        var nests = DataManager.Instance.PlayerData.HatchData.Nests;
        var egg = nests[_nestIdx].Eggs[_eggIdx];

        if (egg.State != HatchState.EndHatch) return;

        // TODO: 캐릭터 생성 및 지급 로직 구현
        
        egg.State = HatchState.Empty;
        EventBus.Publish(new HatchCompleteEvent { NestIdx = _nestIdx, EggIdx = _eggIdx });
    }

    public TimeSpan GetRemainingTime(int _nestIdx, int _eggIdx)
    {
        var egg = DataManager.Instance.PlayerData.HatchData.Nests[_nestIdx].Eggs[_eggIdx];
        if (egg.State != HatchState.Hatching) return TimeSpan.Zero;

        var remain = egg.EndTime - DateTime.Now;
        return remain.TotalSeconds > 0 ? remain : TimeSpan.Zero;
    }

    public void OnDestroy()
    {
        m_Cts?.Cancel();
        m_Cts?.Dispose();
    }
}
