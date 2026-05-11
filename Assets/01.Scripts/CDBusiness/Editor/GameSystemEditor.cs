using UnityEditor;
using UnityEngine;
using CD.Core;
using System.IO;

[CustomEditor(typeof(GameSystem))]
public class GameSystemEditor : Editor
{
    public override void OnInspectorGUI()
    {
        if (GUI.skin == null || EditorStyles.boldLabel == null) return;

        base.OnInspectorGUI();

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("[Debug Tools]", EditorStyles.boldLabel);
        
        // 세이브 폴더 열기 버튼
        if (GUILayout.Button("로컬 폴더 열기", GUILayout.Height(30)))
        {
            OpenSaveFolder();
        }

        EditorGUILayout.Space(5);
        EditorGUILayout.LabelField("[Data Sync]", EditorStyles.boldLabel);

        // 최신 데이터 동기화 버튼
        if (GUILayout.Button("🔄 최신 데이터로 동기화", GUILayout.Height(30)))
        {
            DataSyncerEditor.ExecuteSync();
        }

        // 데이터 동기화 설정 버튼
        if (GUILayout.Button("⚙️ 데이터 동기화 설정", GUILayout.Height(30)))
        {
            ShowDataSyncConfig();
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
        CDLogger.Log($"[GameSystemEditor] 세이브 폴더를 엽니다: {path}", CDLogType.System);
    }

    private void ShowDataSyncConfig()
    {
        string assetPath = "Assets/02.Resources/BuiltIn/CustomSettings/DataSyncConfig.asset";
        Object configAsset = AssetDatabase.LoadAssetAtPath<Object>(assetPath);

        if (configAsset != null)
        {
            Selection.activeObject = configAsset;
            EditorGUIUtility.PingObject(configAsset);
            CDLogger.Log($"[GameSystemEditor] 데이터 동기화 설정을 표시합니다: {assetPath}", CDLogType.System);
        }
        else
        {
            CDLogger.LogError($"[GameSystemEditor] 설정을 찾을 수 없습니다: {assetPath}", CDLogType.System);
        }
    }
}
