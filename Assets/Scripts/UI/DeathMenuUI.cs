using UnityEngine;
using UnityEngine.UI;

public class DeathMenuUI : MonoBehaviour
{
    [SerializeField] private Button restartButton;
    [SerializeField] private Button homeButton;

    private void Start()
    {

        if (restartButton != null) restartButton.onClick.AddListener(RestartQuestMode);
       // if (questModeButton != null) questModeButton.onClick.AddListener(StartQuestMode);
    }


    public void RestartQuestMode()
    {
        GameManager.Instance.ClearDeathCoroutine();
        // Unfreeze the game
        Time.timeScale = 1f;

        // Hide the entire menu overlay
        GameManager.Instance.CloseAllPages();

        UnityEngine.SceneManagement.SceneManager.LoadScene(
          UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
      );
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
