using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.Editor
{
    public class FontModifier : EditorWindow
    {
        [SerializeField] private GameObject root;
        [SerializeField] private List<FontModifierData> fontModifiers = new List<FontModifierData>();

        private readonly Dictionary<Text, Font> _originalTextFonts = new Dictionary<Text, Font>();
        private readonly Dictionary<TMP_Text, TMP_FontAsset> _originalTmpFonts = new Dictionary<TMP_Text, TMP_FontAsset>();

        [MenuItem("Tools/UI/Font Modifier")]
        public static void Open()
        {
            GetWindow<FontModifier>("Font Modifier");
        }

        private void OnGUI()
        {
            EditorGUI.BeginChangeCheck();
            var newRoot = (GameObject)EditorGUILayout.ObjectField("Root", root, typeof(GameObject), true);
            if (EditorGUI.EndChangeCheck())
            {
                root = newRoot;
                ClearState();
            }

            using (new EditorGUI.DisabledScope(root == null))
            {
                if (GUILayout.Button("Load all fonts"))
                    LoadAllFonts();

                if (GUILayout.Button("Modify all fonts"))
                    ModifyAllFonts();
            }

            using (new EditorGUI.DisabledScope(!HasRollbackData()))
            {
                if (GUILayout.Button("Rollback all fonts"))
                    RollbackAllFonts();
            }

            EditorGUILayout.Space();

            foreach (var modifier in fontModifiers)
            {
                EditorGUILayout.BeginHorizontal();
                var oldLabelWidth = EditorGUIUtility.labelWidth;
                EditorGUIUtility.labelWidth = 30f;
                var fontType = modifier.isTmpFont ? typeof(TMP_FontAsset) : typeof(Font);
                using (new EditorGUI.DisabledScope(true))
                {
                    EditorGUILayout.ObjectField("From", modifier.previousFont, fontType, false);
                }
                modifier.modifiedFont = EditorGUILayout.ObjectField("To", modifier.modifiedFont, fontType, false);
                EditorGUIUtility.labelWidth = oldLabelWidth;
                EditorGUILayout.EndHorizontal();
            }
        }

        #region Loading

        public void LoadAllFonts()
        {
            if (root == null)
                return;

            var texts = root.GetComponentsInChildren<Text>(true);
            var tmpTexts = root.GetComponentsInChildren<TMP_Text>(true);

            ClearState();
            CacheOriginalFonts(texts, tmpTexts);

            foreach (var text in texts)
                AddTextFont(text);
            foreach (var text in tmpTexts)
                AddTmpFont(text);
        }

        private void AddTextFont(Text target)
        {
            var modifier = FindOrCreateModifier(false, target.font);
            modifier.texts.Add(target);
        }

        private void AddTmpFont(TMP_Text target)
        {
            var modifier = FindOrCreateModifier(true, target.font);
            modifier.tmpTexts.Add(target);
        }

        private FontModifierData FindOrCreateModifier(bool isTmpFont, UnityEngine.Object font)
        {
            foreach (var modifier in fontModifiers)
            {
                if (modifier.isTmpFont == isTmpFont && modifier.previousFont == font)
                    return modifier;
            }

            var newModifier = new FontModifierData
            {
                isTmpFont = isTmpFont,
                previousFont = font,
                modifiedFont = font,
                texts = new List<Text>(),
                tmpTexts = new List<TMP_Text>()
            };
            fontModifiers.Add(newModifier);
            return newModifier;
        }

        #endregion

        #region Modifying

        public void ModifyAllFonts()
        {
            foreach (var modifier in fontModifiers)
                ModifyFont(modifier);
        }

        public void RollbackAllFonts()
        {
            foreach (var entry in _originalTextFonts)
            {
                if (entry.Key == null)
                    continue;

                Undo.RecordObject(entry.Key, "Rollback UI Font");
                entry.Key.font = entry.Value;
                EditorUtility.SetDirty(entry.Key);
            }

            foreach (var entry in _originalTmpFonts)
            {
                if (entry.Key == null)
                    continue;

                Undo.RecordObject(entry.Key, "Rollback UI TMP Font");
                entry.Key.font = entry.Value;
                EditorUtility.SetDirty(entry.Key);
            }

            LoadAllFonts();
        }

        private void ModifyFont(FontModifierData modifier)
        {
            foreach (var text in modifier.texts)
            {
                if (text == null)
                    continue;

                Undo.RecordObject(text, "Modify UI Font");
                text.font = modifier.modifiedFont as Font;
                EditorUtility.SetDirty(text);
            }

            foreach (var text in modifier.tmpTexts)
            {
                if (text == null)
                    continue;

                Undo.RecordObject(text, "Modify UI TMP Font");
                text.font = modifier.modifiedFont as TMP_FontAsset;
                EditorUtility.SetDirty(text);
            }

            modifier.previousFont = modifier.modifiedFont;
        }

        private void ClearState()
        {
            fontModifiers.Clear();
            _originalTextFonts.Clear();
            _originalTmpFonts.Clear();
        }

        private void CacheOriginalFonts(Text[] texts, TMP_Text[] tmpTexts)
        {
            foreach (var text in texts)
            {
                if (text != null && !_originalTextFonts.ContainsKey(text))
                    _originalTextFonts.Add(text, text.font);
            }

            foreach (var text in tmpTexts)
            {
                if (text != null && !_originalTmpFonts.ContainsKey(text))
                    _originalTmpFonts.Add(text, text.font);
            }
        }

        private bool HasRollbackData()
        {
            return _originalTextFonts.Count > 0 || _originalTmpFonts.Count > 0;
        }

        #endregion
    }

    [Serializable]
    public class FontModifierData
    {
        public bool isTmpFont;
        public UnityEngine.Object previousFont;
        public UnityEngine.Object modifiedFont;
        [HideInInspector] public List<Text> texts;
        [HideInInspector] public List<TMP_Text> tmpTexts;
    }
}
