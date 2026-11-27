using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class CenaQuadrinhos : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private GameObject botao;
    [SerializeField] private string cenaDestino;

    private void Start()
    {
        botao.SetActive(false);
        videoPlayer.loopPointReached += AoTerminar;
        videoPlayer.Play();
    }

    private void OnDestroy()
    {
        videoPlayer.loopPointReached -= AoTerminar;
    }

    private void AoTerminar(VideoPlayer player)
    {
        botao.SetActive(true);
    }

    public void IrParaDestino()
    {
        SceneManager.LoadScene(cenaDestino);
    }
}