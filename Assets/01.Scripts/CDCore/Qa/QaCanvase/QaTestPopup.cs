using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CD.Core.UGUI
{
    public class QaTestPopup : MoveablePopup
    {
        [Header("Buttons")]
        [SerializeField] private Transform m_QaBtnParent;
        [SerializeField] private SimpleObjectPool<UI_QaButton> m_QaBtnObjectPool;
        [SerializeField] private UI_QaButton m_QaBtnPrefab;

        [Header("Input Field")]
        [SerializeField] private TextMeshProUGUI m_StringCommandHistoryTxt;
        [SerializeField] private TMP_InputField m_StringCommandInput;
        [SerializeField] private Button m_SubmitStringCommandBtn;
        [SerializeField] private Button m_HelpBtn;

        [Header("Toast Message")]
        [SerializeField] private TextMeshProUGUI m_ToastMessageTxt;

        [Header("FPS")]
        [SerializeField] private TMP_Text m_FpsText; // FPS를 표시할 UI 텍스트
        private float deltaTime = 0.0f;

        [Header("Resolution")]
        [SerializeField] private TMP_Text m_ResolutionTxt; // 해상도 표시할 UI 텍스트

        [Header("QaPopup")]
        [SerializeField] GameObject m_QaPopup;
        [SerializeField] Button m_QaPopupOpenBtn;
        [SerializeField] Button m_QaPopupCloseBtn;

        [SerializeField] Button m_BtnLogManager;

        private List<UI_QaButton> m_QAButtons = new List<UI_QaButton>();

        public GameObject LogManager { get; set; }

        public override void OnPopupInit()
        {
            base.OnPopupInit();

            m_SubmitStringCommandBtn.onClick.AddListener(OnClick_SubmitStringCommand);
            m_HelpBtn.onClick.AddListener(OnClick_Help);
            m_QaPopupOpenBtn.onClick.AddListener(OnClickToggleQA);
            m_QaPopupCloseBtn.onClick.AddListener(OnClickCloseQA);
            m_BtnLogManager.onClick.AddListener(OnClickToggleLogManager);

            m_StringCommandInput.onEndEdit.AddListener((string str) => { SubmitStringCommand(); });

            m_QaBtnObjectPool = new();
            m_QaBtnObjectPool.Init(m_QaBtnPrefab, m_QaBtnParent);

            QaManager.Instance.OnCommandUpdated -= OnCommandUpdated;
            QaManager.Instance.OnCommandUpdated += OnCommandUpdated;

            Setup(QaManager.Instance.GetButtonCommands());
        }
        private void OnCommandUpdated() => Setup(QaManager.Instance.GetButtonCommands());
        private void Update()
        {
            QaManager.Instance.CheckKeyCodeInput = !m_StringCommandInput.isFocused;
            if (m_StringCommandInput.isFocused == false && Input.GetKeyDown(KeyCode.Return))
            {
                m_StringCommandInput.ActivateInputField();
            }

            // fps
            deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
            float fps = 1.0f / deltaTime;
            m_FpsText.text = $"FPS: {Mathf.Round(fps)}"; // FPS 값을 반올림해서 표시
            m_ResolutionTxt.text = $"Resolution: {Screen.width} x {Screen.height}"; // 해상도 표시
        }

        public void Setup(List<ButtonCommand> commands)
        {
            for (int i = m_QAButtons.Count - 1; i >= 0; i--)
            {
                Destroy(m_QAButtons[i].gameObject);
            }
            m_QAButtons.Clear();

            for (int i = 0; i < commands.Count; i++)
            {
                UI_QaButton button = Instantiate(m_QaBtnPrefab, m_QaBtnParent);
                button.Setup(commands[i]);
                m_QAButtons.Add(button);
            }
        }

        public void WriteLog(string msg)
        {
            if (m_StringCommandHistoryTxt != null)
            {
                m_StringCommandHistoryTxt.text += (msg + "\n");
            }

            Debug.Log(msg);
        }

        private void SubmitStringCommand()
        {
            string command = m_StringCommandInput.text;
            if (command == string.Empty)
                return;

            m_StringCommandInput.text = "";
            WriteLog(command);

            QaManager.Instance.ExecuteStringCommand(command);
        }

        private void OnClick_SubmitStringCommand()
        {
            SubmitStringCommand();
        }

        private void OnClick_Help()
        {
            string log = QaManager.Instance.GetAllCommandsLog();
            WriteLog(log);
        }

        public void ShowToastMessage(string message)
        {
            m_ToastMessageTxt.text = message;
        }

        private void OnClickToggleQA()
        {
            m_QaPopup.gameObject.SetActive(!m_QaPopup.gameObject.activeInHierarchy);
        }

        private void OnClickCloseQA()
        {
            m_QaPopup.gameObject.SetActive(false);
        }

        private void OnClickToggleLogManager()
        {
            if(LogManager != null)
                LogManager.SetActive(!LogManager.activeInHierarchy);
        }
    }
}