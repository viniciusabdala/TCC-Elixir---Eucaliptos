using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuPausa : MonoBehaviour
{
    [SerializeField] private GameObject painelPausa;
    [SerializeField] private PlayerController player;
    [SerializeField] private PlayerInteractor interactor;
    [SerializeField] private string cenaMenu = "Menu";

    private bool pausado;

    private void Start()
    {
        painelPausa.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (pausado)
        {
            Continuar();
        }
        else if (!interactor.Ocupado)
        {
            Pausar();
        }
    }

    private void Pausar()
    {
        pausado = true;
        painelPausa.SetActive(true);
        player.podeMover = false;
        interactor.DefinirOcupado(true);
        AudioListener.pause = true;
        Time.timeScale = 0f;
    }

    public void Continuar()
    {
        pausado = false;
        painelPausa.SetActive(false);
        player.podeMover = true;
        interactor.DefinirOcupado(false);
        AudioListener.pause = false;
        Time.timeScale = 1f;
    }

    public void IrParaMenu()
    {
        AudioListener.pause = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(cenaMenu);
    }
}