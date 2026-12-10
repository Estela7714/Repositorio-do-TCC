using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class QuadroLentePuzzle : MonoBehaviour
{
    [Header("Item Necessário")]
    [Tooltip("Arraste o ItemData da Lente de Vidro Vermelho")]
    public ItemData itemLenteVermelha;
    [Tooltip("Marque apenas se quiser que a lente suma do inventário após usar")]
    public bool consumirLenteAoUsar = false;

    [Header("Painel / Imagens do Quadro (UI)")]
    [Tooltip("Arraste o PainelQuadroLente do Canvas")]
    public GameObject painelQuadroRevelado;
    public Image imagemQuadroUI;
    [Tooltip("Arraste o sprite do quadro normal (sem a lente)")]
    public Sprite spriteQuadroSemLente;
    [Tooltip("Arraste o sprite do quadro com os símbolos revelados (com a lente)")]
    public Sprite spriteQuadroComLente;

    [Header("Mensagens")]
    [TextArea] public string mensagemSemLente = "Uma pintura antiga e desbotada. Há rabiscos estranhos sob a tinta, mas não consigo distinguir nada a olho nu.";
    [TextArea] public string mensagemComLente = "Ao olhar através da Lente de Vidro Vermelho, símbolos ocultos surgem na tela!";

    [Header("Evento Opcional")]
    public UnityEvent onQuadroRevelado;

    private bool jaRevelado = false;

    private void Start()
    {
        if (painelQuadroRevelado != null)
            painelQuadroRevelado.SetActive(false);
    }

    // Ligue este método no 'Ao Interagir ()' ou 'Ao Usar Item Correto ()' do ObjetoInteragivel do Quadro
    public void InteragirComQuadro()
    {
        // Trava: enquanto o evento da lareira não estiver completo, ignora o quadro para o evento da lareira ir primeiro
        if (EventoAticadorLareira.Instance != null && !EventoAticadorLareira.Instance.EventoConcluido)
        {
            return;
        }

        bool possuiLente = Inventory.Instance != null
                           && itemLenteVermelha != null
                           && Inventory.Instance.Possui(itemLenteVermelha.itemID);

        // Após o evento da lareira concluir, se ainda não tiver a lente, abre o close-up normal do quadro
        if (!jaRevelado && !possuiLente)
        {
            AbrirPainelQuadro(spriteQuadroSemLente, mensagemSemLente);
            return;
        }

        if (!jaRevelado)
        {
            jaRevelado = true;

            if (consumirLenteAoUsar)
                Inventory.Instance.Remover(itemLenteVermelha);

            onQuadroRevelado?.Invoke();
        }

        AbrirPainelQuadro(spriteQuadroComLente, mensagemComLente);
    }

    private void AbrirPainelQuadro(Sprite spriteExibir, string mensagem)
    {
        if (!string.IsNullOrEmpty(mensagem))
            MensagemUI.Mostrar(mensagem);

        StartCoroutine(AtivarPainelNoProximoFrame(spriteExibir));
    }

    private System.Collections.IEnumerator AtivarPainelNoProximoFrame(Sprite spriteExibir)
    {
        yield return null;

        if (painelQuadroRevelado != null)
        {
            if (imagemQuadroUI != null && spriteExibir != null)
                imagemQuadroUI.sprite = spriteExibir;

            painelQuadroRevelado.SetActive(true);
        }
    }
    public void FecharImagemRevelada()
    {
        if (painelQuadroRevelado != null)
            painelQuadroRevelado.SetActive(false);
    }
}