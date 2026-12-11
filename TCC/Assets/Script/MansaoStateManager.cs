using UnityEngine;
using System;

public class MansaoStateManager : MonoBehaviour
{
    public static MansaoStateManager Instance { get; private set; }

    [Header("Estado da Mansão")]
    public bool bossDerrotado = false;

    [Header("Configuração da Porta Principal Trancada")]
    public string idSalaSalao = "mansao_salao";
    public float posicaoXPortaPrincipal = 6.5f;
    public float alcanceBloqueio = 1.6f;
    [TextArea]
    public string mensagemTrancada = "A porta bateu com força e trancou por fora! Não há como sair agora.";
    [Tooltip("Opcional: nome do falante exibido na caixa de diálogo (ex: Protagonista)")]
    public string nomeFalantePorta = "";
    [Tooltip("Evita que a caixa de diálogo reinicie logo após fechar se o jogador continuar andando contra a porta")]
    public float tempoEntreMensagens = 2.0f;

    public event Action OnMansaoEstadoMudou;

    private float proximaMensagemPermitida = 0f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

  

    public bool EstaBloqueadoNaPortaPrincipal(string salaAtualID, float playerX)
    {
        if (bossDerrotado) return false;

        if (salaAtualID == idSalaSalao && Mathf.Abs(playerX - posicaoXPortaPrincipal) <= alcanceBloqueio)
        {
            if (!MensagemUI.Aberta && Time.unscaledTime >= proximaMensagemPermitida)
            {
                proximaMensagemPermitida = Time.unscaledTime + tempoEntreMensagens;
                MensagemUI.Mostrar(mensagemTrancada, nomeFalantePorta);
            }

            return true;
        }

        return false;
    }
}