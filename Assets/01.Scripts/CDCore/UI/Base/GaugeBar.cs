using UnityEngine;
using UnityEngine.UI;
using CD.Core;

namespace CD.Core.UGUI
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
