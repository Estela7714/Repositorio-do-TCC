using UnityEngine;

public class ColetarVelaCorredor : MonoBehaviour
{
    // Chame este método ao clicar/interagir com a vela no corredor
    public void PegarVela()
    {
        CorpoDuqueController.PossuiVela = true;
        gameObject.SetActive(false); // Faz a vela sumir do cenário ao ser pega
    }
}