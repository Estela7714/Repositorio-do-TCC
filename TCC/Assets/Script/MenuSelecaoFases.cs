using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuSelecaoFases : MonoBehaviour
{
    [Header("Painel de Seleção de Fases")]
    [SerializeField] private GameObject painelFases;

    [Header("Nomes das Cenas")]
    [SerializeField] private string nomeCenaMansao = "gameplay";
    [SerializeField] private string nomeCenaRatos = "gameplay2";

    [Header("Controle de Bloqueio (Fase 2)")]
    [SerializeField] private bool faseRatosBloqueada = true;
    [SerializeField] private TextMeshProUGUI textoAvisoEmBreve;
    [SerializeField] private string mensagemBloqueada = "Em breve!";
    [SerializeField] private float tempoMensagem = 2.5f;

    private Coroutine coroutineAviso;

    private void Start()
    {
        if (painelFases != null)
            painelFases.SetActive(false);

        if (textoAvisoEmBreve != null)
            textoAvisoEmBreve.gameObject.SetActive(false);
    }

    // Ligue no botão PLAY
    public void AbrirPainelFases()
    {
        if (painelFases != null)
        {
            painelFases.transform.SetAsLastSibling();
            painelFases.SetActive(true);
        }
    }

    // Ligue no botão FECHAR (X) do painel de fases
    public void FecharPainelFases()
    {
        if (painelFases != null)
            painelFases.SetActive(false);
    }

    // Ligue no botão FASE DA MANSÃO
    public void JogarFaseMansao()
    {
        if (painelFases != null)
            painelFases.SetActive(false);

        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeCenaMansao);
    }

    // Ligue no botão FASE DOS RATOS
    public void JogarFaseRatos()
    {
        if (faseRatosBloqueada)
        {
            MostrarAvisoEmBreve();
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeCenaRatos);
    }

    private void MostrarAvisoEmBreve()
    {
        if (textoAvisoEmBreve == null) return;

        if (coroutineAviso != null)
            StopCoroutine(coroutineAviso);

        coroutineAviso = StartCoroutine(RotinaAviso());
    }

    private IEnumerator RotinaAviso()
    {
        textoAvisoEmBreve.text = mensagemBloqueada;
        textoAvisoEmBreve.gameObject.SetActive(true);

        yield return new WaitForSecondsRealtime(tempoMensagem);

        textoAvisoEmBreve.gameObject.SetActive(false);
    }
}