using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FimDeJogoSalaSecreta : MonoBehaviour
{
    [Header("Painel de Fim de Jogo")]
    [Tooltip("Arraste o Painel 'Fim de jogo' do Canvas")]
    [SerializeField] private GameObject painelFimDeJogo;

    [Header("Configuração de Tempo e Cena")]
    [Tooltip("Tempo em segundos que a tela de Fim fica visível antes de voltar ao menu")]
    [SerializeField] private float tempoExibicao = 4f;

    [Tooltip("Nome ou índice (0) da primeira cena do jogo (tela de Play)")]
    [SerializeField] private string nomeCenaMenu = "";
    [SerializeField] private int indiceCenaMenu = 0;

    private bool disparado = false;

    private void Awake()
    {
        if (painelFimDeJogo != null)
            painelFimDeJogo.SetActive(false);
    }

    // Chame este método ao concluir o último enigma (ou no fim do diálogo/interação final)
    public void AtivarFinal()
    {
        if (disparado) return;
        disparado = true;

        StartCoroutine(SequenciaFimDeJogo());
    }

    private IEnumerator SequenciaFimDeJogo()
    {
        // Trava o movimento do jogador
        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null)
        {
            player.StopMovement();
            player.enabled = false;
        }

        // Garante que o painel fique na frente de toda a UI
        if (painelFimDeJogo != null)
        {
            painelFimDeJogo.transform.SetAsLastSibling();
            painelFimDeJogo.SetActive(true);
        }

        yield return new WaitForSecondsRealtime(tempoExibicao);

        Time.timeScale = 1f;

        if (!string.IsNullOrWhiteSpace(nomeCenaMenu))
            SceneManager.LoadScene(nomeCenaMenu);
        else
            SceneManager.LoadScene(indiceCenaMenu);
    }
}