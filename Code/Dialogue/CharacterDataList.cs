using System.Collections.Generic;
using System.Linq;
using Code.Setting;
using GSheetConv.Runtime;
using UnityEngine;

namespace Code.Dialogue
{
    [CreateAssetMenu(fileName = "CharacterDataList", menuName = "SO/Dialogue/Character Data List", order = 0)]
    public class CharacterDataList : ScriptableObject
    {
        [SerializeField] private List<CharacterDataSO> characters;
        [SerializeField] private CSVItemSO characterSheet;
        private Dictionary<string, CharacterDataSO> _characterDict;

        public CharacterDataSO GetCharacter(string id, LanguageType language)
        {
            if (_characterDict == null) _characterDict = characters.ToDictionary(x => x.characterId);
            if (_characterDict.TryGetValue(id, out var data))
            {
                return data.GetData(characterSheet, language);
            }

            Debug.Log($"[CharacterDataList] Character not found: {id}");
            return null;
        }
    }
}
