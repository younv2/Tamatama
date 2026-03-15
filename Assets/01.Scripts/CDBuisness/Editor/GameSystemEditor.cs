using UnityEditor;
using UnityEngine;
using CD.Core;
using System.IO;

[CustomEditor(typeof(GameSystem))]
public class GameSystemEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("[Debug Tools]", EditorStyles.boldLabel);
        
        // 세이브 폴더 열기 버튼
        if (GUILayout.Button("로컬 폴더 열기", GUILayout.Height(30)))
        {
            OpenSaveFolder();
        }
    }

    private void OpenSaveFolder()
    {
        string path = Application.persistentDataPath;
        
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }

        // 폴더 열기 (OS에 맞는 탐색기 실행)
        EditorUtility.RevealInFinder(path);
        Debug.Log($"[GameSystemEditor] 세이브 폴더를 엽니다: {path}");
    }
}
