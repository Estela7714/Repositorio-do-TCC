using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class EnigmaFinalController : MonoBehaviour
{
    [Header("Tempo do Enigma")]
    [SerializeField] private float tempoLimite = 30f;
    [SerializeField] private TextMeshProUGUI txtCronometro;

    [Header("Os 5 Botões de Opção (índices 0 a 4)")]
    [SerializeField] private Button[] botoesOpcoes = new Button[5];
    [Tooltip("Textos dentro de cada botão onde aparecerá o número 1, 2 ou 3")]
    [SerializeField] private TextMeshProUGUI[] textosOrdemBotoes = new TextMeshProUGUI[5];

    [Header("Botões de Ação")]
    [SerializeField] private Button btnConfirmar;
    [SerializeField] private Button btnLimpar;
    [SerializeField] private TextMeshProUGUI txtFeedback;

    [Header("Sequência Correta (3 índices entre 0 e 4)")]
    [Tooltip("Ex: se a ordem certa for 2º botão, 5º botão e 1º botão, coloque: 1, 4, 0")]
    [SerializeField] private int[] sequenciaCorreta = new int[3] { 0, 1, 2 };

    [Header("Vitória vs Derrota do Enigma")]
    [Tooltip("Arraste o Obj_CorpoDuque aqui para liberar o Livro do Altar ao vencer")]
    [SerializeField] private CorpoDuqueController corpoDuqueController;

    [Tooltip("Arraste o 2º Painel de Derrota (falha no encantamento) aqui")]
    [SerializeField] private GameObject painelDerrotaEnigma;
    [SerializeField] private float tempoExibicaoDerrota = 12f;
    [SerializeField] private int indiceCenaMenu = 0;

    private List<int> ordemEscolhida = new List<int>();
    private float tempoRestante;
    private bool enigmaAtivo = false;
    private bool finalizado = false;

    private void Awake()
    {
        if (painelDerrotaEnigma != null)
            painelDerrotaEnigma.SetActive(false);

        for (int i = 0; i < botoesOpcoes.Length; i++)
        {
            int indice = i;
            if (botoesOpcoes[i] != null)
                botoesOpcoes[i].onClick.AddListener(() => ClicarOpcao(indice));
        }

        if (btnConfirmar != null) btnConfirmar.onClick.AddListener(ConfirmarResposta);
        if (btnLimpar != null) btnLimpar.onClick.AddListener(LimparSelecao);
    }

    private void OnEnable()
    {
        IniciarEnigma();
    }

    public void IniciarEnigma()
    {
        tempoRestante = tempoLimite;
        enigmaAtivo = true;
        finalizado = false;
        LimparSelecao();
    }

    private void Update()
    {
        if (!enigmaAtivo || finalizado) return;

        tempoRestante -= Time.unscaledDeltaTime;

        if (txtCronometro != null)
        {
            int segundos = Mathf.CeilToInt(Mathf.Max(0f, tempoRestante));
            txtCronometro.text = $"00:{segundos:00}";
        }

        if (tempoRestante <= 0f)
        {
            DispararDerrota();
        }
    }

    private void ClicarOpcao(int indiceBotao)
    {
        if (!enigmaAtivo || finalizado) return;

        if (ordemEscolhida.Contains(indiceBotao))
        {
            ordemEscolhida.Remove(indiceBotao);
            AtualizarNumerosVisuais();
            return;
        }

        if (ordemEscolhida.Count >= 3)
        {
            if (txtFeedback != null)
                txtFeedback.text = "Você já escolheu 3 opções. Confirme ou limpe.";
            return;
        }

        ordemEscolhida.Add(indiceBotao);
        AtualizarNumerosVisuais();
    }

    private void AtualizarNumerosVisuais()
    {
        if (txtFeedback != null) txtFeedback.text = "";

        for (int i = 0; i < textosOrdemBotoes.Length; i++)
        {
            if (textosOrdemBotoes[i] != null)
                textosOrdemBotoes[i].text = "";
        }

        for (int posicao = 0; posicao < ordemEscolhida.Count; posicao++)
        {
            int indiceBotao = ordemEscolhida[posicao];
            if (indiceBotao >= 0 && indiceBotao < textosOrdemBotoes.Length && textosOrdemBotoes[indiceBotao] != null)
            {
                textosOrdemBotoes[indiceBotao].text = (posicao + 1).ToString();
            }
        }

        if (btnConfirmar != null)
            btnConfirmar.interactable = (ordemEscolhida.Count == 3);
    }

    public void LimparSelecao()
    {
        if (finalizado) return;
        ordemEscolhida.Clear();
        AtualizarNumerosVisuais();
    }

    private void ConfirmarResposta()
    {
        if (!enigmaAtivo || finalizado || ordemEscolhida.Count != 3) return;

        bool acertou = true;
        for (int i = 0; i < 3; i++)
        {
            if (ordemEscolhida[i] != sequenciaCorreta[i])
            {
                acertou = false;
                break;
            }
        }

        if (acertou)
        {
            enigmaAtivo = false;
            finalizado = true;

            if (corpoDuqueController != null)
                corpoDuqueController.VencerEnigmaFinal();
            else
            {
                CorpoDuqueController fallback = FindFirstObjectByType<CorpoDuqueController>();
                if (fallback != null) fallback.VencerEnigmaFinal();
                else gameObject.SetActive(false);
            }
        }
        else
        {
            DispararDerrota();
        }
    }

    private void DispararDerrota()
    {
        if (finalizado) return;

        enigmaAtivo = false;
        finalizado = true;

        StartCoroutine(SequenciaDerrota());
    }

    private IEnumerator SequenciaDerrota()
    {
        if (painelDerrotaEnigma != null)
        {
            painelDerrotaEnigma.transform.SetAsLastSibling();
            painelDerrotaEnigma.SetActive(true);
        }

        yield return new WaitForSecondsRealtime(tempoExibicaoDerrota);

        Time.timeScale = 1f;
        SceneManager.LoadScene(indiceCenaMenu);
    }
}