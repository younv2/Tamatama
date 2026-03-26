using UnityEngine;
using UnityEngine.UIElements;
using CD.Core;
using CD.Core.UIToolkit;
using Cysharp.Threading.Tasks;

public class ToastUI : BaseUI
{
    private VisualElement m_ToastBox;
    private Label m_ToastLabel;

    protected override void Awake()
    {
        base.Awake();
        m_ToastBox = m_Root.Q<VisualElement>("toast-box");
        m_ToastLabel = m_Root.Q<Label>("toast-text");
    }

    public async UniTask ShowMessage(string _message, float _duration)
    {
        m_ToastLabel.text = _message;
        
        // 등장 애니메이션 (USS 클래스 활용)
        m_ToastBox.AddToClassList("show");
        
        await UniTask.Delay((int)(_duration * 1000));
        
        // 퇴장 애니메이션
        m_ToastBox.RemoveFromClassList("show");
        
        await UniTask.Delay(300); // 애니메이션 시간 대기
    }

    protected override void OnShow() { }
    protected override void OnHide() { }
}
