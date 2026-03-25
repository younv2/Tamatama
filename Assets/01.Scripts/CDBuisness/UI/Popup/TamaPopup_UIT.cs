using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using CD.Core;
using CD.Core.UIToolkit;
using CD.Core.UGUI; // UIManager (uGUI) 사용을 위해 유지
using Cysharp.Threading.Tasks;

namespace CD.Buisness.UI.Popup
{
    /// <summary>
    /// UI Toolkit 기반의 보유 타마 목록 팝업
    /// </summary>
    public class TamaPopup_UIT : BasePopup_UIT
    {
        [SerializeField] private VisualTreeAsset m_ItemTemplate;

        private ScrollView m_ScrollView;
        private Button m_CloseBtn;

        protected override void Awake()
        {
            base.Awake();
            
            m_ScrollView = m_Root.Q<ScrollView>("scroll-view");
            m_CloseBtn = m_Root.Q<Button>("btn-close");

            if (m_CloseBtn != null) m_CloseBtn.clicked += OnClose;
        }

        protected override void OnShow()
        {
            RefreshListAsync().Forget();
        }

        private async UniTaskVoid RefreshListAsync()
        {
            await UniTask.WaitUntil(() => DataManager.Instance != null && DataManager.Instance.IsInit);

            m_ScrollView.Clear();

            var characters = DataManager.Instance.PlayerData.Characters;
            
            if (characters == null || characters.Count == 0)
            {
                CDLogger.Log("보유한 타마가 없습니다.", CDLogType.UI);
                return;
            }

            foreach (var charData in characters)
            {
                var item = m_ItemTemplate.Instantiate();
                var root = item.Q<VisualElement>(null, "tama-item");

                // 데이터 바인딩
                root.Q<Label>("label-name").text = $"Lv.{charData.Level} {charData.Name}";
                root.Q<Label>("label-grade").text = charData.OverallGrade.ToString();
                
                // 등급별 스타일 클래스 추가
                ApplyGradeStyle(root, charData.OverallGrade);

                // 클릭 이벤트 (상세 팝업 열기)
                root.RegisterCallback<ClickEvent>(evt => OnClickTama(charData));

                m_ScrollView.Add(item);
            }
            
            CDLogger.Log($"TamaPopup_UIT 리스트 갱신 완료: {characters.Count}개", CDLogType.UI);
        }

        private void ApplyGradeStyle(VisualElement _root, StatGrade _grade)
        {
            // 기존 클래스 제거 후 새 등급 클래스 추가
            _root.RemoveFromClassList("grade-sss");
            _root.RemoveFromClassList("grade-ss");
            _root.RemoveFromClassList("grade-s");
            _root.RemoveFromClassList("grade-a");
            _root.RemoveFromClassList("grade-b");

            string gradeClass = $"grade-{_grade.ToString().ToLower()}";
            _root.AddToClassList(gradeClass);
        }

        private void OnClickTama(CharacterData _data)
        {
            // 기존 uGUI 상세 팝업 호출 (하이브리드 활용)
            var popup = UIManager.Instance.ShowPopup<TamaDetailPopup>(CanvasType.HUD_Overlay);
            if (popup != null)
            {
                popup.SetData(_data);
            }
        }

        protected override void OnHide() { }

        public override void OnClose()
        {
            Hide();
        }
    }
}
