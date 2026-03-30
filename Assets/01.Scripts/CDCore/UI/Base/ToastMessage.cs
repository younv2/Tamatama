using TMPro;
using UnityEngine;

public class ToastMessage :MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI m_Text;

    public void SetText(string _str)
    {
        m_Text.text = _str;
    }
}
