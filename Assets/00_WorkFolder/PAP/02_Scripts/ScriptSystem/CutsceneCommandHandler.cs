using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Febucci.UI;
using MainSystems.ScriptSystem;
using MainSystems.ScriptSystem.Graph;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MainSystems.WriteSystem
{
    public class CutsceneCommandHandler : MonoBehaviour
    {

        [Header("References")] 
        public TextMeshProUGUI nameText;
        public TypewriterByCharacter writer;
        [SerializeField] private Transform targetParent;
        [SerializeField] private RectTransform cutscenePanel;
        
        [Header("Data")]
        public Dictionary<int, GameObject> Objects = new Dictionary<int, GameObject>();

        private IEnumerator<Command> _currentSequence;
        private bool _completed = true;
        private Vector3 openPosition;
        private Vector3 closedPosition;
        public Action OnEndCutscene;

        private void Awake()
        {
            writer.onTextShowed.AddListener(HandleOnTextShowed);
            
        }

        private void OnDestroy()
        {
            writer.onTextShowed.RemoveListener(HandleOnTextShowed);
        }

        public void StartCutscene(CutsceneGraph graph)
        {
            List<Command> commands = graph.BuildCommands();
            _currentSequence = commands.GetEnumerator();
            openPosition = cutscenePanel.position;
            closedPosition = openPosition - new Vector3(0, cutscenePanel.rect.height, 0);
            NextScript().Forget();
        }

        private void Update()
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                NextScript().Forget();
            }
        }
        
        private async UniTaskVoid NextScript()
        {
            if (_currentSequence == null) return;
            if (_completed)
            {
                _completed = false;
                await NextSequence();
            }
            else
            {
                writer.SkipTypewriter();
            }
        }

        public async UniTask NextSequence()
        {
            if (!_currentSequence.MoveNext()) return;
            Command command = _currentSequence.Current;
            await command.CommandData.ExecuteAsync(this, command.Info, this.destroyCancellationToken);
        }

        private async void HandleOnTextShowed()
        {
            await UniTask.Delay(200,cancellationToken: destroyCancellationToken);
            _completed = true;
        }

        public GameObject AddObject(GameObject obj, int index)
        {
            GameObject targetObj = Instantiate(obj, targetParent);
            Objects.Add(index, targetObj);
            return obj;
        }

        public void RemoveObject(int index)
        {
            Destroy(Objects[index]);
            Objects[index] = null;
        }

        public void OpenDialogue()
        {
            cutscenePanel.DOAnchorPos(openPosition, 1f);
        }

        public void CloseDialogue()
        {
            cutscenePanel.DOAnchorPos(closedPosition, 1f);
        }
    }
}
