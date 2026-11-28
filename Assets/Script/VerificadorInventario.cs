using UnityEngine;

public class VerificadorInventario : MonoBehaviour
{
    [Tooltip("Opcional: arraste o InventoryPanel aqui. Se deixar vazio, ele acha sozinho pelo InventoryController.")]
    public Transform containerSlots;

    public int ContarItem(string itemIdAlvo)
    {
        if (string.IsNullOrWhiteSpace(itemIdAlvo)) return 0;
        string alvoLimpo = itemIdAlvo.Trim();

        Slot[] slots = ObterSlots();
        int total = 0;

        foreach (Slot slot in slots)
        {
            if (slot != null && slot.currentItem != null)
            {
                ItemData dados = slot.currentItem.GetComponent<ItemData>();
                if (dados != null && !string.IsNullOrWhiteSpace(dados.itemId) && dados.itemId.Trim() == alvoLimpo)
                {
                    total += dados.quantity;
                }
            }
        }

        return total;
    }

    public bool TemItem(string itemIdAlvo, int quantidadeNecessaria = 1)
    {
        return ContarItem(itemIdAlvo) >= quantidadeNecessaria;
    }

    public bool ConsumirItem(string itemIdAlvo, int quantidadeNecessaria = 1)
    {
        if (!TemItem(itemIdAlvo, quantidadeNecessaria))
            return false;

        string alvoLimpo = itemIdAlvo.Trim();
        Slot[] slots = ObterSlots();
        int restante = quantidadeNecessaria;

        foreach (Slot slot in slots)
        {
            if (restante <= 0) break;

            if (slot != null && slot.currentItem != null)
            {
                ItemData dados = slot.currentItem.GetComponent<ItemData>();
                if (dados != null && !string.IsNullOrWhiteSpace(dados.itemId) && dados.itemId.Trim() == alvoLimpo)
                {
                    if (dados.quantity > restante)
                    {
                        dados.quantity -= restante;
                        restante = 0;
                    }
                    else
                    {
                        restante -= dados.quantity;
                        Destroy(slot.currentItem);
                        slot.currentItem = null;
                    }
                }
            }
        }

        return true;
    }

    private Slot[] ObterSlots()
    {
        if (containerSlots != null)
            return containerSlots.GetComponentsInChildren<Slot>(true);

        InventoryController inv = FindFirstObjectByType<InventoryController>(FindObjectsInactive.Include);
        if (inv != null)
        {
            inv.InitializeInventory();
            if (inv.inventoryPanel != null)
                return inv.inventoryPanel.GetComponentsInChildren<Slot>(true);
        }

        return FindObjectsByType<Slot>(FindObjectsInactive.Include, FindObjectsSortMode.None);
    }
}