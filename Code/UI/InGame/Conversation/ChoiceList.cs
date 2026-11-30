using System;
using System.Collections.Generic;
using Code.UI.InGame.CustomElements.Navigation;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using Input;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Conversation
{
    public class ChoiceList : MonoBehaviour
    {
        [SerializeField] private UIViewElement element;
        [SerializeField] private GameObject choicePrefab;
        [SerializeField] private UIInputSO uiInput;
        [SerializeField] private GameObject nextImage;
        [SerializeField] private CustomVerticalSlotList slotList;
        private List<Choice> _choices = new List<Choice>();
        private bool _choosing = false;
        public Action<int> ChoicePressed;
        public Action SkipPressed;

        public Selectable DefaultSelectable
        {
            get
            {
                return _choosing ? _choices[0].Pointer : null;
            }
        }

        public void ReadyForEnd()
        {
            foreach (var c in _choices)
                c.gameObject.SetActive(false);
            element.RemoveState(UIStringKeys.ShowKey).Forget();
            uiInput.OnSubmitPressed -= HandleNext;
            uiInput.OnSubmitPressed -= HandleSkip;
            uiInput.OnSubmitPressed += HandleSkip;
            nextImage.SetActive(false);
        }

        public async void SetChoiceList(string[] choices)
        {
            uiInput.OnSubmitPressed -= HandleSkip;
            if (await UniTask.NextFrame(cancellationToken: destroyCancellationToken).SuppressCancellationThrow() || this == null)
                return;

            if (choices == null || choices.Length == 0)
            {
                uiInput.OnSubmitPressed -= HandleNext;
                uiInput.OnSubmitPressed += HandleNext;
                nextImage.SetActive(true);
                return;
            }

            for (int i = 0; i < choices.Length; i++)
            {
                if (_choices.Count <= i)
                {
                    var nc = Instantiate(choicePrefab, transform).GetComponent<Choice>();
                    nc.transform.rotation = transform.rotation;
                    _choices.Add(nc);
                    slotList.AddedChild(nc.Slot);
                    nc.Initialize();
                    nc.OnPressed += HandlePressed;
                }

                _choices[i].gameObject.SetActive(true);
                _choices[i].SetText(choices[i], i);
            }

            element.AddState(UIStringKeys.ShowKey).Forget();
            _choosing = true;
            _choices[0].Pointer.Select();
        }

        public void ClearChoiceList()
        {
            uiInput.OnSubmitPressed -= HandleNext;
            uiInput.OnSubmitPressed -= HandleSkip;
            _choosing = false;
            nextImage.SetActive(false);
        }

        private void OnDestroy()
        {
            if (uiInput == null) return;
            uiInput.OnSubmitPressed -= HandleNext;
            uiInput.OnSubmitPressed -= HandleSkip;
        }

        private void HandleSkip()
        {
            _choosing = false;
            SkipPressed?.Invoke();
        }

        private void HandleNext()
        {
            _choosing = false;
            ChoicePressed?.Invoke(0);
        }

        private void HandlePressed(int obj)
        {
            _choosing = false;
            ChoicePressed?.Invoke(obj);
        }
    }
}
