using UnityEngine;
using UnityEngine.SceneManagement;

public class OpenSceneOnClick : MonoBehaviour
{
    // Nome exato da cena (confirme no Build Settings)
    [SerializeField] private string sceneName = "AR_Minotauro";

    // Método público para ligar ao botão via OnClick()
    public void OpenScene()
    {
        // Carrega a cena (troca total)
        SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    }
}
