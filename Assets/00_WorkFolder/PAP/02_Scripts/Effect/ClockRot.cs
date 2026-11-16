using System;
using _00_WorkFolder.PAP._02_Scripts.SO;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _00_WorkFolder.PAP._02_Scripts.Effect
{
    public class ClockRot : MonoBehaviour
    {
        [SerializeField] private float minRange = 10;
        [SerializeField] private float maxRange = 25;
        [SerializeField] private float minTime = 2f;
        [SerializeField] private float maxTime = 5f;

        private float _currentTime;
        private void Awake()
        {
            _currentTime = Random.Range(minTime, maxTime);
        }

        private void Update()
        {
            _currentTime -= Time.deltaTime;
            if (_currentTime <= 0)
            {
                _currentTime = Random.Range(minTime, maxTime);
                transform.DORotate(transform.eulerAngles + new Vector3(0,0,-Random.Range(minRange,maxRange)),0.1f).SetEase(Ease.InBack);
            }
        }
    }
}