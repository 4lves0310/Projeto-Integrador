using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    public Image[] tabImages;
    public GameObject[] pages;

    void Start()
    {
        ActivateTab(0);
    }

    public void ActivateTab(int tabNo)
    {
        if (pages == null || pages.Length == 0)
            return;

        // Se o índice passado pelo botão Ajustes estiver fora ou apontar para um slot vazio, procura a SettingsPage pelo nome
        GameObject alvo = (tabNo >= 0 && tabNo < pages.Length) ? pages[tabNo] : null;
        if (alvo == null)
        {
            for (int i = 0; i < pages.Length; i++)
            {
                if (pages[i] != null && pages[i].name.ToLower().Contains("settings"))
                {
                    alvo = pages[i];
                    break;
                }
            }
        }

        if (alvo == null)
            return;

        for (int i = 0; i < pages.Length; i++)
        {
            if (pages[i] != null && pages[i] != alvo)
            {
                pages[i].SetActive(false);
            }
        }

        // Garante que o objeto pai da SettingsPage também esteja ativo
        if (alvo.transform.parent != null && !alvo.transform.parent.gameObject.activeSelf)
        {
            alvo.transform.parent.gameObject.SetActive(true);
        }

        alvo.SetActive(true);
    }
}