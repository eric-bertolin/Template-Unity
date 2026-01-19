using UnityEngine;

public class Crate : MonoBehaviour , IInteractible
{
    public bool IsOpened {get; private set;}
    public string ChestID {get; private set;}
    public GameObject itemPrefab;
    public Sprite openedSprite;
    public Vector3 ScaleChange;

    public bool CanInteract()
    {
        return !IsOpened;
    }

    public void Interact()
    {
        if(!CanInteract()) return;
        OpenChest();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ChestID ??= GlobalHelper.GenerateUniqueID(gameObject);
    }

    private void OpenChest()
    {
        SetOpened(true);
        SoundEffectManager.Play("Chest");
        if (itemPrefab)
        {
            GameObject droppedItem = Instantiate(itemPrefab, transform.position + Vector3.down, Quaternion.identity);
            droppedItem.transform.localScale += ScaleChange;
            droppedItem.GetComponent<BounceEffect>().StartBounce();
        }
    }
    public void SetOpened(bool opened)
    {
        if(IsOpened = opened)
        {
            GetComponent<SpriteRenderer>().sprite = openedSprite;
        }
    }
}
