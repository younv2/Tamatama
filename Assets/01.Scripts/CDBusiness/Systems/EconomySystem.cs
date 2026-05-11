using CD.Core;
using System.Linq;
using UnityEngine;

/// <summary>
/// 마을 전체의 경제 활동(거래, 이용료, 매입)을 관리하는 시스템
/// </summary>
public static class EconomySystem
{
    // 수수료율 (GlobalConfig 연동)
    public static float TransactionFeeRate => DataManager.Instance.GameData.GlobalConfigSettingData.BasicFeeRatio; 

    /// <summary>
    /// 타마 간의 거래 처리 (아이템 + 골드)
    /// </summary>
    public static bool TradeBetweenTamas(TamaData _seller, TamaData _buyer, long _price, BaseInventoryItemData _item)
    {
        // 1. 구매자 잔액 확인
        if (_buyer.Gold < _price)
        {
            CDLogger.Log($"{_buyer.Name}의 골드가 부족하여 거래 불가.", CDLogType.Gameplay);
            return false;
        }

        // 2. 판매자 아이템 보유 확인
        var sellerItem = _seller.Inventory.FirstOrDefault(x => x.Id == _item.Id && x.Grade == _item.Grade);
        if (sellerItem == null || sellerItem.Count < _item.Count)
        {
            CDLogger.Log($"{_seller.Name}에게 판매할 아이템이 부족합니다.", CDLogType.Gameplay);
            return false;
        }

        // 3. 골드 이동 및 수수료 정산 (PayGold 메서드 활용)
        if (_buyer.PayGold(_price, _seller))
        {
            // 4. 아이템 이동
            sellerItem.Count -= _item.Count;
            if (sellerItem.Count <= 0) _seller.Inventory.Remove(sellerItem);

            _buyer.AddItem(_item);
            
            CDLogger.Log($"[거래 완료] {_buyer.Name} -> {_seller.Name} : {_item.Id} x{_item.Count} ({_price} Gold)", CDLogType.Gameplay);
            return true;
        }

        return false;
    }

    /// <summary>
    /// <summary>
    /// 타마가 마을 시장(유저)에 아이템을 판매 (유저의 매입)
    /// </summary>
    public static bool SellToMarket(TamaData _seller, BaseInventoryItemData _item)
    {
        // 1. 아이템 정보 및 가격 확인
        if (!DataManager.Instance.GameData.ItemSettingData.ItemDataDic.TryGetValue(_item.Id, out var meta)) return false;

        // [추가] 재고량에 따른 역동적 가격 하락 로직
        long currentStock = PlayerInventoryUtil.GetItemCount(_item.Id);
        float priceRate = GetDynamicPriceRate(currentStock);
        
        // [횡령 로직] 규율성에 따른 수수료 탈취 여부 결정
        float devianceProb = _seller.GetDevianceProbability();
        bool isEmbezzling = UnityEngine.Random.Range(0f, 100f) < devianceProb;

        // 매입가 결정 (재고에 따른 감가 적용)
        float feeRate = TransactionFeeRate;
        long basePrice = (long)(meta.Price * _item.Count * priceRate);
        long fee = (long)(basePrice * feeRate);
        long totalBuyPrice = basePrice - fee;

        if (isEmbezzling)
        {
            // 수수료를 자기 주머니에 넣음 (마을 금고는 손해)
            totalBuyPrice += fee; 
            CDLogger.Log($"[횡령] {_seller.Name}이(가) 시장 판매 대금 중 수수료({fee} Gold)를 슬쩍했습니다! (확률: {devianceProb:F1}%)", CDLogType.Gameplay);
        }

        if (priceRate < 1.0f)
        {
            CDLogger.Log($"[시장 시세] {_item.Id}의 재고가 많아 매입가가 {priceRate * 100f:F0}%로 하락했습니다. (현재 재고: {currentStock})", CDLogType.Gameplay);
        }

        // 2. 타마 아이템 보유 확인
        var sellerItem = _seller.Inventory.FirstOrDefault(x => x.Id == _item.Id && x.Grade == _item.Grade);
        if (sellerItem == null || sellerItem.Count < _item.Count) return false;

        // 3. 정산 (마을 금고 잔액 확인 및 차감)
        bool useSystemFund = false;
        if (DataManager.Instance.PlayerData.Gold < totalBuyPrice)
        {
            useSystemFund = true;
            CDLogger.Log("[시장 매입] 마을 금고 자금이 부족하여 시스템 긴급 자금으로 매입합니다.", CDLogType.System);
        }

        if (useSystemFund || DataManager.Instance.PlayerData.UseGold(totalBuyPrice))
        {
            _seller.AddGold(totalBuyPrice);

            // 아이템 이동 (타마 -> 유저 인벤토리)
            sellerItem.Count -= _item.Count;
            if (sellerItem.Count <= 0) _seller.Inventory.Remove(sellerItem);

            PlayerInventoryUtil.AddItem(_item.Id, _item.Count);
            
            CDLogger.Log($"[매입 완료] 시장이 {_seller.Name}로부터 {_item.Id} x{_item.Count}를 {totalBuyPrice} Gold에 매입했습니다.", CDLogType.Gameplay);
            return true;
        }

        return false;
    }

