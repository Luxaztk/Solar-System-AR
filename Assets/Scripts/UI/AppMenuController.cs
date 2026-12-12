using UnityEngine;
using UnityEngine.UI;

namespace SolarSystemAR.UI
{
    public sealed class AppMenuController : MonoBehaviour
    {
        [SerializeField] private GameObject mainMenu;
        [SerializeField] private GameObject tutorialPanel;
        [SerializeField] private GameObject hudRoot;
        [SerializeField] private GameObject quizPanel;
        [SerializeField] private Button startButton;
        [SerializeField] private Button skipButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button quizButton;

        private void Awake()
        {
            startButton.onClick.AddListener(OpenTutorial);
            skipButton.onClick.AddListener(BeginExplore);
            continueButton.onClick.AddListener(BeginExplore);
            if (quizButton != null && quizPanel != null)
            {
                quizButton.onClick.AddListener(() => quizPanel.SetActive(true));
            }

            // HUD chỉ hiện khi người dùng đã rời menu/hướng dẫn.
            SetHudVisible(!mainMenu.activeSelf && !tutorialPanel.activeSelf);
        }

        private void OpenTutorial()
        {
            mainMenu.SetActive(false);
            tutorialPanel.SetActive(true);
        }

        private void BeginExplore()
        {
            mainMenu.SetActive(false);
            tutorialPanel.SetActive(false);
            SetHudVisible(true);
        }

        private void SetHudVisible(bool visible)
        {
            if (hudRoot != null)
            {
                hudRoot.SetActive(visible);
            }
        }

#if UNITY_EDITOR
        public void Configure(
            GameObject menu,
            GameObject tutorial,
            GameObject hud,
            GameObject quiz,
            Button start,
            Button skip,
            Button continueValue,
            Button quizOpen)
        {
            mainMenu = menu;
            tutorialPanel = tutorial;
            hudRoot = hud;
            quizPanel = quiz;
            startButton = start;
            skipButton = skip;
            continueButton = continueValue;
            quizButton = quizOpen;
        }
#endif
    }
}
