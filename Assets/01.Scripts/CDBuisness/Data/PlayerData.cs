using CD.Core;

public class PlayerData
{
    public HatchData HatchData { get; private set; } = new();
    public void Init()
    {
        var config = DataManager.Instance.GameData.GlobalConfigData;
        HatchData.InitData(config.MaxNestAmount, config.MaxHatchEggAmountInNest, config.BaseHatchEggAmountInNest);


        CDLogger.Log("플레이어 데이터 초기화 완료", CDLogType.System);
    }
}
