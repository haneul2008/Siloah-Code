using System;
using Code.Dialogue;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using EasyTextEffects;
using TMPro;
using UnityEngine;

namespace Code.UI.InGame.Conversation.Dialogue
{
    public class DialogueBox : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI dialogueText;
        [SerializeField] private UIViewElement element;
        [SerializeField] private TextEffect textEffect;
        [Header("Character")] [SerializeField] private DialogueCharacter leftCharacter;
        [SerializeField] private DialogueCharacter rightCharacter;

        private const int LeftIdx = 0;
        private const int RightIdx = 1;

        public Action OnTextEffectEnded;

        public void ResetDialogue()
        {
            textEffect.StopAllEffects();
            // dialogueTextElement.AddState(UIStringKeys.HideTextKey, 100).Forget();
            nameText.text = string.Empty;
            dialogueText.text = string.Empty;
            leftCharacter.ResetCharacter();
            rightCharacter.ResetCharacter();
        }

        public async UniTask SetDialogue(string text, CharacterDataSO chData, int side)
        {
            if (dialogueText.text != string.Empty)
                element.PlayEffect(UIStringKeys.EffectKey).Forget();
            nameText.text = chData.CharacterName;
            dialogueText.text = text;
            switch (side)
            {
                case LeftIdx:
                    leftCharacter.SetCharacter(chData);
                    break;
                case RightIdx:
                    rightCharacter.SetCharacter(chData);
                    break;
            }

            textEffect.Refresh();
        }

        public void SkipText()
        {
            textEffect.StopAllEffects();
            EndDialogue();
        }

        public void TextEffectEnded()
        {
            EndDialogue();
        }

        private void EndDialogue()
        {
            OnTextEffectEnded?.Invoke();
        }
    }
}