    /// <summary>
    /// 재고량에 따른 가격 배율을 계산합니다.
    /// 0~100개: 100%
    /// 100~500개: 100% -> 50% (선형 감소)
    /// 500개 이상: 50% -> 10% (최저가 10% 유지)
    /// </summary>
    private static float GetDynamicPriceRate(long _currentStock)
    {
        if (_currentStock <= 100) return 1.0f;
        if (_currentStock <= 500)
        {
            // 100개일 때 1.0, 500개일 때 0.5가 되는 선형 보간
            float t = (_currentStock - 100) / 400f;
            return Mathf.Lerp(1.0f, 0.5f, t);
        }
        
        // 500개 이상일 때 점진적으로 더 하락하지만 최저 10% 보장
        float overStock = (_currentStock - 500) / 1000f;
        return Mathf.Max(0.1f, 0.5f - overStock);
    }

    /// <summary>
    /// 타마가 마을 시장(유저)으로부터 아이템을 구매
    /// </summary>
    public static bool BuyFromMarket(TamaData _buyer, string _itemId, int _count)
    {
        // 1. 아이템 정보 및 가격 확인 (매출가는 100% 가격)
        if (!DataManager.Instance.GameData.ItemSettingData.ItemDataDic.TryGetValue(_itemId, out var meta)) return false;
        long totalSellPrice = meta.Price * _count;

        // 2. 구매자 잔액 확인
        if (_buyer.Gold < totalSellPrice)
        {
            // 돈이 부족하면 대출 시도
            if (!RequestLoan(_buyer, totalSellPrice)) return false;
        }

        // 3. 유저(시장) 아이템 보유 확인
        if (PlayerInventoryUtil.GetItemCount(_itemId) < _count)
        {
            CDLogger.LogWarning($"[시장 판매] 재고 부족: {_itemId} (보유: {PlayerInventoryUtil.GetItemCount(_itemId)}, 필요: {_count})");
            return false;
        }

        // 4. 정산
        if (_buyer.PayGold(totalSellPrice)) // 유저에게 100% 골드 귀속
        {
            // 유저 인벤토리에서 아이템 차감
            if (PlayerInventoryUtil.RemoveItem(_itemId, _count))
            {
                // 타마에게 아이템 지급
                var newItem = new BaseInventoryItemData { Id = _itemId, Count = _count };
                if (_buyer.AddItem(newItem))
                {
                    CDLogger.Log($"[판매 완료] {_buyer.Name}이(가) 시장에서 {_itemId} x{_count}를 {totalSellPrice} Gold에 구매했습니다.", CDLogType.Gameplay);
                    return true;
                }
                else
                {
                    // 지급 실패 시 환불
                    _buyer.AddGold(totalSellPrice);
                    DataManager.Instance.PlayerData.Gold -= totalSellPrice; 
                    PlayerInventoryUtil.AddItem(_itemId, _count); // 아이템 롤백
                    return false;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// 타마가 마을 금고(유저)로부터 긴급 대출을 받음. 유저 자금이 없으면 시스템에서 긴급 발행합니다.
    /// </summary>
    public static bool RequestLoan(TamaData _tama, long _amount)
    {
        // 1. 유저 자산 확인 및 차감 시도
        if (DataManager.Instance.PlayerData.Gold >= _amount)
        {
            if (DataManager.Instance.PlayerData.UseGold(_amount))
            {
                _tama.Gold += _amount;
                _tama.Debt += _amount;
                CDLogger.Log($"[긴급 대출] 마을 금고에서 {_tama.Name}에게 {_amount} Gold 대출 완료.", CDLogType.Gameplay);
                return true;
            }
        }
        
        // 2. 마을 금고에도 돈이 없다면? 시스템에서 무상 발행 (최후의 보루)
        CDLogger.Log($"[시스템 구호] 마을 금고가 비어있어 시스템 긴급 자금을 {_tama.Name}에게 투입합니다.", CDLogType.System);
        _tama.Gold += _amount;
        _tama.Debt += _amount; // 여전히 빚으로 처리하여 나중에 환수
        return true;
    }
}
