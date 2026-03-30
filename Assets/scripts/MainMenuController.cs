using UnityEngine;
using UnityEngine.SceneManagement; // 必须引用这个命名空间，否则无法跳转场景

// 【重要！！！】脚本文件名必须叫：MainMenuController.cs
public class MainMenuController : MonoBehaviour
{
    // 开始游戏按钮：跳转到GameScene
    public void StartGame()
    {
        // 用场景名加载，更直观；也可以用索引：SceneManager.LoadScene(1)
        SceneManager.LoadScene("GameScene");
    }

    // 帮助按钮：暂时留空，你可以后续加弹窗功能
    public void Help()
    {
        Debug.Log("帮助按钮被点击了！"); // 编辑器里会显示这条日志
    }

    // 退出游戏按钮：关闭应用
    public void QuitGame()
    {
        // 编辑器里不会真的退出，打包成exe后才会生效
        Application.Quit();

        // 编辑器里模拟退出（可选，方便测试）
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}