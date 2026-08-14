using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemObject : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private ItemData ItemData;

    private void SetupVisuals()
    {
        if (ItemData != null)
            return;
        GetComponent<SpriteRenderer>().sprite = ItemData.icon;
        gameObject.name = "item object - " + ItemData.itemName;
    }

    public void SetupItem(ItemData _itemData,Vector2 _velocity)
    {
        ItemData = _itemData;
        rb.velocity = _velocity;
        SetupVisuals();
    }

    public void PickupItem()
    {
        if (!Inventory.instance.CanAddItem() && ItemData.itemType == ItemType.Equipment)
        {
            rb.velocity = new Vector2(0, 7);
            PlayerManager.instance.player.fx.CreatePopUpText("Inventory is full");
            return;
        }
        AudioManager.instance.PlaySFX(18, transform);
        Inventory.instance.AddItem(ItemData);
        Destroy(gameObject);
    }
}
