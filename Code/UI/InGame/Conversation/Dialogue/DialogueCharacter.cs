using Code.Dialogue;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Conversation.Dialogue
{
    public class DialogueCharacter : MonoBehaviour
    {
        [SerializeField] private Image image;
        [SerializeField] private UIViewElement element;
        [SerializeField] private bool isRightSide;


        public async void ResetCharacter()
        {
            await element.RemoveState(UIStringKeys.ShowKey);
            image.sprite = null;
        }

        public void SetCharacter(CharacterDataSO characterData)
        {
            if (characterData == null || characterData.Sprite == null)
            {
                ResetCharacter();
                return;
            }

            image.sprite = characterData.Sprite;
            if (isRightSide == characterData.IsFacingLeft) element.RemoveState(UIStringKeys.FlipKey).Forget();
            else element.AddState(UIStringKeys.FlipKey).Forget();
            element.AddState(UIStringKeys.ShowKey).Forget();
        }
    }
}