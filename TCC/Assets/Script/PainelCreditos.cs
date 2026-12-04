using UnityEngine;

public class PainelCreditos : MonoBehaviour
{
    [SerializeField] private GameObject painelCreditos;

    private void Start()
    {
        if (painelCreditos != null)
            painelCreditos.SetActive(false);
    }

    public void AbrirCreditos()
    {
        if (painelCreditos != null)
        {
            painelCreditos.transform.SetAsLastSibling();
            painelCreditos.SetActive(true);
        }
    }

    public void FecharCreditos()
    {
        if (painelCreditos != null)
            painelCreditos.SetActive(false);
    }
}