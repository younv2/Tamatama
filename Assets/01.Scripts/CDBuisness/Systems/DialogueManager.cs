using System;
using System.Collections.Generic;
using CD.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class DialogueManager : Singleton<DialogueManager>, IInitializable
{
    private bool m_IsInit = false;
    public bool IsInit => m_IsInit;

    private Queue<DialogueSettingDataElement> m_DialogueQueue = new();
    private DialogueSettingDataElement m_CurrentLine;
    
    public Action OnDialogueStarted;
    public Action<DialogueSettingDataElement> OnLineStarted;
    public Action OnDialogueEnded;

    public async UniTask InitAsync()
    {
        m_IsInit = true;
        await UniTask.CompletedTask;
    }

    public void StartDialogue(string _groupId)
    {
        if (string.IsNullOrEmpty(_groupId))
        {
            OnDialogueEnded?.Invoke();
            return;
        }

        var lines = DataManager.Instance.GameData.DialogueSettingData.GetDialogueGroup(_groupId);
        if (lines == null || lines.Count == 0)
        {
            CDLogger.LogWarning($"[Dialogue] 그룹 ID '{_groupId}'를 찾을 수 없거나 대사가 없습니다.");
            OnDialogueEnded?.Invoke();
            return;
        }

        m_DialogueQueue.Clear();
        foreach (var line in lines)
        {
            m_DialogueQueue.Enqueue(line);
        }

        OnDialogueStarted?.Invoke();
        
        // 다이얼로그 팝업 띄우기
        UIManager.Instance.ShowPopup<DialoguePopup>(CanvasType.System_Overlay);
        
        NextLine();
    }

    /// <summary>
    /// 다음 대사로 넘어갑니다.
    /// </summary>
    public void NextLine()
    {
        if (m_DialogueQueue.Count > 0)
        {
            m_CurrentLine = m_DialogueQueue.Dequeue();
            OnLineStarted?.Invoke(m_CurrentLine);
        }
        else
        {
            EndDialogue();
        }
    }

    private void EndDialogue()
    {
        m_CurrentLine = null;
        UIManager.Instance.ClosePopup<DialoguePopup>();
        OnDialogueEnded?.Invoke();
        CDLogger.Log("[Dialogue] 다이얼로그가 종료되었습니다.", CDLogType.UI);
    }
}
