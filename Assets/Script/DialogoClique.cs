using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using TMPro;

public class DialogoClique : MonoBehaviour, IPointerClickHandler
{
    [Header("UI do Dialogo")]
    public GameObject painelDialogo;
    public TMP_Text textoDialogo;
    public Image imagemRetratoUI;
    public Sprite spriteRetrato;

    [Header("Falas")]
    [TextArea(2, 5)]
    public string[] falas;

    [Header("Configuracoes")]
    public bool avancarClicandoNoPainel = true;
    public bool fecharAoTerminar = true;

    [Header("Troca de Cena ao Finalizar")]
    public bool trocarCenaAoTerminar = true;
    public string nomeCenaDestino = "Jogo";

    private int indiceFala;
    private bool dialogoAtivo;

    void Start()
    {
        if (painelDialogo != null)
        {
            painelDialogo.SetActive(false);

            if (avancarClicandoNoPainel)
            {
                ConfigurarCliqueNoPainel();
            }
        }
    }

    // Funciona automaticamente quando este script está em uma Image / Botão dentro do Canvas
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            Interagir();
        }
    }

    // Funciona automaticamente se este script estiver em um objeto 2D com Collider2D na cena
    private void OnMouseDown()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        Interagir();
    }

    public void Interagir()
    {
        if (!dialogoAtivo)
            IniciarDialogo();
        else
            ProximaFala();
    }

    private void IniciarDialogo()
    {
        if (falas == null || falas.Length == 0)
        {
            Debug.LogWarning("Configure as falas em: " + gameObject.name);
            return;
        }

        dialogoAtivo = true;
        indiceFala = 0;

        if (imagemRetratoUI != null)
        {
            if (spriteRetrato != null)
            {
                imagemRetratoUI.sprite = spriteRetrato;
                imagemRetratoUI.enabled = true;
            }
            else
            {
                imagemRetratoUI.enabled = false;
            }
        }

        if (painelDialogo != null)
            painelDialogo.SetActive(true);

        AudioSFX.Instance?.TocarInteragir();
        AtualizarTexto();
    }

    private void ProximaFala()
    {
        indiceFala++;

        if (indiceFala < falas.Length)
        {
            AudioSFX.Instance?.TocarInteragir();
            AtualizarTexto();
        }
        else
        {
            FinalizarDialogo();
        }
    }

    private void AtualizarTexto()
    {
        if (textoDialogo != null)
        {
            textoDialogo.gameObject.SetActive(true);
            textoDialogo.text = falas[indiceFala];
        }
    }

    private void FinalizarDialogo()
    {
        dialogoAtivo = false;

        if (fecharAoTerminar && painelDialogo != null)
            painelDialogo.SetActive(false);

        if (trocarCenaAoTerminar && !string.IsNullOrWhiteSpace(nomeCenaDestino))
        {
            AudioSFX.Instance?.TocarTrocarCena();
            Time.timeScale = 1f;
            SceneManager.LoadScene(nomeCenaDestino);
        }
    }

    private void ConfigurarCliqueNoPainel()
    {
        EventTrigger trigger = painelDialogo.GetComponent<EventTrigger>();
        if (trigger == null)
            trigger = painelDialogo.AddComponent<EventTrigger>();

        EventTrigger.Entry entry = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerClick
        };
        entry.callback.AddListener((data) =>
        {
            if (dialogoAtivo)
                ProximaFala();
        });

        trigger.triggers.Add(entry);
    }
}