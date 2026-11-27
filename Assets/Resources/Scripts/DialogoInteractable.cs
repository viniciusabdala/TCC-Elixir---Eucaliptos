using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class VariacaoDialogo
{
    public int progressoMinimo = 0;
    public int progressoMaximo = 9999;
    public TextAsset arquivo;
    public AvancoProgresso avancoAoTerminar;
}

public class DialogoInteractable : Interactable
{
    [Header("Variações por progresso (vale a primeira que combinar)")]
    [SerializeField] private List<VariacaoDialogo> variacoes = new List<VariacaoDialogo>();

    [Header("Padrão (usado se nenhuma variação combinar)")]
    [SerializeField] private TextAsset arquivoDialogo;
    [SerializeField] private AvancoProgresso avancoAoTerminar;

    private DialogueManager manager;

    private void Awake()
    {
        manager = FindFirstObjectByType<DialogueManager>();
    }

    public override void Interagir()
    {
        TextAsset arquivo = arquivoDialogo;
        AvancoProgresso avanco = avancoAoTerminar;

        ProgressoManager progresso = ProgressoManager.Instance;

        if (progresso != null)
        {
            foreach (VariacaoDialogo variacao in variacoes)
            {
                if (variacao.arquivo != null &&
                    progresso.EstaNaFaixa(variacao.progressoMinimo, variacao.progressoMaximo))
                {
                    arquivo = variacao.arquivo;
                    avanco = variacao.avancoAoTerminar;
                    break;
                }
            }
        }

        if (arquivo == null)
        {
            Debug.LogWarning("Nenhum diálogo disponível para o progresso atual: " + gameObject.name);
            return;
        }

        if (manager == null)
        {
            Debug.LogWarning("Nenhum DialogueManager na cena.");
            return;
        }

        manager.Iniciar(arquivo, Interactor, avanco.Aplicar);
    }
}