using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CD.Core
{
    /// <summary>
    /// JSON 데이터가 단일 객체이거나 배열일 경우 모두 List<T>로 변환해주는 컨버터 (Generic version)
    /// </summary>
    public class SingleOrArrayConverter<T> : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return (objectType == typeof(List<T>));
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            JToken token = JToken.Load(reader);
            if (token.Type == JTokenType.Array)
            {
                return token.ToObject<List<T>>();
            }
            
            // 단일 값인 경우 리스트에 담아서 반환
            return new List<T> { token.ToObject<T>() };
        }

        public override bool CanWrite => false;

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 모든 List<T> 형태에 대해 단일 객체/배열 여부 상관없이 파싱해주는 비제네릭 컨버터
    /// </summary>
    public class UniversalSingleOrArrayConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType.IsGenericType && (objectType.GetGenericTypeDefinition() == typeof(List<>));
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            JToken token = JToken.Load(reader);
            Type itemType = objectType.GetGenericArguments()[0];
            
            // 리스트 인스턴스 생성
            var list = (IList)Activator.CreateInstance(objectType);

            if (token.Type == JTokenType.Array)
            {
                foreach (var item in token.Children())
                {
                    list.Add(item.ToObject(itemType, serializer));
                }
            }
            else if (token.Type != JTokenType.Null)
            {
                // 단일 값인 경우
                list.Add(token.ToObject(itemType, serializer));
            }

            return list;
        }

        public override bool CanWrite => false;

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }
}
