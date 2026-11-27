using System;
using UnityEngine;

[Serializable]
public class ModeloDeLocomocao
{
    public string nome;
    public GameObject modelo;
    public bool inclinaNoTerreno;
    public Transform rodaDianteira;
    public Transform rodaTraseira;

    [NonSerialized] public Vector3 localDianteira;
    [NonSerialized] public Vector3 localTraseira;
}

public class VisualPlayer : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [Header("Um por modo de locomoção (índice = modoLocomocao)")]
    [SerializeField] private ModeloDeLocomocao[] modelos;

    [Header("Inclinação")]
    [SerializeField] private LayerMask camadasDoChao;
    [SerializeField] private float alturaDoRaio = 1f;
    [SerializeField] private float alcanceDoRaio = 3f;
    [SerializeField] private float anguloMaximo = 35f;
    [SerializeField] private float suavizacao = 10f;

    private Vector3 posicaoLocalBase;
    private ModeloDeLocomocao ativo;
    private int modoAtual = -1;
    private float anguloAtual;

    private void Start()
    {
        posicaoLocalBase = transform.localPosition;

        foreach (ModeloDeLocomocao m in modelos)
        {
            if (m.inclinaNoTerreno && m.rodaDianteira != null && m.rodaTraseira != null)
            {
                m.localDianteira = transform.InverseTransformPoint(m.rodaDianteira.position);
                m.localTraseira = transform.InverseTransformPoint(m.rodaTraseira.position);
            }
        }

        AplicarModelo(player.modoLocomocao);
    }

    private void LateUpdate()
    {
        if (player.modoLocomocao != modoAtual)
        {
            AplicarModelo(player.modoLocomocao);
        }

        Inclinar();
    }

    private void AplicarModelo(int modo)
    {
        modoAtual = modo;

        if (modelos == null || modo < 0 || modo >= modelos.Length || modelos[modo].modelo == null)
        {
            Debug.LogWarning($"VisualDoPlayer: nenhum modelo configurado para o modo {modo}.");
            return;
        }

        ativo = modelos[modo];

        foreach (ModeloDeLocomocao m in modelos)
        {
            if (m.modelo != null) m.modelo.SetActive(m == ativo);
        }

        anguloAtual = 0f;
    }

    private bool PodeInclinar()
    {
        return ativo != null && ativo.inclinaNoTerreno
            && ativo.rodaDianteira != null && ativo.rodaTraseira != null;
    }

    private void Inclinar()
    {
        float alvo = 0f;
        Vector3 meio = Vector3.zero;

        if (PodeInclinar())
        {
            meio = (ativo.localDianteira + ativo.localTraseira) * 0.5f;

            Transform raiz = transform.parent;
            Vector3 pontoFrente = raiz.TransformPoint(posicaoLocalBase + ativo.localDianteira);
            Vector3 pontoTras = raiz.TransformPoint(posicaoLocalBase + ativo.localTraseira);
            float distancia = ativo.localDianteira.z - ativo.localTraseira.z;

            bool acertouFrente = Physics.Raycast(pontoFrente + Vector3.up * alturaDoRaio, Vector3.down,
                out RaycastHit hitFrente, alcanceDoRaio, camadasDoChao, QueryTriggerInteraction.Ignore);
            bool acertouTras = Physics.Raycast(pontoTras + Vector3.up * alturaDoRaio, Vector3.down,
                out RaycastHit hitTras, alcanceDoRaio, camadasDoChao, QueryTriggerInteraction.Ignore);

            if (acertouFrente && acertouTras && distancia > 0.01f)
            {
                float diferencaDeAltura = hitFrente.point.y - hitTras.point.y;
                alvo = -Mathf.Atan2(diferencaDeAltura, distancia) * Mathf.Rad2Deg;
                alvo = Mathf.Clamp(alvo, -anguloMaximo, anguloMaximo);
            }
        }

        anguloAtual = Mathf.Lerp(anguloAtual, alvo, 1f - Mathf.Exp(-suavizacao * Time.deltaTime));

        Quaternion rotacao = Quaternion.Euler(anguloAtual, 0f, 0f);
        transform.localRotation = rotacao;
        transform.localPosition = posicaoLocalBase + meio - rotacao * meio;
    }
}