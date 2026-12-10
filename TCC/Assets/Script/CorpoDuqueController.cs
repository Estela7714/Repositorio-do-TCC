using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class CorpoDuqueController : MonoBehaviour
{
    [Header("Painéis")]
    [SerializeField] private GameObject painelCloseUpDuque;
    [SerializeField] private GameObject painelFlashes;
    [SerializeField] private GameObject painelEnigmaFinal;
    [SerializeField] private GameObject painelVitoria;

    [Header("Botões do Close-up")]
    [SerializeField] private Button btnQueimar;
    [SerializeField] private Button btnNaoQueimar;
    [Tooltip("Opcional: botão para fechar o close-up e voltar ao corredor caso ainda não tenha pego a vela")]
    [SerializeField] private Button btnFecharCloseUp;

    [Header("Verificação da Vela no Inventário")]
    [SerializeField] private bool exigirVelaParaQueimar = true;
    [Tooltip("Digite exatamente o mesmo itemID configurado no ScriptableObject (ItemData) da Vela")]
    [SerializeField] private string idItemVela = "vela";
    [Tooltip("Opcional: arraste o ItemData da Vela aqui se quiser que ela seja removida do inventário ao queimar")]
    [SerializeField] private ItemData itemDataVela;
    [SerializeField] private string mensagemSemVela = "Você precisa de uma vela acesa para queimar o corpo.";

    [Header("Sequência de Imagens (Flashes)")]
    [SerializeField] private Image imagemFlashUI;
    [SerializeField] private Sprite[] imagensFlashes;
    [SerializeField] private float tempoPorFlash = 1.2f;

    [Header("Livro do Altar e Vitória")]
    [SerializeField] private string mensagemLivroBloqueado = "Um livro antigo repousa sobre o altar. Ainda não é hora de tocá-lo.";
    [SerializeField] private float tempoParaVoltarCena0 = 4f;
    [SerializeField] private UnityEvent aoConcluirEnigma;

    public static bool QueimouCorpoDuque { get; private set; }
    public static bool EnigmaVencido { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetarEstadoDuque()
    {
        QueimouCorpoDuque = false;
        EnigmaVencido = false;
    }

    private void Awake()
    {
        if (painelCloseUpDuque != null) painelCloseUpDuque.SetActive(false);
        if (painelFlashes != null) painelFlashes.SetActive(false);
        if (painelEnigmaFinal != null) painelEnigmaFinal.SetActive(false);
        if (painelVitoria != null) painelVitoria.SetActive(false);

        if (btnQueimar != null) btnQueimar.onClick.AddListener(EscolherQueimar);
        if (btnNaoQueimar != null) btnNaoQueimar.onClick.AddListener(EscolherNaoQueimar);
        if (btnFecharCloseUp != null) btnFecharCloseUp.onClick.AddListener(FecharCloseUpDuque);
    }

    // Chame este método ao interagir com o corpo do duque na Câmara Secreta
    public void AbrirCloseUpDuque()
    {
        if (InventarioUI.Instance != null && InventarioUI.Aberto)
            InventarioUI.Instance.FecharInventario();

        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null)
        {
            player.StopMovement();
            player.enabled = false;
        }

        if (painelCloseUpDuque != null)
            painelCloseUpDuque.SetActive(true);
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
        if (exigirVelaParaQueimar && !TemVelaNoInventario())
        {
            MensagemUI.Mostrar(mensagemSemVela);
            return;
        }

        if (Inventory.Instance != null && itemDataVela != null)
            Inventory.Instance.Remover(itemDataVela);

        QueimouCorpoDuque = true;
        StartCoroutine(SequenciaFlashesEEnigma());
    }

    private bool TemVelaNoInventario()
    {
        if (Inventory.Instance == null) return false;

        if (itemDataVela != null && !string.IsNullOrWhiteSpace(itemDataVela.itemID))
            return Inventory.Instance.Possui(itemDataVela.itemID);

        return Inventory.Instance.Possui(idItemVela);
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

    // Chame este método quando o jogador VENCER o Enigma Final
    public void VencerEnigmaFinal()
    {
        EnigmaVencido = true;

        if (painelEnigmaFinal != null)
            painelEnigmaFinal.SetActive(false);

        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null)
            player.enabled = true;

        aoConcluirEnigma?.Invoke();
    }

    // Ligue este método no Ao Interagir () do Obj_AltarLivro
    public void InteragirComLivroAltar()
    {
        if (!EnigmaVencido)
        {
            if (!string.IsNullOrWhiteSpace(mensagemLivroBloqueado))
                MensagemUI.Mostrar(mensagemLivroBloqueado);
            return;
        }

        StartCoroutine(SequenciaVitoria());
    }

    private IEnumerator SequenciaVitoria()
    {
        if (InventarioUI.Instance != null && InventarioUI.Aberto)
            InventarioUI.Instance.FecharInventario();

        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null)
        {
            player.StopMovement();
            player.enabled = false;
        }

        if (painelVitoria != null)
        {
            painelVitoria.transform.SetAsLastSibling();
            painelVitoria.SetActive(true);
        }

        if (tempoParaVoltarCena0 > 0f)
        {
            yield return new WaitForSecondsRealtime(tempoParaVoltarCena0);
            VoltarParaCena0();
        }
    }

    // Também pode ser chamado por um botão no PainelVitoria se preferir
    public void VoltarParaCena0()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}