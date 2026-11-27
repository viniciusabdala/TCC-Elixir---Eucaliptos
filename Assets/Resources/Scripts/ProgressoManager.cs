using System;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class ProgressoManager : MonoBehaviour
{
    public static ProgressoManager Instance { get; private set; }

    // Visível no Inspector. Em Play, editar este campo dispara o evento (útil pra testar).
    [SerializeField] private int valor = 0;

    private int valorNotificado;

    public int Valor => valor;
    public int Dia => valor / 10;
    public int Momento => valor % 10;

    public event Action<int> OnProgressoMudou;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Já existe um ProgressoManager na cena. Removendo este: " + gameObject.name);
            Destroy(this);
            return;
        }

        Instance = this;
        valorNotificado = valor;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void OnValidate()
    {
        if (!Application.isPlaying || Instance != this) return;

        if (valor != valorNotificado) Notificar();
    }

    // Avança só se o valor atual for exatamente "de". Retorna true se avançou.
    public bool Avancar(int de, int para)
    {
        if (valor != de) return false;

        if (para <= de)
            Debug.LogWarning($"Avanço de {de} para {para} não aumenta o progresso.");

        valor = para;
        Notificar();
        return true;
    }

    public bool EstaNaFaixa(int min, int max)
    {
        return valor >= min && valor <= max;
    }

    private void Notificar()
    {
        valorNotificado = valor;
        Debug.Log($"Progresso: {valor} (dia {Dia}, momento {Momento})");
        OnProgressoMudou?.Invoke(valor);
    }
}