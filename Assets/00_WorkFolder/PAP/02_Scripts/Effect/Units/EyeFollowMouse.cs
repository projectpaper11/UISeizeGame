using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

namespace _00_WorkFolder.PAP._02_Scripts.Effect.Units
{
    public class EyeFollowMouse : MonoBehaviour
    {
        [SerializeField] private Transform pivotTrm;
        [SerializeField] private float lerpStrength;

        private void Update()
        {
            Vector3 mousePos = Camera.main!.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousePos.z = 0;
            Vector3 dir = mousePos - pivotTrm.position;
            
            transform.position = pivotTrm.position + dir.normalized * (dir.magnitude <= lerpStrength ? dir.magnitude : lerpStrength) + new Vector3(Random.Range(-0.01f,0.01f),Random.Range(-0.01f,0.01f),0);
        }
    }
}