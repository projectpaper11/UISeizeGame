using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _00_WorkFolder.PAP._02_Scripts.MainSystems
{
    public class EnemyTargetManager : MonoBehaviour
    {
        public static EnemyTargetManager Instance { get; private set; }

        [SerializeField] private List<Image> targetCursors;

        private void Awake()
        {
            {
                Instance = this;
            }
        }
        
        
        private void Update()
        {
            foreach (Image cursorImage in targetCursors)
            {
                cursorImage.transform.rotation *= Quaternion.Euler(0, 0, -100f * Time.deltaTime);
            }
        }

        public void DeActiveTarget()
        {
            foreach (Image t in targetCursors)
            {
                t.transform.DOScale(1.5f, 0.2f).OnComplete(() => t.transform.localScale = Vector3.one);
                t.DOFade(0, 0.2f);
            }
        }


        public async UniTask AnchorTargets(Transform startPos, List<Transform> trms)
        {
            List<Transform> newTrms = trms.ToList();
            for (int i = 0; i < newTrms.Count; i++)
            {
                targetCursors[i].transform.position = startPos.transform.position;
                targetCursors[i].DOFade(1f, 0.2f).ToUniTask().Forget();
                targetCursors[i].transform.DOMove(newTrms[i].position, 0.5f).SetEase(Ease.OutCubic).ToUniTask().Forget();
            }
            await UniTask.Delay(500);
        }
    }
}