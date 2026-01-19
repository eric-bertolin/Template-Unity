using System;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class Item : MonoBehaviour
{
    public int ID;
    public String Name;
    public int quantity = 1;
    private TMP_Text quantityText;
    public int buyPrice = 10;
    [Range(0,1)]
    public float sellPriceMultiplier = 0.5f;
    public Image QtdImg;

    private void Awake()
    {
        quantityText = GetComponentInChildren<TMP_Text>();  
        QtdImg.enabled = false;
        UpdateQuantityDisplay();
    }

    public int GetSellPrice()
    {
        return Mathf.RoundToInt(buyPrice * sellPriceMultiplier);
    }
    public void UpdateQuantityDisplay()
    {
        if(quantityText != null)
        {
            quantityText.text = quantity > 1 ? quantity.ToString() : "";
            if(quantity > 1)
            {
                QtdImg.enabled = true;
            }
            else
            {
                QtdImg.enabled = false;
            }
        }
    }

    public void AddToStack(int amount = 1)
    {
        quantity += amount;
        Debug.Log("Item adicionado");
        UpdateQuantityDisplay();
    }

    public int RemoveFromStack(int amount = 1)
    {
        int removed = Mathf.Min(amount,quantity);//retorna o menor entre os valores
        quantity -= removed;
        UpdateQuantityDisplay();
        return removed;
    }

    public GameObject CloneItem(int newQuantity)
    {
        GameObject clone = Instantiate(gameObject);
        Item cloneItem = clone.GetComponent<Item>();
        cloneItem.quantity = newQuantity;
        cloneItem.UpdateQuantityDisplay();
        if(cloneItem.quantity == 1)
        {
            cloneItem.QtdImg.enabled = false;
        }
        return clone;
    }

    public virtual void UseItem()
    {
        Debug.Log("Using item" + Name);
    }

    public virtual void ShowPopup()
    {
        Sprite itemIcon = GetComponent<Image>().sprite;
        if(ItemPickupUIController.Instance != null)
        {
            ItemPickupUIController.Instance.ShowItemPickup(Name, itemIcon);
        }
    }
}
