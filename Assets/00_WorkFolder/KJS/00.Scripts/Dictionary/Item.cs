using TMPro;
using UnityEngine;


namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public abstract class Item : MonoBehaviour
    {
       [SerializeField] private TextMeshProUGUI slotName;

       public string Id { get; set; }
       
       public string Description { get; set; }

       public Sprite Image { get; set; }
       
       protected GameObject itemPanel;

       public abstract void Reset(string id, string description, Sprite image, GameObject itemPanel);
       
       public abstract void OpenItem();

       protected void RefreshSlotName()
       {
           if (slotName != null)
               slotName.text = Id ?? string.Empty;
       }
       
    }
}
