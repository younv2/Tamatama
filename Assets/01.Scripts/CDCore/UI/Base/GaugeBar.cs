using UnityEngine;
using UnityEngine.UI;

namespace CD.Core
{
    public class GaugeBar : MonoBehaviour
    {
        [SerializeField] private Image m_Background;
        [SerializeField] private Image m_GaugeBar;

        public void SetGaugeBar(float _value)
        {
            m_GaugeBar.fillAmount = _value;
        }
    }
}
