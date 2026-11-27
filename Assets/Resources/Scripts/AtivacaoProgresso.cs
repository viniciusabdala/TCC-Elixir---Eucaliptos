using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RegraDeAtivacao
{
    public string nome;
    public GameObject objeto;
    public int progressoMinimo = 0;
    public int progressoMaximo = 9999;
    public bool inverter;
}

public class AtivacaoProgresso : MonoBehaviour
{
    [SerializeField] private List<RegraDeAtivacao> regras = new List<RegraDeAtivacao>();

    private void OnEnable()
    {
        ProgressoManager manager = ProgressoManager.Instance;

        if (manager == null)
        {
            Debug.LogWarning("AtivacaoPorProgresso: nenhum ProgressoManager na cena.");
            return;
        }

        manager.OnProgressoMudou += Aplicar;
        Aplicar(manager.Valor);
    }

    private void OnDisable()
    {
        if (ProgressoManager.Instance != null)
        {
            ProgressoManager.Instance.OnProgressoMudou -= Aplicar;
        }
    }

    private void Aplicar(int valor)
    {
        foreach (RegraDeAtivacao regra in regras)
        {
            if (regra.objeto == null) continue;

            if (transform.IsChildOf(regra.objeto.transform))
            {
                Debug.LogWarning($"AtivacaoPorProgresso: a regra '{regra.nome}' desligaria este próprio script. Ignorada.");
                continue;
            }

            bool naFaixa = valor >= regra.progressoMinimo && valor <= regra.progressoMaximo;
            regra.objeto.SetActive(naFaixa != regra.inverter);
        }
    }
}