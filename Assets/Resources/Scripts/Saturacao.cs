using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class Saturacao : MonoBehaviour
{
    [SerializeField] private Volume volume;
    [SerializeField] private float[] saturacaoPorDia = { -10f, -5f, 0f, 5f, 10f };

    private ColorAdjustments ajuste;

    private void OnEnable()
    {
        if (volume == null || !volume.profile.TryGet(out ajuste))
        {
            Debug.LogWarning("Saturacao: falta o Volume ou o override Color Adjustments.");
            enabled = false;
            return;
        }

        ajuste.saturation.overrideState = true;

        ProgressoManager manager = ProgressoManager.Instance;

        if (manager == null)
        {
            Debug.LogWarning("Saturacao: nenhum ProgressoManager na cena.");
            return;
        }

        manager.OnProgressoMudou += AoProgressoMudar;
        Aplicar(manager.Valor);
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
        Aplicar(valor);
    }

    private void Aplicar(int valor)
    {
        if (saturacaoPorDia == null || saturacaoPorDia.Length == 0) return;

        int dia = Mathf.Clamp(valor / 10, 0, saturacaoPorDia.Length - 1);
        ajuste.saturation.value = saturacaoPorDia[dia];
    }
}