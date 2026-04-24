using UnityEngine;
using UnityEngine.UI;

namespace CD.Core
{
    /// <summary>
    /// 게이지(HP, MP, Energy 등)를 시각적으로 표시하기 위한 공통 UI 클래스
    /// </summary>
    public class GaugeUI : MonoBehaviour
    {
        [SerializeField] private Image m_FillImage;
        [SerializeField] private bool m_UseLerp = true;
        [SerializeField] private float m_LerpSpeed = 5.0f;

        private float m_TargetRatio = 1.0f;
        private float m_CurrentRatio = 1.0f;

        /// <summary>
        /// 게이지 비율을 설정합니다 (0.0 ~ 1.0)
        /// </summary>
        public void SetGauge(float _ratio, bool _immediate = false)
        {
            m_TargetRatio = Mathf.Clamp01(_ratio);

            if (_immediate || !m_UseLerp)
            {
                m_CurrentRatio = m_TargetRatio;
                ApplyRatio();
            }
        }

        private void Update()
        {
            if (m_UseLerp && !Mathf.Approximately(m_CurrentRatio, m_TargetRatio))
            {
                m_CurrentRatio = Mathf.Lerp(m_CurrentRatio, m_TargetRatio, Time.deltaTime * m_LerpSpeed);
                ApplyRatio();
            }
        }

        private void ApplyRatio()
        {
            if (m_FillImage != null)
            {
                m_FillImage.fillAmount = m_CurrentRatio;
            }
        }
    }
}
