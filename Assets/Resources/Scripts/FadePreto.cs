using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadePreto : MonoBehaviour
{
    public static FadePreto Instance { get; private set; }

    [SerializeField] private PlayerController player;
    [SerializeField] private PlayerInteractor interactor;
    [SerializeField] private Image tela;
    [SerializeField] private float duracao = 1f;
    [SerializeField] private float tempoNoEscuro = 0.5f;

    private bool ocupado;

    private void Awake()
    {
        Instance = this;
        DefinirAlpha(0f);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Executar(Action noEscuro)
    {
        if (ocupado)
        {
            noEscuro?.Invoke();
            return;
        }

        StartCoroutine(Rotina(noEscuro));
    }

    private IEnumerator Rotina(Action noEscuro)
    {
        ocupado = true;
        player.podeMover = false;
        interactor.DefinirOcupado(true);

        yield return Fade(0f, 1f);

        noEscuro?.Invoke();
        yield return new WaitForSeconds(tempoNoEscuro);

        yield return Fade(1f, 0f);

        player.podeMover = true;
        interactor.DefinirOcupado(false);
        ocupado = false;
    }

    private IEnumerator Fade(float de, float para)
    {
        for (float t = 0f; t < duracao; t += Time.deltaTime)
        {
            DefinirAlpha(Mathf.Lerp(de, para, t / duracao));
            yield return null;
        }

        DefinirAlpha(para);
    }

    private void DefinirAlpha(float alpha)
    {
        Color cor = tela.color;
        cor.a = alpha;
        tela.color = cor;
    }
}