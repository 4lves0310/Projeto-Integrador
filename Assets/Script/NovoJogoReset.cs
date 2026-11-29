using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NovoJogoReset : MonoBehaviour
{
    [Header("Cena Inicial")]
    public string nomeCenaJogo = "Jogo";

    [Header("Dados Iniciais do Novo Jogo")]
    public Vector3 posicaoInicial = Vector3.zero;
    public int nivelInicial = 0;

    [Header("Opcoes")]
    public bool apagarSaveAnterior = true;
    public Button botaoNovoJogo;

    void Start()
    {
        if (botaoNovoJogo == null)
            botaoNovoJogo = GetComponent<Button>();

        if (botaoNovoJogo != null)
            botaoNovoJogo.onClick.AddListener(IniciarNovoJogo);
    }

    public void IniciarNovoJogo()
    {
        Time.timeScale = 1f;

        if (apagarSaveAnterior)
        {
            ApagarArquivosDeSave();
        }

        // Limpa itens coletados na sessão
        ItemColetavel.ColetadosNaSessao.Clear();

        // Reseta o QuestManager para nível 0 e limpa missões se já existir na memória
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.RestaurarEstado(nivelInicial, new System.Collections.Generic.List<string>(), null);
        }

        // Grava um save limpo com a posição inicial e nível 0 para garantir que a cena comece zerada
        SaveData dadosIniciais = new SaveData
        {
            playerPosition = posicaoInicial,
            sceneName = nomeCenaJogo,
            mapBoundary = "",
            items = new System.Collections.Generic.List<ItemSaveData>(),
            collectedItems = new System.Collections.Generic.List<string>(),
            questLevel = nivelInicial,
            completedQuests = new System.Collections.Generic.List<string>(),
            activeQuest = null
        };

        File.WriteAllText(SaveController.SaveLocation, JsonUtility.ToJson(dadosIniciais, true));

        // Carrega a cena do jogo usando o fluxo do SaveController
        SaveController saveController = FindFirstObjectByType<SaveController>(FindObjectsInactive.Include);
        if (saveController != null)
        {
            saveController.LoadGame();
        }
        else
        {
            SceneManager.LoadScene(nomeCenaJogo);
        }
    }

    private void ApagarArquivosDeSave()
    {
        try
        {
            if (File.Exists(SaveController.SaveLocation))
                File.Delete(SaveController.SaveLocation);

            string temp = SaveController.SaveLocation + ".tmp";
            if (File.Exists(temp))
                File.Delete(temp);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Nao foi possivel apagar o save antigo: " + e.Message);
        }
    }
}
