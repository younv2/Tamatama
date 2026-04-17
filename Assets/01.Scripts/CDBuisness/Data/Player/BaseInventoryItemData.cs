using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public enum ItemType
{
    None,
    Goods,
    Egg,
    Build
}

public enum ItemGrade 
{ 
    Normal, 
    Rare, 
    Epic, 
    Legend 
}

/// <summary>
/// 아이템 데이터의 기본 클래스. 
/// </summary>
[Serializable]
[JsonConverter(typeof(ItemDataConverter))]
public class BaseInventoryItemData
{
    [JsonProperty("Type")] public virtual string Discriminator => "Base"; 
    [JsonProperty("Id")] public string Id;
    [JsonProperty("Count")] public long Count;
    [JsonProperty("Grade")] public ItemGrade Grade;
}

[Serializable]
public class EggInventoryItemData : BaseInventoryItemData
{
    [JsonProperty("Type")] public override string Discriminator => "Egg";
    [JsonProperty("Temp")] public float Temperature; 
}

[Serializable]
public class GoodsInventoryItemData : BaseInventoryItemData
{
    [JsonProperty("Type")] public override string Discriminator => "Goods";
    [JsonProperty("Dur")] public int Durability; 
}

/// <summary>
/// $type 대신 "Type" 필드를 보고 적절한 자식 클래스를 생성해주는 로더
/// </summary>
public class ItemDataConverter : JsonConverter
{
    public override bool CanConvert(Type objectType) => objectType == typeof(BaseInventoryItemData);

    // 쓰기는 기본 로직을 사용하게 하여 StackOverflow 방지
    public override bool CanWrite => false;

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null) return null;

        JObject jo = JObject.Load(reader);
        string type = jo["Type"]?.Value<string>();

        BaseInventoryItemData item = type switch
        {
            "Egg" => new EggInventoryItemData(),
            "Goods" => new GoodsInventoryItemData(),
            _ => new BaseInventoryItemData()
        };

        // 수동 할당으로 재귀 호출 차단 (StackOverflow 방지)
        if (jo["Id"] != null) item.Id = jo["Id"].ToString();
        if (jo["Count"] != null) item.Count = jo["Count"].Value<long>();
        if (jo["Grade"] != null) Enum.TryParse(jo["Grade"].ToString(), out item.Grade);

        // 자식 클래스 전용 필드 처리
        if (item is EggInventoryItemData egg && jo["Temp"] != null)
            egg.Temperature = jo["Temp"].Value<float>();
        else if (item is GoodsInventoryItemData goods && jo["Dur"] != null)
            goods.Durability = jo["Dur"].Value<int>();

        return item;
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        throw new NotImplementedException("CanWrite가 false이므로 호출되지 않습니다.");
    }
}
