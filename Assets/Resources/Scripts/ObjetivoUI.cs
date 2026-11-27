using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[Serializable]
public class ObjetivoEntrada
{
    public int valor;
    [TextArea(1, 3)] public string texto;
}

public class ObjetivoUI : MonoBehaviour
{
    [SerializeField] private GameObject painel;
    [SerializeField] private TMP_Text textoObjetivo;
    [SerializeField] private string prefixo = "Objetivo atual: ";
    [SerializeField] private List<ObjetivoEntrada> objetivos = new List<ObjetivoEntrada>();

    private void OnEnable()
    {
        ProgressoManager manager = ProgressoManager.Instance;

        if (manager == null)
        {
            Debug.LogWarning("ObjetivoUI: nenhum ProgressoManager na cena.");
            painel.SetActive(false);
            return;
        }

        manager.OnProgressoMudou += Atualizar;
        Atualizar(manager.Valor);
    }

    private void OnDisable()
    {
        if (ProgressoManager.Instance != null)
        {
            ProgressoManager.Instance.OnProgressoMudou -= Atualizar;
        }
    }

    private void Atualizar(int valorAtual)
    {
        ObjetivoEntrada escolhido = null;

        foreach (ObjetivoEntrada entrada in objetivos)
        {
            if (entrada.valor <= valorAtual && (escolhido == null || entrada.valor >= escolhido.valor))
            {
                escolhido = entrada;
            }
        }

        bool temTexto = escolhido != null && !string.IsNullOrWhiteSpace(escolhido.texto);
        painel.SetActive(temTexto);

        if (temTexto)
        {
            textoObjetivo.text = prefixo + escolhido.texto;
        }
    }
}