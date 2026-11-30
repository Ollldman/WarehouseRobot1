using UnityEngine;

public class ScreenMockupController : MonoBehaviour
{
    public GameObject mainMenuPanel, gamePanel, pausePanel, resultPanel, settingsPanel;
    private RectTransform safeContent;

    private void Start()
    {
        var safeAreaPanel = GetComponent<SafeAreaPanel>();
        if (safeAreaPanel != null)
        {
            safeContent = safeAreaPanel.Initialize((RectTransform)transform);
            
            // Переносим панели в SafeContent
            if (mainMenuPanel != null) mainMenuPanel.transform.SetParent(safeContent, false);
            if (gamePanel != null) gamePanel.transform.SetParent(safeContent, false);
            if (pausePanel != null) pausePanel.transform.SetParent(safeContent, false);
            if (resultPanel != null) resultPanel.transform.SetParent(safeContent, false);
            if (settingsPanel != null) settingsPanel.transform.SetParent(safeContent, false);
        }
    }

    public void ShowMainMenu() { SetOnly(mainMenuPanel); Time.timeScale = 0f; }
    public void ShowGame() { SetOnly(gamePanel); Time.timeScale = 1f; }
    public void ShowPause() { SetOnly(pausePanel); Time.timeScale = 0f; }
    public void ShowResult() { SetOnly(resultPanel); Time.timeScale = 0f; }
    public void ShowSettings() { SetOnly(settingsPanel); Time.timeScale = 0f; }

    private void SetOnly(GameObject selected)
    {
        foreach (GameObject panel in new[] { mainMenuPanel, gamePanel, pausePanel, resultPanel, settingsPanel })
            if (panel != null) panel.SetActive(panel == selected);
    }

    private void OnDestroy() { Time.timeScale = 1f; }
}