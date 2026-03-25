using UnityEngine;
using CD.Core;

namespace CD.Core.UGUI
{
    public abstract class BaseTooltip : MonoBehaviour
    {
        public abstract void SetInfo(object _data); // 데이터를 object나 최상위 제네릭으로 받음
        public void SetPosition(Vector2 _pos) { /* 위치 보정 로직 */ }
    }
}
