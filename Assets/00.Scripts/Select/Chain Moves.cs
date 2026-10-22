using System;
using System.Threading.Tasks;
using _00.Scripts.Select;
using DG.Tweening;
using UnityEngine;

public class ChainMoves : MonoBehaviour
{
    private MouseHover _mouseHover;
    [SerializeField]private RectTransform[] _chains;
    [SerializeField]private RectTransform chainsDestinations;
    [SerializeField]private RectTransform _bringDestination;
    Sequence _sequence;

    private void Start()
    {
        _mouseHover = GetComponentInParent<MouseHover>();
        _mouseHover.OnClicked += MoveChains;
        _sequence = DOTween.Sequence();
    }

    private async void MoveChains()
    {
        Debug.Log("Chain Moves");
        
        for(int i = 0; i < _chains.Length; i++)
        {
            _chains[i].DOScale(-0.6f, 0.6f);
        }

        await Task.Delay(1000);
        var item = _mouseHover.gameObject.GetComponent<RectTransform>();
        item.DOAnchorPos(_bringDestination.anchoredPosition, 0.6f);
        
        for(int i = 0; i < _chains.Length; i++)
        {
            _chains[i].DOScale(1f, 0.6f);
        }

    }

    private void OnDestroy()
    {
        _sequence.Kill();
    }
}
