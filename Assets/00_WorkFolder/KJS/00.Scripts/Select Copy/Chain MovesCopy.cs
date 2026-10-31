using System;
using System.Threading.Tasks;
using _00.Scripts.Select;
using DG.Tweening;
using UnityEngine;

public class ChainMovesCopy : MonoBehaviour
{
    [SerializeField]private FrameSelectionCopy frameSelection;
    [SerializeField] private RectTransform parentTrs;
    [SerializeField]private RectTransform[] _chains;
    [SerializeField]private RectTransform _bringDestination;

    private void Start()
    {
        frameSelection.OnClicked += MoveChains;
    }

    private async void MoveChains()
    {
        Debug.Log("Chain Moves");
        
        for(int i = 0; i < _chains.Length; i++)
        {
            _chains[i].DOScale(-0.6f, 0.3f);
            await Task.Delay(300);

        }

        await Task.Delay(300);
        parentTrs.DOAnchorPosY(_bringDestination.anchoredPosition.y, 0.6f);
        
        for(int i = 0; i < _chains.Length; i++)
        {
            _chains[i].DOScale(1f, 0.6f);
        }

    }

    private void OnDisable()
    {
        frameSelection.OnClicked -= MoveChains;
    }
}
