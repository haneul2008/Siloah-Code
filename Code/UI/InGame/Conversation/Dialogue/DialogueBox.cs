using System;
using Code.Dialogue;
using EasyTextEffects;
using TMPro;
using UnityEngine;

namespace Code.UI.InGame.Conversation.Dialogue
{
    public class DialogueBox : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI dialogueText;
        [SerializeField] private TextEffect textEffect;
        [Header("Character")]
        [SerializeField] private DialogueCharacter leftCharacter;
        [SerializeField] private DialogueCharacter rightCharacter;

        private const int LeftIdx = 0; 
        private const int RightIdx = 1;

        public Action OnTextEffectEnded;

        public void ResetDialogue()
        {
            leftCharacter.ResetCharacter();
            rightCharacter.ResetCharacter();
        }

        public void SetDialogue(string text, CharacterDataSO chData, int side)
        {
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