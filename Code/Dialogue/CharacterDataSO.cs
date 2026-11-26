using Code.Setting;
using GSheetConv.Runtime;
using UnityEngine;

namespace Code.Dialogue
{
    [CreateAssetMenu(fileName = "CharacterData", menuName = "SO/Dialogue/Character Data", order = 0)]
    public class CharacterDataSO : ScriptableObject
    {
        [field : SerializeField] public string characterId{ get; private set; }
        [field : SerializeField] public Sprite Sprite { get; private set; }
        [field : SerializeField] public bool IsFacingLeft { get; private set; }
        public string CharacterName { get; private set; }

        public CharacterDataSO GetData(CSVItemSO csv, LanguageType language)
        {
            CharacterName = LocalizationService.GetSheetValue(csv, characterId, language);
            return this;
        }
    }
}
