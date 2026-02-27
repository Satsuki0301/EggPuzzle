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
    }

    public void TutorialBtn()
    {
        SceneManager.LoadScene("Tutorial Map");
    }

    public void RestartBtn()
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

    public void Scene1()
    {
        Scene(1);
    }
    public void Scene2()
    {
        Scene(2);
    }
    public void Scene3()
    {
        Scene(3);
    }
    public void Scene4()
    {
        Scene(4);
    }
    public void Scene5()
    {
        Scene(5);
    }
    public void Scene6()
    {
        Scene(6);
    }

    private void Scene(int s)
    {
        Debug.Log("Stage" + s.ToString());
        SceneManager.LoadScene("Stage" + s.ToString());
        
    }

    void Start()
    {
    }


    void Update()
    {
        
    }
}
