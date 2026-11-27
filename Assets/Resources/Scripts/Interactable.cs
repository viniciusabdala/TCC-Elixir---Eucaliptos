using UnityEngine;

[RequireComponent(typeof(Collider))]
public abstract class Interactable : MonoBehaviour
{
    [SerializeField] private Transform pontoDoPrompt;

    [Header("Disponibilidade por progresso")]
    [SerializeField] private int progressoMinimo = 0;
    [SerializeField] private int progressoMaximo = 9999;

    private PlayerInteractor interactorAtual;

    public Vector3 PosicaoDoPrompt =>
        pontoDoPrompt != null ? pontoDoPrompt.position : transform.position;

    protected PlayerInteractor Interactor => interactorAtual;

    public bool Disponivel =>
        ProgressoManager.Instance == null ||
        ProgressoManager.Instance.EstaNaFaixa(progressoMinimo, progressoMaximo);

    public abstract void Interagir();

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    protected virtual void OnEnable()
    {
        if (ProgressoManager.Instance != null)
        {
            ProgressoManager.Instance.OnProgressoMudou += AoProgressoMudar;
        }
    }

    protected virtual void OnDisable()
    {
        if (ProgressoManager.Instance != null)
        {
            ProgressoManager.Instance.OnProgressoMudou -= AoProgressoMudar;
        }

        if (interactorAtual != null)
        {
            interactorAtual.Remover(this);
            interactorAtual = null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out PlayerInteractor interactor))
        {
            interactorAtual = interactor;
            AtualizarRegistro();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out PlayerInteractor interactor))
        {
            interactor.Remover(this);
            interactorAtual = null;
        }
    }

    private void AoProgressoMudar(int novoValor)
    {
        AtualizarRegistro();
    }

    private void AtualizarRegistro()
    {
        if (interactorAtual == null) return;

        if (Disponivel)
        {
            interactorAtual.Registrar(this);
        }
        else
        {
            interactorAtual.Remover(this);
        }
    }
}