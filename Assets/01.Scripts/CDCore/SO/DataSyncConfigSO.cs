/*
 DataSyncConfigSO v0.1

기능
    - 어떤 구글 스프레드 시트에서 데이터를 가져올건지에 대한 컨피그 데이터 
 Todo
    -
 
 */
using System;
using System.Collections.Generic;
using UnityEngine;

namespace CD.Core
{
    public enum ExportFormat { JSON, CSV }
    [Serializable]
    public class SheetInfo
    {
        [Header("Basic Settings")]
        public string FileName;
        public string SheetId;
        public List<string> TabName;
        public bool IsSplitFiles;

        [Header("Grouping Settings")]
        [Tooltip("비워두면 리스트, 채우면 해당 키로 그룹핑 (예: Category)")]
        public string GroupByColumn;
        [Tooltip("이중 딕셔너리가 필요할 때 내부 키 (예: Key)")]
        public string KeyColumn;

        [Header("Export Settings")]

        [Tooltip("체크 시 시트의 첫 두 컬럼을 1차원 딕셔너리(Key-Value) 형태로 저장합니다.")]
        public bool IsKeyValueFormat;

        [Tooltip("특정 컬럼만 별도 파일로 뽑고 싶을 때 입력 (예: KR, EN)")]
        public List<string> SplitExportColumns;

        [Tooltip("기본 경로 하위에 생성될 폴더명 (예: Language)")]
        public string SubFolder;
    }

    [CreateAssetMenu(fileName = "DataSyncConfig", menuName = "Config/DataSyncConfig")]
    public class DataSyncConfigSO : ScriptableObject
    {
        public ExportFormat ExportFormat;
        public string SavePath;
        public List<SheetInfo> SheetList = new List<SheetInfo>();
    }
}

