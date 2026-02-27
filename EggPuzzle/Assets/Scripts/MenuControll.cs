using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuControll : MonoBehaviour
{

    [SerializeField] private GameObject MenuUI;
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

    private void TogglePause()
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
        // UIを表示
        MenuUI.SetActive(true);

        // ポーズ状態を更新
        isPaused = true;
    }

    private void ResumeGame()
    {
        // UIを非表示
        MenuUI.SetActive(false);

        // ポーズ状態を更新
        isPaused = false;
    }
}
