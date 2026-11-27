using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class AvancoProgresso
{
    public bool ativo;
    public int de;
    public int para;
    public string cenaAoAvancar;
    public bool comFade;

    public void Aplicar()
    {
        if (!ativo) return;

        if (ProgressoManager.Instance == null)
        {
            Debug.LogWarning("AvancoProgresso: nenhum ProgressoManager na cena.");
            return;
        }

        if (comFade && FadePreto.Instance != null && ProgressoManager.Instance.Valor == de)
        {
            FadePreto.Instance.Executar(Avancar);
        }
        else
        {
            Avancar();
        }
    }

    private void Avancar()
    {
        bool avancou = ProgressoManager.Instance.Avancar(de, para);

        if (avancou && !string.IsNullOrEmpty(cenaAoAvancar))
        {
            SceneManager.LoadScene(cenaAoAvancar);
        }
    }
}