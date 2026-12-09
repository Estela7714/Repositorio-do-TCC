
using UnityEngine;
using System.Collections.Generic;

public class GerenciadorDeAudio : MonoBehaviour
{
    public static GerenciadorDeAudio Instance;

    [System.Serializable]
    public class Som
    {
        [Header("Configuracoes gerais")]

        public string nome;
        public AudioClip audio;

        [Range(0f, 1f)]
        public float volume = 1f;

        public bool loop;
        [Header("Trecho do audio")]

        public bool usarTrechoDoAudio;

        [Min(0f)]
        public float inicioDoTrecho = 0f;

        [Min(0f)]
        public float fimDoTrecho = 0f;

        [Header("Quando comecar")]

        public RoomData tocarAoEntrarNaSala;
        public RoomData tocarAoSairDaSala;
        public NPCInteragivel tocarAoIniciarDialogo;
        public NPCInteragivel tocarAoTerminarDialogo;

        [Header("Tocar em uma transicao especifica")]

        public RoomData salaDeOrigem;
        public RoomData salaDeDestino;

        public bool tocarNosDoisSentidos;

        [Header("Quando parar")]

        public bool pararAoTrocarSala;
        public RoomData pararAoEntrarNaSala;
        public RoomData pararAoSairDaSala;
        public NPCInteragivel pararAoIniciarDialogo;
        public NPCInteragivel pararAoTerminarDialogo;
    }

    public Som[] sons;

    private Dictionary<string, AudioSource> fontes =
        new Dictionary<string, AudioSource>();

    private void Awake()
    {
        Instance = this;

        foreach (Som som in sons)
        {
            if (string.IsNullOrEmpty(som.nome))
                continue;

            if (fontes.ContainsKey(som.nome))
            {
                Debug.LogWarning("Nome de som repetido: " + som.nome);
                continue;
            }

            AudioSource fonte =
                gameObject.AddComponent<AudioSource>();

            fonte.clip = som.audio;
            fonte.volume = som.volume;
            fonte.loop = som.loop;
            fonte.playOnAwake = false;
            fonte.spatialBlend = 0f;

            fontes.Add(som.nome, fonte);
        }
    }

    private void Update()
    {
        foreach (Som som in sons)
        {
            if (!som.usarTrechoDoAudio)
                continue;

            if (!fontes.TryGetValue(som.nome, out AudioSource fonte))
                continue;

            if (fonte.clip == null || !fonte.isPlaying)
                continue;

            float inicio = Mathf.Clamp(som.inicioDoTrecho, 0f, fonte.clip.length);

            float fim = Mathf.Clamp(som.fimDoTrecho, inicio, fonte.clip.length);

            if (fonte.time >= fim)
            {
                if (som.loop && fim > inicio)
                {
                    fonte.time = inicio;
                }
                else
                {
                    fonte.Stop();
                }
            }
        }
    }
    public void TocarSom(string nome)
    {
        if (fontes.TryGetValue(nome, out AudioSource fonte))
        {
            if (fonte.clip == null)
                return;

            Som som = System.Array.Find(sons, s => s.nome == nome);

            fonte.Stop();

            if (som.usarTrechoDoAudio)
            {
                fonte.loop = false;

                fonte.time = Mathf.Clamp(som.inicioDoTrecho, 0f, fonte.clip.length);
            }
            else
            {
                fonte.loop = som.loop;
                fonte.time = 0f;
            }

            fonte.Play();
        }
    }

    public void PararSom(string nome)
    {
        if (fontes.TryGetValue(nome, out AudioSource fonte))
        {
            fonte.Stop();
        }
    }

    private bool Corresponde(RoomData configurado, string recebido)
    {
        return configurado != null &&
               configurado.roomID == recebido;
    }

    private bool Corresponde(
        NPCInteragivel configurado,
        NPCInteragivel recebido)
    {
        return configurado != null &&
               configurado == recebido;
    }

    public void AoTrocarSala(string salaAnterior, string novaSala)
    {
        bool mudouDeSala =
            !string.IsNullOrEmpty(salaAnterior) &&
            salaAnterior != novaSala;

        if (salaAnterior == novaSala)
            return;

        // Parar os sons
        foreach (Som som in sons)
        {
            if ((som.pararAoTrocarSala && mudouDeSala) ||
                Corresponde(som.pararAoEntrarNaSala, novaSala) ||
                Corresponde(som.pararAoSairDaSala, salaAnterior))
            {
                PararSom(som.nome);
            }
        }

        // Comecar os sons
        foreach (Som som in sons)
        {
            bool entrada =
                Corresponde(som.tocarAoEntrarNaSala, novaSala);

            bool saida =
                Corresponde(som.tocarAoSairDaSala, salaAnterior);

            bool transicao =
                Corresponde(som.salaDeOrigem, salaAnterior) &&
                Corresponde(som.salaDeDestino, novaSala);

            bool transicaoInversa =
                som.tocarNosDoisSentidos &&
                Corresponde(som.salaDeDestino, salaAnterior) &&
                Corresponde(som.salaDeOrigem, novaSala);

            if (entrada || saida || transicao || transicaoInversa)
            {
                TocarSom(som.nome);
            }
        }
    }

    public void AoIniciarDialogo(NPCInteragivel dialogo)
    {
        foreach (Som som in sons)
        {
            if (Corresponde(som.pararAoIniciarDialogo, dialogo))
            {
                PararSom(som.nome);
            }
        }

        foreach (Som som in sons)
        {
            if (Corresponde(som.tocarAoIniciarDialogo, dialogo))
            {
                TocarSom(som.nome);
            }
        }
    }

    public void AoTerminarDialogo(NPCInteragivel dialogo)
    {
        foreach (Som som in sons)
        {
            if (Corresponde(som.pararAoTerminarDialogo, dialogo))
            {
                PararSom(som.nome);
            }
        }

        foreach (Som som in sons)
        {
            if (Corresponde(som.tocarAoTerminarDialogo, dialogo))
            {
                TocarSom(som.nome);
            }
        }
    }
}
