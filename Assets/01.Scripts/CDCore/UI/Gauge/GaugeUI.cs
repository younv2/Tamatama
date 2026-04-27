using UnityEngine;
using UnityEngine.UI;

namespace CD.Core
{
    /// <summary>
    /// 게이지(HP, MP, Energy 등)를 시각적으로 표시하기 위한 공통 UI 클래스
    /// </summary>
    public class GaugeUI : MonoBehaviour
    {
        [Header("[Standard Mode]")]
        [SerializeField] private Image m_FillImage;

        [Header("[Bipolar Mode]")]
        [SerializeField] private bool m_IsBipolar = false;
        [SerializeField] private Image m_FillLeft;  // Pivot should be Right, Fill Origin: Right
        [SerializeField] private Image m_FillRight; // Pivot should be Left, Fill Origin: Left
        [SerializeField] private RectTransform m_Pointer; // Optional: Moves based on ratio (0 = Left, 0.5 = Center, 1 = Right)
        [SerializeField] private float m_PointerRange = 100f; // Max distance from center

        [Header("[Common Settings]")]
        [SerializeField] private bool m_UseLerp = true;
        [SerializeField] private float m_LerpSpeed = 5.0f;

        private float m_TargetRatio = 0.5f;
        private float m_CurrentRatio = 0.5f;

        private void Awake()
        {
            ApplyRatio();
        }

        /// <summary>
        /// 게이지 비율을 설정합니다 (0.0 ~ 1.0)
        /// Standard: 0 (Empty) ~ 1 (Full)
        /// Bipolar: 0 (Left Full) ~ 0.5 (Center) ~ 1 (Right Full)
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
            if (m_IsBipolar)
            {
                float offset = m_CurrentRatio - 0.5f; // -0.5 ~ 0.5
                
                // 1. 게이지 채우기 (절반씩 담당하므로 offset * 2를 사용해 0~1 범위를 만듦)
                if (m_FillRight != null) 
                    m_FillRight.fillAmount = Mathf.Max(0, offset * 2f);
                
                if (m_FillLeft != null) 
                    m_FillLeft.fillAmount = Mathf.Max(0, -offset * 2f);

                // 2. 포인터 위치 (전체 너비를 기준으로 offset만큼 이동)
                if (m_Pointer != null)
                {
                    float totalWidth = ((RectTransform)transform).rect.width;
                    float posX = offset * totalWidth; // -0.5 * width ~ 0.5 * width
                    m_Pointer.anchoredPosition = new Vector2(posX, m_Pointer.anchoredPosition.y);
                }
            }
            else
            {
                if (m_FillImage != null)
                {
                    m_FillImage.fillAmount = m_CurrentRatio;
                }
            }
        }
    }
}
