/*
    Text v0.2

    기능 
        - 다국어 로컬라이징 적용을 자동화하기 위해 TextMeshProUGUI를 감싸는 나만의 텍스트 클래스 작성.
        - 각 UI 오브젝트마다 텍스트를 직접 수정하지 않아도, 언어 변경 시 자동으로 반영
        - 다국어에 따른 폰트 변경 정책도 함께 적용.

    Todo
        - key를 문자열로 입력받기 때문에, 오타 발생 시 치명적 → Enum 또는 ScriptableObject 기반 키 선택 구조로 개선 필요.
*/
using TMPro;
using UnityEngine;

namespace CD.Core
{
    // 캔버스(UI)에서 쓸 때는 이거 붙이면 됨
    public class TextUI : TextMeshProUGUI
    {
        // 로직을 위임할 객체 포함
        [SerializeField] private TextLocalizer m_Localizer = new TextLocalizer();

        protected override void Awake()
        {
            base.Awake();
            EnsureInit();
        }

        private bool m_IsLocalizerInit = false;
        private void EnsureInit()
        {
            if (m_IsLocalizerInit) return;
            m_Localizer.Init(this);
            m_IsLocalizerInit = true;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            EnsureInit(); // OnEnable에서도 안전하게 체크
            m_Localizer.OnEnable();
        }

        protected override void OnDisable()
        {
            m_Localizer.OnDisable();
            base.OnDisable();
        }

        // 밖에서 부를 함수들 래핑(Wrapping)
        public void SetLocalizeKey(string _key)
        {
            EnsureInit();
            m_Localizer.SetKey(_key);
        }

        public void SetCategoryAndKey(string _category, string _key)
        {
            EnsureInit();
            m_Localizer.SetCategoryAndKey(_category, _key);
        }

        public void SetTextOverride(string _text)
        {
            EnsureInit();
            m_Localizer.SetTextOverride(_text);
        }
    }
}