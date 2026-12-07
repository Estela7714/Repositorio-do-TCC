using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CorpoDuqueController : MonoBehaviour
{
    [Header("Painéis")]
    [SerializeField] private GameObject painelCloseUpDuque;
    [SerializeField] private GameObject painelFlashes;
    [SerializeField] private GameObject painelEnigmaFinal;

    [Header("Botões do Close-up")]
    [SerializeField] private Button btnQueimar;
    [SerializeField] private Button btnNaoQueimar;
    [Tooltip("Opcional: botão para fechar o close-up e voltar ao corredor caso ainda não tenha pego a vela")]
    [SerializeField] private Button btnFecharCloseUp;
    [SerializeField] private TextMeshProUGUI textoAviso;

    [Header("Verificação da Vela")]
    [Tooltip("Fica verdadeiro automaticamente ao pegar a vela no corredor")]
    public static bool PossuiVela = false;
    [SerializeField] private bool exigirVelaParaQueimar = true;
    [SerializeField] private string mensagemSemVela = "Você precisa de uma vela acesa para queimar o corpo.";

    [Header("Sequência de Imagens (Flashes)")]
    [SerializeField] private Image imagemFlashUI;
    [SerializeField] private Sprite[] imagensFlashes;
    [SerializeField] private float tempoPorFlash = 1.2f;

    // Guarda a escolha do jogador caso queira diferenciar algo no final
    public static bool QueimouCorpoDuque { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetarEstadoDuque()
    {
        PossuiVela = false;
        QueimouCorpoDuque = false;
    }

    private void Awake()
    {
        if (painelCloseUpDuque != null) painelCloseUpDuque.SetActive(false);
        if (painelFlashes != null) painelFlashes.SetActive(false);
        if (painelEnigmaFinal != null) painelEnigmaFinal.SetActive(false);

        if (btnQueimar != null) btnQueimar.onClick.AddListener(EscolherQueimar);
        if (btnNaoQueimar != null) btnNaoQueimar.onClick.AddListener(EscolherNaoQueimar);
        if (btnFecharCloseUp != null) btnFecharCloseUp.onClick.AddListener(FecharCloseUpDuque);
    }

    // Chame este método ao interagir com o corpo do duque na Câmara Secreta
    public void AbrirCloseUpDuque()
    {
        if (textoAviso != null)
            textoAviso.text = "";

        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null)
        {
            player.StopMovement();
            player.enabled = false;
        }

        if (painelCloseUpDuque != null)
        {
            painelCloseUpDuque.transform.SetAsLastSibling();
            painelCloseUpDuque.SetActive(true);
        }
    }

    // Permite fechar o painel para voltar ao corredor e pegar a vela
    public void FecharCloseUpDuque()
    {
        if (painelCloseUpDuque != null)
            painelCloseUpDuque.SetActive(false);

        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null)
            player.enabled = true;
    }

    private void EscolherQueimar()
    {
        if (exigirVelaParaQueimar && !PossuiVela)
        {
            if (textoAviso != null)
                textoAviso.text = mensagemSemVela;
            return;
        }

        QueimouCorpoDuque = true;
        StartCoroutine(SequenciaFlashesEEnigma());
    }

    private void EscolherNaoQueimar()
    {
        QueimouCorpoDuque = false;
        StartCoroutine(SequenciaFlashesEEnigma());
    }

    private IEnumerator SequenciaFlashesEEnigma()
    {
        if (painelCloseUpDuque != null)
            painelCloseUpDuque.SetActive(false);

        if (painelFlashes != null && imagensFlashes != null && imagensFlashes.Length > 0)
        {
            painelFlashes.transform.SetAsLastSibling();
            painelFlashes.SetActive(true);

            for (int i = 0; i < imagensFlashes.Length; i++)
            {
                if (imagemFlashUI != null)
                    imagemFlashUI.sprite = imagensFlashes[i];

                yield return new WaitForSecondsRealtime(tempoPorFlash);
            }

            painelFlashes.SetActive(false);
        }

        // Inicia o Enigma Final das 5 opções
        if (painelEnigmaFinal != null)
        {
            painelEnigmaFinal.transform.SetAsLastSibling();
            painelEnigmaFinal.SetActive(true);
        }
    }
}