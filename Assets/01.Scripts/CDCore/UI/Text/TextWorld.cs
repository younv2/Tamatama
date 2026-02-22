using TMPro;
using UnityEngine;

namespace CD.Core
{
    // 3D 월드 상에 띄울 때는 이거 붙이면 됨
    public class TextWorld : TextMeshPro
    {
        [SerializeField] private TextLocalizer m_Localizer = new TextLocalizer();

        protected override void Awake()
        {
            base.Awake();
            m_Localizer.Init(this);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            m_Localizer.OnEnable();
        }

        protected override void OnDisable()
        {
            m_Localizer.OnDisable();
            base.OnDisable();
        }

        public void SetLocalizeKey(string _key) => m_Localizer.SetKey(_key);
        public void SetTextOverride(string _text) => m_Localizer.SetTextOverride(_text);

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            m_Localizer.Init(this);
            m_Localizer.OnValidate();
        }
#endif
    }
}