using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [Header("Painel Sobre")]
    [SerializeField] private GameObject painelSobre;

    public void CarregarLevel01()
    {
        SceneManager.LoadScene("SCN_Level01");
    }

    public void CarregarMenu()
    {
        SceneManager.LoadScene("SCN_Menu");
    }

    public void AbrirSobre()
    {
        if (painelSobre != null)
        {
            painelSobre.SetActive(true);
        }
    }

    public void FecharSobre()
    {
        if (painelSobre != null)
        {
            painelSobre.SetActive(false);
        }
    }

    public void SairDoJogo()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}