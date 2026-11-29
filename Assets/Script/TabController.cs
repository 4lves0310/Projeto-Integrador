using System;
using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    [Header("Paginas (Opcional - se vazio, busca sozinho)")]
    public GameObject[] pages;

    [Header("Botoes das Abas (Opcional - se vazio, busca sozinho)")]
    public Button[] tabButtons;

    void Awake()
    {
        AutoConfigurarSeVazio();
        ConectarBotoes();
    }

    void Start()
    {
        ActivateTab(0);
    }

    private void AutoConfigurarSeVazio()
    {
        // Se algum item de pages estiver vazio ou Missing, tenta localizar pelos filhos
        bool precisaBuscarPages = pages == null || pages.Length == 0;
        if (!precisaBuscarPages)
        {
            for (int i = 0; i < pages.Length; i++)
            {
                if (pages[i] == null)
                {
                    precisaBuscarPages = true;
                    break;
                }
            }
        }

        if (precisaBuscarPages)
        {
            Transform[] todosFilhos = transform.root.GetComponentsInChildren<Transform>(true);
            var listaPages = new System.Collections.Generic.List<GameObject>();

            foreach (Transform t in todosFilhos)
            {
                if (t == transform) continue;
                string nome = t.name.ToLower();
                if (nome.EndsWith("page") || nome.StartsWith("page") || nome.Contains("pagina"))
                {
                    listaPages.Add(t.gameObject);
                }
            }

            if (listaPages.Count > 0)
                pages = listaPages.ToArray();
        }
    }

    private void ConectarBotoes()
    {
        if (tabButtons == null || tabButtons.Length == 0)
            return;

        for (int i = 0; i < tabButtons.Length; i++)
        {
            if (tabButtons[i] == null) continue;

            int indice = i;
            tabButtons[i].onClick.RemoveAllListeners();
            tabButtons[i].onClick.AddListener(() => ActivateTab(indice));
        }
    }

    public void ActivateTab(int tabNo)
    {
        if (pages == null || pages.Length == 0)
            return;

        if (tabNo < 0 || tabNo >= pages.Length)
            return;

        GameObject paginaAlvo = pages[tabNo];

        for (int i = 0; i < pages.Length; i++)
        {
            if (pages[i] != null && pages[i] != paginaAlvo)
            {
                pages[i].SetActive(false);
            }
        }

        if (paginaAlvo != null)
        {
            // Garante que qualquer pai desativado acima da página também seja ativado
            Transform atual = paginaAlvo.transform.parent;
            while (atual != null && atual != transform.root)
            {
                if (!atual.gameObject.activeSelf)
                    atual.gameObject.SetActive(true);
                atual = atual.parent;
            }

            paginaAlvo.SetActive(true);
        }
    }

    // Atalho para chamar direto pelo nome da página no Inspector se quiser (ex: "SettingsPage")
    public void ActivateTabByName(string pageName)
    {
        if (pages == null || string.IsNullOrEmpty(pageName))
            return;

        for (int i = 0; i < pages.Length; i++)
        {
            if (pages[i] != null && string.Equals(pages[i].name, pageName, StringComparison.OrdinalIgnoreCase))
            {
                ActivateTab(i);
                return;
            }
        }
    }
}