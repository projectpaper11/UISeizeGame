using System;
using UnityEngine;
using UnityEngine.UI;


namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    public abstract class Item : MonoBehaviour
    {
       public string Id { get; set; }
       
       public string Description { get; set; }

       public Sprite Image { get; set; }
       
       protected GameObject itemPanel;

       public abstract void Reset(string id, string description, Sprite image, GameObject itemPanel);
       
       public abstract void OpenItem();
       
    }
}
