using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    public GameObject inventoryPanel;
    public GameObject slotPrefab;
    public int slotCount;
    public GameObject[] itemPrefabs;

    private readonly List<Slot> slots = new List<Slot>();
    private bool initialized;

    void Awake()
    {
        try { InitializeInventory(); }
        catch (Exception error) { Debug.LogError(error.Message, this); }
    }

    public void InitializeInventory()
    {
        if (initialized) return;
        if (inventoryPanel == null || slotPrefab == null || slotCount <= 0 ||
            slotPrefab.GetComponent<Slot>() == null)
            throw new InvalidOperationException("Configure painel, prefab e quantidade de slots no InventoryController.");

        ValidateCatalog();

        // Limpa slots residuais se houver
        foreach (Transform child in inventoryPanel.transform)
        {
            if (child.GetComponent<Slot>() != null)
                Destroy(child.gameObject);
        }
        slots.Clear();

        for (int i = 0; i < slotCount; i++)
            slots.Add(Instantiate(slotPrefab, inventoryPanel.transform).GetComponent<Slot>());

        initialized = true;

        for (int i = 0; i < slots.Count && i < itemPrefabs.Length; i++)
            if (itemPrefabs[i] != null)
                CreateItem(itemPrefabs[i], slots[i], itemPrefabs[i].GetComponent<ItemData>().quantity);
    }

    private void ValidateCatalog()
    {
        if (itemPrefabs == null)
            throw new InvalidOperationException("Configure a lista Item Prefabs.");
        HashSet<string> ids = new HashSet<string>();
        foreach (GameObject prefab in itemPrefabs)
        {
            if (prefab == null) continue;
            ItemData data = prefab.GetComponent<ItemData>();
            if (data == null || string.IsNullOrWhiteSpace(data.itemId) || data.quantity <= 0 ||
                prefab.GetComponent<RectTransform>() == null)
                throw new InvalidOperationException("Configure ItemData e RectTransform em " + prefab.name);
            if (!ids.Add(data.itemId.Trim()))
                throw new InvalidOperationException("ID de item repetido: " + data.itemId);
        }
    }

    public GameObject FindItemPrefab(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId)) return null;
        string cleanId = itemId.Trim();

        foreach (GameObject prefab in itemPrefabs)
        {
            if (prefab == null) continue;
            ItemData data = prefab.GetComponent<ItemData>();
            if (data != null && data.itemId.Trim() == cleanId) return prefab;
        }
        return null;
    }

    public List<ItemSaveData> GetInventoryData()
    {
        InitializeInventory();
        List<ItemSaveData> items = new List<ItemSaveData>();
        for (int i = 0; i < slots.Count; i++)
        {
            GameObject item = slots[i].currentItem;
            if (item == null) continue;

            if (item.transform.parent != slots[i].transform)
            {
                item.transform.SetParent(slots[i].transform);
                item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            }

            ItemData data = item.GetComponent<ItemData>();
            if (data == null || data.quantity <= 0 || FindItemPrefab(data.itemId) == null)
                continue;

            items.Add(new ItemSaveData
            {
                itemId = data.itemId.Trim(),
                quantity = data.quantity,
                slotIndex = i
            });
        }
        return items;
    }

    public void LoadInventoryData(List<ItemSaveData> items)
    {
        InitializeInventory();

        foreach (Slot slot in slots)
        {
            if (slot.currentItem == null) continue;
            slot.currentItem.SetActive(false);
            Destroy(slot.currentItem);
            slot.currentItem = null;
        }

        if (items == null) return;

        foreach (ItemSaveData item in items)
        {
            if (item == null || item.slotIndex < 0 || item.slotIndex >= slots.Count || item.quantity <= 0)
                continue;

            GameObject prefab = FindItemPrefab(item.itemId);
            if (prefab == null)
            {
                Debug.LogWarning("Item do save nao encontrado na lista Item Prefabs: " + item.itemId);
                continue;
            }

            CreateItem(prefab, slots[item.slotIndex], item.quantity);
        }
    }

    private void CreateItem(GameObject prefab, Slot slot, int quantity)
    {
        GameObject item = Instantiate(prefab, slot.transform);
        ItemData data = item.GetComponent<ItemData>();
        data.itemId = data.itemId.Trim();
        data.quantity = quantity;
        item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        slot.currentItem = item;
    }

    public bool AddItemToInventory(GameObject prefab, int quantity)
    {
        InitializeInventory();

        if (prefab == null || quantity <= 0)
        {
            Debug.LogWarning("AddItemToInventory: Prefab nulo ou quantidade invalida.");
            return false;
        }

        ItemData data = prefab.GetComponent<ItemData>();
        if (data == null || string.IsNullOrWhiteSpace(data.itemId))
        {
            Debug.LogWarning("AddItemToInventory: O prefab " + prefab.name + " nao tem ItemData com itemId.");
            return false;
        }

        GameObject catalogPrefab = FindItemPrefab(data.itemId);
        if (catalogPrefab == null)
        {
            Debug.LogError($"ERRO: O item '{data.itemId}' ({prefab.name}) NAO esta na lista 'Item Prefabs' do InventoryController! Arraste ele para la no Inspector.");
            return false;
        }

        string cleanId = data.itemId.Trim();

        // 1. Tenta empilhar se já existir um item com o mesmo ID na mochila
        foreach (Slot slot in slots)
        {
            if (slot.currentItem != null)
            {
                ItemData slotData = slot.currentItem.GetComponent<ItemData>();
                if (slotData != null && slotData.itemId.Trim() == cleanId)
                {
                    slotData.quantity += quantity;
                    return true;
                }
            }
        }

        // 2. Se não existir, coloca no primeiro slot vazio
        foreach (Slot slot in slots)
        {
            if (slot.currentItem == null)
            {
                CreateItem(catalogPrefab, slot, quantity);
                return true;
            }
        }

        Debug.LogWarning("Inventario cheio! Nao foi possivel receber o item.");
        return false;
    }
}