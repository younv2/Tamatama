/*
 * DataSettingsWindowEditor v0.1
 * 
 * 기능
 *  - API Key 세팅(로컬에 저장되므로 해킹 위험 없음)
 * 
 * Todo
 *  - 
 */

using UnityEditor;
using UnityEngine;

namespace CD.Core
{
    public class DataSettingsWindowEditor : EditorWindow
    {
        private string m_ApiKey = "";

        [MenuItem("CD/DataSync/Setting", false, 1)]
        public static void ShowWindow()
        {
            var window = GetWindow<DataSettingsWindowEditor>("Settings");
            window.minSize = new Vector2(300, 80); // 창 크기도 작게
        }

        private void OnEnable()
        {
            m_ApiKey = EditorPrefs.GetString("G_Sheets_API_Key", "");
        }

        private void OnGUI()
        {
            if (GUI.skin == null) return;

            GUILayout.Label("구글 API 설정", EditorStyles.boldLabel);
            EditorGUILayout.Space(5);

            // API Key 입력 필드
            string newKey = EditorGUILayout.TextField("API Key", m_ApiKey);

            // 값이 바뀌면 즉시 저장 (Auto Save)
            if (newKey != m_ApiKey)
            {
                m_ApiKey = newKey;
                EditorPrefs.SetString("G_Sheets_API_Key", m_ApiKey);
                // 별도 저장 버튼 없이 변경 즉시 반영됨
            }

            EditorGUILayout.Space(5);
            EditorGUILayout.HelpBox("입력된 키는 이 PC의 레지스트리(EditorPrefs)에 저장됩니다.", MessageType.Info);
        }
    }
}
