using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[Serializable]
public class FotoEntrada
{
    public int valor;
    public Sprite foto;
}

public class FotoUI : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private PlayerInteractor interactor;
    [SerializeField] private GameObject painelFoto;
    [SerializeField] private Image imagemFoto;
    [SerializeField] private Image flash;
    [SerializeField] private List<FotoEntrada> fotos = new List<FotoEntrada>();
    [SerializeField] private float duracaoFlash = 0.3f;
    [SerializeField] private float tempoMinimoNaTela = 1f;

    private InputAction interactAction;
    private bool mostrando;

    private void Awake()
    {
        interactAction = InputSystem.actions.FindAction("Interact");
        painelFoto.SetActive(false);
        DefinirAlphaFlash(0f);
    }

    private void OnEnable()
    {
        if (ProgressoManager.Instance != null)
        {
            ProgressoManager.Instance.OnProgressoMudou += AoProgressoMudar;
        }
    }

    private void OnDisable()
    {
        if (ProgressoManager.Instance != null)
        {
            ProgressoManager.Instance.OnProgressoMudou -= AoProgressoMudar;
        }
    }

    private void AoProgressoMudar(int valor)
    {
        if (mostrando) return;

        foreach (FotoEntrada entrada in fotos)
        {
            if (entrada.valor != valor) continue;

            if (entrada.foto == null)
            {
                Debug.LogWarning($"FotoUI: a entrada {valor} não tem foto.");
                return;
            }

            StartCoroutine(MostrarFoto(entrada.foto));
            return;
        }
    }

    private IEnumerator MostrarFoto(Sprite foto)
    {
        mostrando = true;
        interactor.DefinirOcupado(true);
        player.podeMover = false;

        float metade = Mathf.Max(0.02f, duracaoFlash * 0.5f);

        for (float t = 0f; t < metade; t += Time.deltaTime)
        {
            DefinirAlphaFlash(t / metade);
            yield return null;
        }

        DefinirAlphaFlash(1f);
        imagemFoto.sprite = foto;
        painelFoto.SetActive(true);

        for (float t = 0f; t < metade; t += Time.deltaTime)
        {
            DefinirAlphaFlash(1f - t / metade);
            yield return null;
        }

        DefinirAlphaFlash(0f);

        yield return new WaitForSeconds(tempoMinimoNaTela);

        while (!interactAction.WasPressedThisFrame())
        {
            yield return null;
        }

        painelFoto.SetActive(false);
        yield return null;

        player.podeMover = true;
        interactor.DefinirOcupado(false);
        mostrando = false;
    }

    private void DefinirAlphaFlash(float alpha)
    {
        Color cor = flash.color;
        cor.a = alpha;
        flash.color = cor;
    }
}