using UnityEngine;
using UnityEngine.UI;

public class BotaoContinuar : MonoBehaviour
{
    public Button botaoContinuar;
    public SaveController saveController;

    void Awake()
    {
        if (botaoContinuar == null)
            botaoContinuar = GetComponent<Button>();

        if (saveController == null)
            saveController = FindFirstObjectByType<SaveController>(FindObjectsInactive.Include);
    }

    void OnEnable()
    {
        AtualizarEstadoBotao();
    }

    void Start()
    {
        AtualizarEstadoBotao();

        if (botaoContinuar != null)
        {
            botaoContinuar.onClick.RemoveListener(AoClicarContinuar);
            botaoContinuar.onClick.AddListener(AoClicarContinuar);
        }
    }

    public void AtualizarEstadoBotao()
    {
        if (botaoContinuar != null)
        {
            botaoContinuar.interactable = SaveController.HasSave() && !SaveController.IsLoading;
        }
    }

    private void AoClicarContinuar()
    {
        if (!SaveController.HasSave())
        {
            AtualizarEstadoBotao();
            return;
        }

        if (saveController == null)
            saveController = FindFirstObjectByType<SaveController>(FindObjectsInactive.Include);

        if (saveController != null)
        {
            saveController.ContinueGame();
        }
    }
}
