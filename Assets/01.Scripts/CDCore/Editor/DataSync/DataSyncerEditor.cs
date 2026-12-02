/*
 * DataSyncerEditor v0.1
 * * 기능
 * - 구글 스프레드 시트 데이터를 API로 가져와 로컬 파일로 동기화
 * - Localization 데이터 분리 저장 (SplitExportColumns)
 * - 데이터 구조 그룹핑 (Category -> Key)
 * - Key-Value 1차원 딕셔너리 포맷 지원 (IsKeyValueFormat)
 * * Todo
 * 
 */
using System.Collections.Generic;
using System.IO;
using System.Text;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace CD.Core
{
    public static class DataSyncerEditor
    {
        [MenuItem("CD/DataSync/Sync Data (GoogleDrive -> Local)", false, 2)]
        public static void ExecuteSync()
        {
            RunSyncProcess().Forget();
        }

        public static DataSyncConfigSO LoadConfig()
        {
            string[] guids = AssetDatabase.FindAssets("t:DataSyncConfigSO");
            if (guids.Length > 0)
                return AssetDatabase.LoadAssetAtPath<DataSyncConfigSO>(AssetDatabase.GUIDToAssetPath(guids[0]));
            return null;
        }

        private static async UniTaskVoid RunSyncProcess()
        {
            string apiKey = EditorPrefs.GetString("G_Sheets_API_Key", "");
            var config = LoadConfig();

            if (string.IsNullOrEmpty(apiKey) || config == null)
            {
                EditorUtility.DisplayDialog("Error", "설정 오류: [1. Open Settings]를 확인해주세요.", "OK");
                return;
            }

            EditorUtility.DisplayProgressBar("Data Sync", "구글 시트 동기화 중...", 0f);

            try
            {
                foreach (var info in config.SheetList)
                {
                    string ranges = string.Join("&ranges=", info.TabName);
                    string url = $"https://sheets.googleapis.com/v4/spreadsheets/{info.SheetId}/values:batchGet?ranges={ranges}&key={apiKey}";

                    using (UnityWebRequest www = UnityWebRequest.Get(url))
                    {
                        await www.SendWebRequest().ToUniTask();

                        if (www.result == UnityWebRequest.Result.Success)
                        {
                            var response = JsonConvert.DeserializeObject<BatchResponse>(www.downloadHandler.text);
                            if (response?.ValueRanges != null) ProcessData(response, info, config);
                        }
                        else
                        {
                            Debug.LogError($"Sync 실패 [{info.FileName}]: {www.error}");
                        }
                    }
                }
                AssetDatabase.Refresh();
                Debug.Log("<color=green>[Sync Success]</color> 동기화 완료");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"동기화 중 에러: {e.Message}");
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        private static void ProcessData(BatchResponse _data, SheetInfo _info, DataSyncConfigSO _config)
        {
            // 경로 설정 (SubFolder 지원)
            string targetPath = _config.SavePath;
            if (!string.IsNullOrEmpty(_info.SubFolder))
                targetPath = Path.Combine(_config.SavePath, _info.SubFolder);

            // A. 분리 저장 (Localization)
            if (_info.SplitExportColumns != null && _info.SplitExportColumns.Count > 0)
            {
                ProcessSplitColumns(_data, _info, targetPath);
                return;
            }

            // B. 일반 저장
            var mergedData = new Dictionary<string, object>();
            for (int i = 0; i < _data.ValueRanges.Count; i++)
            {
                var grid = _data.ValueRanges[i].Values;
                string tabName = _info.TabName[i];

                if (_config.ExportFormat == ExportFormat.CSV)
                {
                    string csv = ConvertToCSV(grid);
                    SaveToFile(_info.IsSplitFiles ? tabName : _info.FileName, csv, ".csv", targetPath);
                }
                else
                {
                    object finalData;

                    // ⭐ [NEW] SO에서 Key-Value 옵션이 켜져있다면 심플 딕셔너리로 변환
                    if (_info.IsKeyValueFormat)
                    {
                        finalData = ParseGridToKeyValueDictionary(grid);
                    }
                    else
                    {
                        var parsedList = ParseGridToDataList(grid);
                        finalData = ApplyGrouping(parsedList, _info);
                    }

                    if (_info.IsSplitFiles)
                    {
                        string json = JsonConvert.SerializeObject(finalData, Formatting.Indented);
                        SaveToFile(tabName, json, ".json", targetPath);
                    }
                    else
                    {
                        mergedData[tabName] = finalData;
                    }
                }
            }

            // 통합 JSON 저장
            if (_config.ExportFormat == ExportFormat.JSON && !_info.IsSplitFiles && mergedData.Count > 0)
            {
                string finalJson = JsonConvert.SerializeObject(mergedData, Formatting.Indented);
                SaveToFile(_info.FileName, finalJson, ".json", targetPath);
            }
        }

        // --- (Helper Methods: GenWindow에서도 사용됨) ---

        public static Dictionary<string, string> ParseJsonToFields(string _json)
        {
            var fields = new Dictionary<string, string>();
            try
            {
                var token = JToken.Parse(_json);
                var sample = FindFirstLeafObject(token);
                if (sample != null)
                {
                    foreach (var p in sample.Properties()) fields[p.Name] = InferType(p.Value.ToString());
                }
            }
            catch { }
            return fields;
        }

        public static Dictionary<string, string> ParseCsvToFields(string _csv)
        {
            var fields = new Dictionary<string, string>();
            var lines = _csv.Split('\n');
            if (lines.Length <= 2) return fields;
            var headers = lines[2].Split(',');
            var values = (lines.Length > 3) ? lines[3].Split(',') : new string[0];
            for (int i = 0; i < headers.Length; i++)
            {
                string k = headers[i].Replace("\"", "").Trim();
                if (string.IsNullOrEmpty(k)) continue;
                string v = (i < values.Length) ? values[i].Replace("\"", "").Trim() : "";
                fields[k] = InferType(v);
            }
            return fields;
        }

        public static void WriteClassFile(string _name, Dictionary<string, string> _fields, string _path)
        {
            if (_fields.Count == 0) return;
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("using System;");
            sb.AppendLine("using System.Collections.Generic;");
            sb.AppendLine();
            sb.AppendLine("[Serializable]");
            sb.AppendLine($"public class {_name}");
            sb.AppendLine("{");
            foreach (var kvp in _fields) sb.AppendLine($"    public {kvp.Value} {kvp.Key};");
            sb.AppendLine("}");
            File.WriteAllText(Path.Combine(_path, $"{_name}.cs"), sb.ToString(), Encoding.UTF8);
            Debug.Log($"<color=yellow>[Generated]</color> {_name}.cs");
        }

        // --- (Internal Helpers) ---

        private static void ProcessSplitColumns(BatchResponse _data, SheetInfo _info, string _targetPath)
        {
            var langContainers = new Dictionary<string, Dictionary<string, Dictionary<string, string>>>();
            foreach (string col in _info.SplitExportColumns) langContainers[col] = new Dictionary<string, Dictionary<string, string>>();

            foreach (var range in _data.ValueRanges)
            {
                var list = ParseGridToDataList(range.Values);
                foreach (var item in list)
                {
                    if (!item.ContainsKey(_info.GroupByColumn) || !item.ContainsKey(_info.KeyColumn)) continue;
                    string groupKey = item[_info.GroupByColumn].ToString();
                    string subKey = item[_info.KeyColumn].ToString();

                    foreach (string col in _info.SplitExportColumns)
                    {
                        if (item.ContainsKey(col) && langContainers.ContainsKey(col))
                        {
                            if (!langContainers[col].ContainsKey(groupKey)) langContainers[col][groupKey] = new Dictionary<string, string>();
                            langContainers[col][groupKey][subKey] = item[col].ToString();
                        }
                    }
                }
            }
            foreach (var kvp in langContainers)
            {
                if (kvp.Value.Count > 0) SaveToFile($"{_info.FileName}_{kvp.Key}", JsonConvert.SerializeObject(kvp.Value, Formatting.Indented), ".json", _targetPath);
            }
        }

        private static List<Dictionary<string, object>> ParseGridToDataList(List<List<string>> _grid)
        {
            var list = new List<Dictionary<string, object>>();
            if (_grid == null || _grid.Count <= 2) return list;
            List<string> headers = _grid[2];
            for (int i = 3; i < _grid.Count; i++)
            {
                List<string> row = _grid[i];
                if (row == null || row.Count == 0) continue;
                var dict = new Dictionary<string, object>();
                for (int j = 0; j < headers.Count; j++)
                {
                    if (string.IsNullOrEmpty(headers[j])) continue;
                    object val = (j < row.Count) ? GetTypedValue(row[j]) : "";
                    SetNestedValue(dict, headers[j], val);
                }
                list.Add(dict);
            }
            return list;
        }

        private static void SetNestedValue(Dictionary<string, object> _dict, string _path, object _value)
        {
            if (!_path.Contains("."))
            {
                _dict[_path] = _value;
                return;
            }

            string[] keys = _path.Split('.');
            Dictionary<string, object> current = _dict;

            for (int i = 0; i < keys.Length - 1; i++)
            {
                string key = keys[i];
                if (!current.ContainsKey(key))
                {
                    current[key] = new Dictionary<string, object>();
                }
                
                // 이미 존재한다면 해당 객체로 타고 들어감
                if (current[key] is Dictionary<string, object> nextDict)
                {
                    current = nextDict;
                }
                else
                {
                    // 만약 타입이 꼬인 경우(드문 케이스)를 대비해 덮어씌움
                    current[key] = new Dictionary<string, object>();
                    current = (Dictionary<string, object>)current[key];
                }
            }

            current[keys[keys.Length - 1]] = _value;
        }

        private static object ApplyGrouping(List<Dictionary<string, object>> _list, SheetInfo _info)
        {
            if (string.IsNullOrEmpty(_info.GroupByColumn)) return _list;
            var groupedDict = new Dictionary<string, object>();
            bool hasSubKey = !string.IsNullOrEmpty(_info.KeyColumn);
            foreach (var item in _list)
            {
                if (!item.ContainsKey(_info.GroupByColumn)) continue;
                string groupKey = item[_info.GroupByColumn].ToString();
                if (hasSubKey)
                {
                    if (!item.ContainsKey(_info.KeyColumn)) continue;
                    string subKey = item[_info.KeyColumn].ToString();
                    if (!groupedDict.ContainsKey(groupKey)) groupedDict[groupKey] = new Dictionary<string, object>();
                    var valData = new Dictionary<string, object>(item);
                    valData.Remove(_info.GroupByColumn); valData.Remove(_info.KeyColumn);
                    ((Dictionary<string, object>)groupedDict[groupKey])[subKey] = valData;
                }
                else
                {
                    if (!groupedDict.ContainsKey(groupKey)) groupedDict[groupKey] = new List<Dictionary<string, object>>();
                    ((List<Dictionary<string, object>>)groupedDict[groupKey]).Add(item);
                }
            }
            return groupedDict;
        }

        private static JObject FindFirstLeafObject(JToken _token)
        {
            if (_token.Type == JTokenType.Array && _token.HasValues) return FindFirstLeafObject(_token.First);
            if (_token.Type == JTokenType.Object)
            {
                var obj = _token as JObject;
                bool isLeaf = true;
                foreach (var p in obj.Properties())
                {
                    if (p.Value.Type == JTokenType.Object || p.Value.Type == JTokenType.Array)
                    {
                        isLeaf = false; return FindFirstLeafObject(p.Value);
                    }
                }
                if (isLeaf) return obj;
            }
            return null;
        }

        private static string ConvertToCSV(List<List<string>> _grid)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var row in _grid)
            {
                for (int i = 0; i < row.Count; i++)
                {
                    string cell = row[i];
                    if (cell.Contains(",") || cell.Contains("\"") || cell.Contains("\n")) cell = $"\"{cell.Replace("\"", "\"\"")}\"";
                    sb.Append(cell); if (i < row.Count - 1) sb.Append(",");
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }

        private static string InferType(string _val)
        {
            if (string.IsNullOrEmpty(_val)) return "string";
            if (_val.ToLower() == "true" || _val.ToLower() == "false") return "bool";
            if (int.TryParse(_val, out _)) return "int";
            if (long.TryParse(_val, out _)) return "long";
            // [수정] 콤마(,)가 포함된 문자열은 숫자로 자동 변환하지 않음 (Size: 2,2 등을 보존하기 위함)
            if (_val.Contains(",")) return "string";
            if (double.TryParse(_val.Replace("f", ""), out _)) return "double";
            return "string";
        }

        private static void SaveToFile(string _fileName, string _content, string _ext, string _targetPath)
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string saveDir = Path.Combine(projectRoot, _targetPath);
            if (!Directory.Exists(saveDir)) Directory.CreateDirectory(saveDir);
            File.WriteAllText(Path.Combine(saveDir, _fileName + _ext), _content, Encoding.UTF8);
            Debug.Log($"[Saved] {_fileName}{_ext}");
        }

        // ⭐ [NEW] Key-Value 시트를 직관적인 Dictionary로 파싱
        private static Dictionary<string, object> ParseGridToKeyValueDictionary(List<List<string>> _grid)
        {
            var dict = new Dictionary<string, object>();
            if (_grid == null || _grid.Count <= 2) return dict;

            // 데이터는 인덱스 3부터 시작 (기존 구조와 동일)
            for (int i = 3; i < _grid.Count; i++)
            {
                var row = _grid[i];
                if (row == null || row.Count == 0 || string.IsNullOrEmpty(row[0])) continue;

                string key = row[0];
                string strVal = (row.Count > 1) ? row[1] : "";

                // Value의 실제 타입(int, bool 등)을 추론하여 Object로 변환
                dict[key] = GetTypedValue(strVal);
            }
            return dict;
        }

        // ⭐ [NEW] 문자열 Value를 적절한 자료형으로 변환 (숫자, 불리언 타입 유지)
        private static object GetTypedValue(string _val)
        {
            if (string.IsNullOrEmpty(_val)) return "";

            // 0. 리스트 처리 (항목 구분자 "|" 가 있으면 객체 리스트로 간주)
            if (_val.Contains("|"))
            {
                string[] parts = _val.Split(new char[] { '|' }, System.StringSplitOptions.RemoveEmptyEntries);
                var list = new List<object>();
                foreach (var p in parts)
                {
                    list.Add(GetTypedValue(p.Trim()));
                }
                return list;
            }

            // 1. 딕셔너리 처리 (Key&:&Value 형태가 포함된 경우)
            if (_val.Contains("&:&"))
            {
                var dict = new Dictionary<string, object>();
                // 항목 구분자 "&&"로 먼저 분리
                string[] pairs = _val.Split(new string[] { "&&" }, System.StringSplitOptions.RemoveEmptyEntries);
                
                foreach (var pair in pairs)
                {
                    // [수정] 첫 번째 &:& 만 분리하여 값 내부의 특수문자 보존
                    int sepIdx = pair.IndexOf("&:&");
                    if (sepIdx != -1)
                    {
                        string k = pair.Substring(0, sepIdx).Trim();
                        string v = pair.Substring(sepIdx + 3).Trim();
                        dict[k] = GetTypedValue(v); 
                    }
                }
                return dict;
            }

            // [추가] 1.5 심플 딕셔너리 처리 (Key:Value, Key2:Value2 형태)
            // &:& 가 없는 경우에만 실행하며, 콜론(:)이 있어야 함. 
            // 2,2 같은 좌표 정보(콤마만 있음)는 무시하기 위해 조건 추가.
            if (_val.Contains(":"))
            {
                string[] pairs = _val.Split(new char[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries);
                var simpleDict = new Dictionary<string, object>();
                bool hasValidPair = false;

                foreach (var p in pairs)
                {
                    if (p.Contains(":"))
                    {
                        string[] kv = p.Split(new char[] { ':' }, 2);
                        if (kv.Length == 2)
                        {
                            simpleDict[kv[0].Trim()] = GetTypedValue(kv[1].Trim());
                            hasValidPair = true;
                        }
                    }
                }

                if (hasValidPair) return simpleDict;
            }

            // 2. 리스트 처리 (항목 구분자 "&&"만 있는 경우)
            if (_val.Contains("&&"))
            {
                string[] parts = _val.Split(new string[] { "&&" }, System.StringSplitOptions.RemoveEmptyEntries);
                var list = new List<object>();
                foreach (var p in parts)
                {
                    list.Add(GetTypedValue(p.Trim()));
                }
                return list;
            }

            // 3. 단일 값 처리 (타입 추론)
            string type = InferType(_val);
            if (type == "int" && int.TryParse(_val, out int i)) return i;
            if (type == "long" && long.TryParse(_val, out long l)) return l;
            if (type == "double" && double.TryParse(_val.Replace("f", ""), out double d)) return d;
            if (type == "bool" && bool.TryParse(_val, out bool b)) return b;
            return _val;
        }

        [System.Serializable] public class BatchResponse { public List<ValueRange> ValueRanges; }
        [System.Serializable] public class ValueRange { public List<List<string>> Values; }
    }
}