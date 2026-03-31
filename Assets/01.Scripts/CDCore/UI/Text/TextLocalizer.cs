using TMPro;
using UnityEngine;

namespace CD.Core
{
    [System.Serializable] // 인스펙터에서 보일 수 있게
    public class TextLocalizer
    {
        public enum FontPolicy { Auto, Fixed }

        [SerializeField] private string m_Category;
        [SerializeField] private string m_Key;
        [SerializeField] private FontPolicy m_FontPolicy = FontPolicy.Auto;
        [SerializeField] private bool m_IsIgnore = false;

        private TMP_Text m_Target; // UI든 3D든 다 받음
        private LocalizingManager m_Mgr;

        // 초기화 (주인을 받아옴)
        public void Init(TMP_Text _owner)
        {
            m_Target = _owner;
            m_Mgr = LocalizingManager.Instance;
        }

        public void OnEnable()
        {
            if (m_Mgr == null) m_Mgr = LocalizingManager.Instance;

            if (m_Mgr != null)
            {
                m_Mgr.OnLanguageChanged += HandleLanguageChanged;
                Refresh();
            }
        }

        public void OnDisable()
        {
            if (m_Mgr != null)
                m_Mgr.OnLanguageChanged -= HandleLanguageChanged;
        }

        public void SetKey(string _key)
        {
            m_Key = _key;
            m_IsIgnore = false;
            Refresh();
        }

        public void SetCategoryAndKey(string _category, string _key)
        {
            m_Category = _category;
            m_Key = _key;
            m_IsIgnore = false;
            Refresh();
        }

        public void SetTextOverride(string _text)
        {
            m_IsIgnore = true;
            if (m_Target != null) m_Target.text = _text;
        }

        private void Refresh()
        {
            if (m_IsIgnore || m_Mgr == null || m_Target == null) return;
            if(m_Key == null || m_Category ==null) return;
            // 텍스트 교체
            m_Target.text = m_Mgr.GetText(m_Category,m_Key);

            // 폰트 교체
            if (m_FontPolicy == FontPolicy.Auto)
            {
                var font = m_Mgr.GetFontByLanguage(m_Mgr.CurLanguage);
                if (font != null) m_Target.font = font;
            }
        }

        private void HandleLanguageChanged(LocalizationLanguage _lang) => Refresh();
    }
}