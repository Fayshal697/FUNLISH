using UnityEngine;
using UnityEngine.SceneManagement; // ini SceneManager bawaan Unity

public class SceneLoader : MonoBehaviour
{
    public void LoadScene1()
    {
        SceneManager.LoadScene("Bab1_Caffee");
    }
    public void LoadScene2()
    {
        SceneManager.LoadScene("Bab2_Klinik");
    }
    public void LoadScene3()
    {
        SceneManager.LoadScene("Bab3_Peternakan");
    }
    public void LoadScene4()
    {
        SceneManager.LoadScene("Bab4_Distro");
    }
    public void LoadScene5()
    {
        SceneManager.LoadScene("Bab5_LabBiologi");
    }
    public void LoadScene6()
    {
        SceneManager.LoadScene("Bab6_Kamar");
    }

    public void FinalQuiz_Level1()
    {
        SceneManager.LoadScene("FinalQuiz_Level1");
    }
    public void FinalQuiz_Level2()
    {
        SceneManager.LoadScene("FinalQuiz_Level2");
    }
    public void FinalQuiz_Level3()
    {
        SceneManager.LoadScene("FinalQuiz_Level3");
    }
    public void FinalQuiz_Level4()
    {
        SceneManager.LoadScene("FinalQuiz_Level4");
    }
    public void FinalQuiz_Level5()
    {
        SceneManager.LoadScene("FinalQuiz_Level5");
    }
    public void FinalQuiz_Level6()
    {
        SceneManager.LoadScene("FinalQuiz_Level6");
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
