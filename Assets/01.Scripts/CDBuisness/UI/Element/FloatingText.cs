using UnityEngine;
using CD.Core;
using Cysharp.Threading.Tasks;

public class FloatingText : MonoBehaviour
{
    [SerializeField] private TextWorld m_Text;
    
    // 월드 공간에서는 CanvasGroup 대신 TextMeshPro의 컬러 알파값을 직접 조절합니다.
    public async UniTask PlayAsync(string _str, Color _color, Vector3 _worldPos)
    {
        m_Text.text = _str;
        m_Text.color = _color;
        
        // 1. 위치 설정: 스프라이트들보다 살짝 앞으로(Z: -1) 당겨서 출력
        transform.position = new Vector3(_worldPos.x, _worldPos.y, -1f);
        
        // 2. 크기 조절: RectTransform 기반일 경우 월드 단위에 맞게 스케일을 확 줄여야 함
        // 보통 월드 텍스트는 0.05 ~ 0.1 사이가 적당합니다.
        transform.localScale = new Vector3(0.05f, 0.05f, 1f);

        // 3. 소팅 설정: 렌더러를 찾아 레이어를 강제함
        var meshRenderer = m_Text.GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            meshRenderer.sortingLayerName = "UI"; // 혹은 "Top", "Entity" 등 존재하는 레이어명
            meshRenderer.sortingOrder = 500;      // 가장 큰 값으로 설정
        }

        float duration = 1.0f;
        float elapsed = 0f;
        Vector3 startPos = transform.position;
        Vector3 endPos = startPos + new Vector3(0, 0.5f, 0); 

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            transform.position = Vector3.Lerp(startPos, endPos, t);
            
            Color c = m_Text.color;
            c.a = 1f - t;
            m_Text.color = c;

            await UniTask.Yield(this.GetCancellationTokenOnDestroy());
        }
    }
}
