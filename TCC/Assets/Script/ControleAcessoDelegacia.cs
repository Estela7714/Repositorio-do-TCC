using UnityEngine;

public class ControleAcessoDelegacia : MonoBehaviour
{
    public static bool FalouComSenhoraDia2 = false;

    [Header("Debug / Testes no Editor")]
    [Tooltip("Se marcado, libera o acesso à delegacia automaticamente ao dar Play no Editor.")]
    [SerializeField] private bool ignorarBloqueioNoEditor = true;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Resetar()
    {
        FalouComSenhoraDia2 = false;
    }

    private void Awake()
    {
#if UNITY_EDITOR
        if (ignorarBloqueioNoEditor)
        {
            FalouComSenhoraDia2 = true;
        }
#endif
    }

    public void MarcarFalouComSenhoraDia2()
    {
        FalouComSenhoraDia2 = true;
    }

    // Opcional: botão no menu de contexto (três pontinhos do componente no Inspector) para alternar em tempo real
    [ContextMenu("Alternar Acesso Delegacia (Debug)")]
    public void AlternarAcessoDebug()
    {
        FalouComSenhoraDia2 = !FalouComSenhoraDia2;
        Debug.Log($"[Debug] FalouComSenhoraDia2 = {FalouComSenhoraDia2}");
    }
}