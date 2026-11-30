using UnityEngine;
using UnityEngine.InputSystem;

public class ExampleCaller : MonoBehaviour
{
    [SerializeField] private TextCaller textCaller;

    public void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            textCaller.Begin("Example");
        }
    }
}
