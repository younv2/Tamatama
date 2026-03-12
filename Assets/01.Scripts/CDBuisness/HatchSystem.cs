using System;
using System.Collections.Generic;
using CD.Core;
using UnityEngine;

public class HatchSystem : Singleton<HatchSystem>
{
    // 부화 시작 (인덱스가 -1이면 빈 슬롯을 자동으로 찾음)
    public void StartHatch(string _itemId, int _nestIdx = -1, int _eggIdx = -1)
    {
        var playerData = DataManager.Instance.PlayerData;
        var eggDetail = DataManager.Instance.GameData.GetEggDetail(_itemId);

        if (eggDetail == null)
        {
            CDLogger.LogError($"알 상세 정보를 찾을 수 없습니다: {_itemId}");
            return;
        }

        // 슬롯 자동 찾기 로직
        if (_nestIdx == -1 || _eggIdx == -1)
        {
            if (!FindFirstEmptySlot(out _nestIdx, out _eggIdx))
            {
                UIManager.Instance.ShowToastMessage("사용 가능한 빈 둥지가 없습니다!");
                return;
            }
        }

        var slotData = playerData.HatchData.Nests[_nestIdx].Eggs[_eggIdx];

        double duration = UnityEngine.Random.Range((float)eggDetail.MinHatchTime, (float)eggDetail.MaxHatchTime);
        
        slotData.State = HatchState.Hatching;
        slotData.StartTime = DateTime.Now;
        slotData.EndTime = DateTime.Now.AddSeconds(duration);

        CDLogger.Log($"{_itemId} 부화 시작! Nest[{_nestIdx}] Slot[{_eggIdx}], 완료 예정: {slotData.EndTime}", CDLogType.Gameplay);

        DataManager.Instance.SaveData();
        
        EventBus.Publish(new InventoryUpdateEvent { UpdatedItemId = _itemId });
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

    // 모든 슬롯의 부화 완료 여부 체크
    public void CheckAllHatchingProgress()
    {
        var nests = DataManager.Instance.PlayerData.HatchData.Nests;
        bool isChanged = false;

        for (int i = 0; i < nests.Count; i++)
        {
            for (int j = 0; j < nests[i].Eggs.Count; j++)
            {
                var egg = nests[i].Eggs[j];
                if (egg.State == HatchState.Hatching && DateTime.Now >= egg.EndTime)
                {
                    egg.State = HatchState.EndHatch;
                    isChanged = true;
                    CDLogger.Log($"알 부화 완료! Nest[{i}], Egg[{j}]", CDLogType.Gameplay);
                }
            }
        }

        if (isChanged)
        {
            DataManager.Instance.SaveData();
        }
    }

    public void ClaimHatchResult(int _nestIdx, int _eggIdx)
    {
        var nests = DataManager.Instance.PlayerData.HatchData.Nests;
        var egg = nests[_nestIdx].Eggs[_eggIdx];

        if (egg.State != HatchState.EndHatch) return;

        // TODO: 캐릭터 생성 및 지급 로직 구현
        
        egg.State = HatchState.Empty;
        DataManager.Instance.SaveData();
    }

    public TimeSpan GetRemainingTime(int _nestIdx, int _eggIdx)
    {
        var egg = DataManager.Instance.PlayerData.HatchData.Nests[_nestIdx].Eggs[_eggIdx];
        if (egg.State != HatchState.Hatching) return TimeSpan.Zero;

        var remain = egg.EndTime - DateTime.Now;
        return remain.TotalSeconds > 0 ? remain : TimeSpan.Zero;
    }
}
