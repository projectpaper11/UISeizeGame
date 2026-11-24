using TMPro;
using UnityEngine;
using UnityEngine.UI;


namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public abstract class Item : MonoBehaviour
    {
       [SerializeField] private TextMeshProUGUI slotName;

       public string Id { get; set; }
       
       public string Description { get; set; }

       public Sprite Image { get; set; }
       
       protected GameObject itemPanel;

       public virtual void Reset(string id, string description, Sprite image, GameObject itemPanel)
       {
           Id = id;
           Description = description;
           Image = image;
           this.itemPanel = itemPanel;
           RefreshSlotName();

           if (TryGetComponent<Button>(out var button))
               button.interactable = itemPanel != null;
       }
       
       public abstract void OpenItem();

       protected void RefreshSlotName()
       {
           if (slotName != null)
               slotName.text = Id ?? string.Empty;
       }
       
    }
}
