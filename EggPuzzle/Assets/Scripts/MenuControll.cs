using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuControll : MonoBehaviour
{

    [SerializeField] private GameObject MenuUI;
    [SerializeField] private Button restartBtn;
    [SerializeField] private Button endBtn;


    private bool isPaused = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MenuUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        // ESCキーでポーズ切り替え
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    private void PauseGame()
    {
        // ゲーム時間を停止
        //Time.timeScale = 0f;

        // UIを表示
        MenuUI.SetActive(true);

        // ポーズ状態を更新
        isPaused = true;
    }

    public void ResumeGame()
    {
        // ゲーム時間を通常に戻す
        //Time.timeScale = 1f;

        // UIを非表示
        MenuUI.SetActive(false);

        // ポーズ状態を更新
        isPaused = false;
    }

    public void RestartGame()
    {
        // ポーズ状態を更新
        isPaused = false;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    }
}
