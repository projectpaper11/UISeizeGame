using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class OpenUI : MonoBehaviour
{
    [SerializeField] private GameObject ui;

    private void Start()
    {
        ui.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            bool isActive = !ui.activeSelf;
            ui.SetActive(isActive);
            
            Time.timeScale = isActive ? 0f : 1f;
            //AudioListener.pause = isActive ? true : false;
            //안쓸것 같은데;; 혹시 몰라 넣어봄
        }
    }

    public void ButtonQuit()
    {
        bool isActive = !ui.activeSelf;
        ui.SetActive(isActive);
            
        Time.timeScale = isActive ? 0f : 1f;
        //AudioListener.pause = isActive ? true : false;
        //안쓸것 같은데;; 혹시 몰라 넣어봄
    }

}
