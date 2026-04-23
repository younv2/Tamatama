/*
 * ClassGenWindowEditor v0.1
 * 
 * 기능
 *  - 내가 정한 폴더에 있는 json,csv파일의 클래스 데이터 파일 생성 자동화
 * 
 * Todo
 * 
 */
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace CD.Core
{
    public class ClassGenWindowEditor : EditorWindow
    {
        private class GenFileItem
        {
            public string FileName;
            public string FullPath;
            public string Ext;
            public bool IsSelected;
        }

        private List<GenFileItem> m_FileList = new List<GenFileItem>();
        private Vector2 m_ScrollPos;
        private bool m_SelectAll = true;

        // [메뉴 3] 클래스 생성 팝업 열기
        [MenuItem("CD/DataSync/Generate Class", false, 3)]
        public static void ShowWindow()
        {
            var window = GetWindow<ClassGenWindowEditor>("Class Generator");
            window.minSize = new Vector2(350, 400);
            window.RefreshFileList();
        }

        private void OnGUI()
        {
            if (GUI.skin == null) return;

            GUILayout.Label("로컬 데이터 파일 스캔", EditorStyles.boldLabel);

            DrawToolbar();
            EditorGUILayout.Space(5);
            DrawFileList();
            EditorGUILayout.Space(10);

            if (GUILayout.Button("선택한 파일로 클래스 생성", GUILayout.Height(40)))
            {
                GenerateClasses();
            }
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("새로고침 (Re-Scan)", GUILayout.Width(120)))
            {
                RefreshFileList();
            }
            GUILayout.FlexibleSpace();

            bool newAll = EditorGUILayout.ToggleLeft("Select All", m_SelectAll, GUILayout.Width(80));
            if (newAll != m_SelectAll)
            {
                m_SelectAll = newAll;
                foreach (var item in m_FileList) item.IsSelected = m_SelectAll;
            }
            EditorGUILayout.EndHorizontal();
        }

        private void DrawFileList()
        {
            m_ScrollPos = EditorGUILayout.BeginScrollView(m_ScrollPos, "box");

            if (m_FileList.Count == 0)
            {
                GUILayout.Label("데이터 폴더에 JSON/CSV 파일이 없습니다.\n먼저 [2. Sync Data]를 실행하세요.", EditorStyles.centeredGreyMiniLabel);
            }
            else
            {
                foreach (var item in m_FileList)
                {
                    EditorGUILayout.BeginHorizontal();
                    item.IsSelected = EditorGUILayout.ToggleLeft($" {item.FileName} ({item.Ext})", item.IsSelected);
                    EditorGUILayout.EndHorizontal();
                }
            }
            EditorGUILayout.EndScrollView();
        }

        // 폴더를 직접 뒤져서 파일 목록 갱신
        private void RefreshFileList()
        {
            m_FileList.Clear();
            var config = DataSyncerEditor.LoadConfig();

            if (config == null)
            {
                Debug.LogError("Config SO를 찾을 수 없습니다.");
                return;
            }

            // 프로젝트 루트 + Config의 SavePath
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string rootDataPath = Path.Combine(projectRoot, config.SavePath);

            if (!Directory.Exists(rootDataPath))
            {
                Debug.LogWarning($"데이터 폴더가 존재하지 않습니다: {rootDataPath}");
                return;
            }

            // 하위 폴더까지 재귀적으로 검색 (Language 폴더 등 포함)
            var files = Directory.GetFiles(rootDataPath, "*.*", SearchOption.AllDirectories)
                .Where(f => f.EndsWith(".json") || f.EndsWith(".csv"));

            foreach (var file in files)
            {
                string fileName = Path.GetFileNameWithoutExtension(file);
                string ext = Path.GetExtension(file).ToLower();

                // 메타 파일 제외
                if (ext == ".meta") continue;

                // Localization 분리 파일(_KR, _EN) 처리:
                // 만약 _KR, _EN이 있다면 _KR 파일 하나만 리스트에 띄워서 대표로 클래스를 생성하게 유도
                // (파일명이 "Localization_KR" 이면 클래스명은 "Localization"이 아니라 "Localization_KR"이 됨.
                //  보통은 "Localization" 클래스 하나만 필요하므로, 사용자가 선택하게 둠)

                m_FileList.Add(new GenFileItem
                {
                    FileName = fileName,
                    FullPath = file,
                    Ext = ext,
                    IsSelected = m_SelectAll
                });
            }
        }

        private void GenerateClasses()
        {
            // 스크립트 저장 경로 (Assets/Scripts/Data/Generated)
            string scriptPath = Path.Combine(Application.dataPath, "Scripts/Data/Generated");
            if (!Directory.Exists(scriptPath)) Directory.CreateDirectory(scriptPath);

            int count = 0;
            foreach (var item in m_FileList)
            {
                if (!item.IsSelected) continue;

                try
                {
                    string content = File.ReadAllText(item.FullPath);
                    Dictionary<string, string> fields = new Dictionary<string, string>();

                    if (item.Ext == ".json")
                        fields = DataSyncerEditor.ParseJsonToFields(content);
                    else
                        fields = DataSyncerEditor.ParseCsvToFields(content);

                    // 클래스 파일 생성 (Syncer의 static 함수 사용)
                    if (fields.Count > 0)
                    {
                        DataSyncerEditor.WriteClassFile(item.FileName, fields, scriptPath);
                        count++;
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"[{item.FileName}] 생성 실패: {e.Message}");
                }
            }

            if (count > 0)
            {
                AssetDatabase.Refresh();
                EditorUtility.DisplayDialog("완료", $"{count}개의 클래스가 생성되었습니다.\nScripts/Data/Generated", "확인");
            }
        }
    }
}
