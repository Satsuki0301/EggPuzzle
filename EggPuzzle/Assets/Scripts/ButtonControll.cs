using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonControll : MonoBehaviour
{
    
    public void StartBtn()
    {
        SceneManager.LoadScene("StageSelectScene");
    }

    public void EndBtn()
    {
        Application.Quit();//ゲームプレイ終了
        UnityEditor.EditorApplication.isPlaying = false;//ゲームプレイ終了
    }

    public void TutorialBtn()
    {
        SceneManager.LoadScene("Tutorial Map");
    }

    public void Stage1Btn()
    {
        SceneManager.LoadScene("s");
    }

    public void restartBtn()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    }

    public void OperationGuideBtn()
    {
        SceneManager.LoadScene("OperationScene");

    }

    public void StartSceneBtn()
    {
        SceneManager.LoadScene("StartScene");

    }

    void Start()
    {
        
    }


    void Update()
    {
        
    }
}
