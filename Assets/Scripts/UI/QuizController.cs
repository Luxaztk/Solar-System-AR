using System;
using UnityEngine;
using UnityEngine.UI;

namespace SolarSystemAR.UI
{
    public sealed class QuizController : MonoBehaviour
    {
        [Serializable]
        private sealed class QuizCollection { public QuizQuestion[] questions; }

        [Serializable]
        private sealed class QuizQuestion
        {
            public string prompt;
            public string[] options;
            public int correctIndex;
            public string explanation;
        }

        [SerializeField] private TextAsset quizData;
        [SerializeField] private Text questionText;
        [SerializeField] private Text feedbackText;
        [SerializeField] private Text counterText;
        [SerializeField] private Button[] optionButtons;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private Color optionColor = new(0.086f, 0.196f, 0.31f);
        [SerializeField] private Color correctColor = new(0.11f, 0.62f, 0.42f);
        [SerializeField] private Color wrongColor = new(0.75f, 0.24f, 0.2f);
        [SerializeField] private Color correctTextColor = new(0.45f, 0.9f, 0.68f);
        [SerializeField] private Color wrongTextColor = new(1f, 0.6f, 0.55f);

        private QuizQuestion[] questions;
        private int currentIndex;
        private int score;
        private bool answered;
        private bool completed;

        private void Awake()
        {
            for (var i = 0; i < optionButtons.Length; i++)
            {
                var optionIndex = i;
                optionButtons[i].onClick.AddListener(() => Choose(optionIndex));
            }

            if (nextButton != null) nextButton.onClick.AddListener(Next);
            if (closeButton != null) closeButton.onClick.AddListener(() => gameObject.SetActive(false));
        }

        private void OnEnable()
        {
            EnsureLoaded();
            if (completed)
            {
                RestartQuiz();
            }
            else
            {
                ShowCurrent();
            }
        }

        public void Choose(int optionIndex)
        {
            if (answered || questions.Length == 0)
            {
                return;
            }

            answered = true;
            var current = questions[currentIndex];
            var correct = optionIndex == current.correctIndex;
            if (correct) score++;

            for (var i = 0; i < optionButtons.Length; i++)
            {
                var image = (Image)optionButtons[i].targetGraphic;
                image.color = i == current.correctIndex ? correctColor
                    : i == optionIndex ? wrongColor
                    : optionColor * new Color(0.75f, 0.75f, 0.75f, 1f);
                optionButtons[i].interactable = false;
            }

            feedbackText.color = correct ? correctTextColor : wrongTextColor;
            feedbackText.text = (correct ? "Chính xác! " : "Chưa đúng. ") + current.explanation;
            UpdateCounter();
            var isLast = currentIndex == questions.Length - 1;
            completed = isLast;
            if (isLast)
            {
                feedbackText.text += BuildScaleReflection(score, questions.Length);
            }
            if (nextButton != null)
            {
                nextButton.GetComponentInChildren<Text>().text = isLast ? "LÀM LẠI TỪ ĐẦU" : "CÂU TIẾP THEO";
                nextButton.gameObject.SetActive(true);
            }
        }

        private void Next()
        {
            if (questions == null || questions.Length == 0)
            {
                return;
            }

            if (completed || currentIndex >= questions.Length - 1)
            {
                RestartQuiz();
                return;
            }

            currentIndex++;
            ShowCurrent();
        }

        /// <summary>Bắt đầu lại từ câu đầu, xóa điểm và toàn bộ trạng thái đáp án cũ.</summary>
        public void RestartQuiz()
        {
            EnsureLoaded();
            currentIndex = 0;
            score = 0;
            answered = false;
            completed = false;
            ShowCurrent();
        }

        /// <summary>Nội dung tổng kết buộc người học liên hệ điểm số với ý nghĩa của mô hình tỉ lệ.</summary>
        public static string BuildScaleReflection(int correctAnswers, int totalQuestions)
        {
            return $"\n\nHoàn thành: {correctAnswers}/{totalQuestions}. PHẢN TƯ VỀ TỈ LỆ: " +
                   "1 AU = 1 m cho bạn thấy gì về khoảng cách? Vì sao kích thước hành tinh phải được phóng đại?";
        }

        private void EnsureLoaded()
        {
            if (questions != null) return;
            questions = quizData != null
                ? JsonUtility.FromJson<QuizCollection>(quizData.text)?.questions ?? Array.Empty<QuizQuestion>()
                : Array.Empty<QuizQuestion>();
        }

        private void ShowCurrent()
        {
            answered = false;
            feedbackText.text = string.Empty;
            if (nextButton != null) nextButton.gameObject.SetActive(false);

            if (questions.Length == 0)
            {
                questionText.text = "Chưa có dữ liệu câu hỏi.";
                if (counterText != null) counterText.text = string.Empty;
                foreach (var button in optionButtons) button.gameObject.SetActive(false);
                return;
            }

            var current = questions[currentIndex];
            questionText.text = current.prompt;
            UpdateCounter();
            for (var i = 0; i < optionButtons.Length; i++)
            {
                var visible = i < current.options.Length;
                optionButtons[i].gameObject.SetActive(visible);
                if (!visible) continue;
                optionButtons[i].interactable = true;
                ((Image)optionButtons[i].targetGraphic).color = optionColor;
                optionButtons[i].GetComponentInChildren<Text>().text = current.options[i];
            }
        }

        private void UpdateCounter()
        {
            if (counterText != null)
            {
                counterText.text = $"Câu {currentIndex + 1}/{questions.Length}  ·  Đúng {score}";
            }
        }

#if UNITY_EDITOR
        public void Configure(TextAsset data, Text question, Text feedback, Text counter,
            Button[] buttons, Button next, Button close, Color option)
        {
            quizData = data;
            questionText = question;
            feedbackText = feedback;
            counterText = counter;
            optionButtons = buttons;
            nextButton = next;
            closeButton = close;
            optionColor = option;
        }

        /// <summary>Chỉ dùng khi chụp ảnh preview trong Editor.</summary>
        public void PreviewAnswer(int optionIndex)
        {
            questions = null;
            currentIndex = 0;
            score = 0;
            completed = false;
            EnsureLoaded();
            ShowCurrent();
            Choose(optionIndex);
        }
#endif
    }
}
