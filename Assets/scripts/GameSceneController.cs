using UnityEngine;
using UnityEngine.SceneManagement; // 同样需要引用这个命名空间

// 【重要！！！】脚本文件名必须叫：GameSceneController.cs
public class GameSceneController : MonoBehaviour
{
    // 返回主菜单按钮：跳转到MainMenu
    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}