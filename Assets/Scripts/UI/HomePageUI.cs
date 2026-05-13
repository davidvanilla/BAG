using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HomePageUI : MonoBehaviour
{
    [SerializeField] private Button storyButton;
    [SerializeField] private Button questModeButton;

    private void Start()
    {
        
        if (storyButton != null) storyButton.onClick.AddListener(OnStartGame);
        if(questModeButton != null) questModeButton.onClick.AddListener(StartQuestMode);
    }

    private void OnStartGame()
    {
        GameManager.Instance.CloseAllPages();
        SceneManager.LoadScene("QuestMode");
    }

    public void StartQuestMode()
    {
        // Unfreeze the game
        Time.timeScale = 1f;

        // Hide the entire menu overlay


        GameManager.Instance.LoadSceneWithLoading("QuestMode");
        
    }


}
