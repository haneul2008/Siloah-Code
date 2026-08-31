using Code.UI.InputBind;
using UnityEditor;
using UnityEngine;

namespace Code.UI.InputBind.Editor
{
    [CustomPropertyDrawer(typeof(IconData))]
    public class IconDataPropertyDrawer : PropertyDrawer
    {
        private const float PreviewSize = 64f;
        private const float Spacing = 4f;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            var keyNameProperty = property.FindPropertyRelative("keyName");
            var spriteProperty = property.FindPropertyRelative("sprite");
            var sprite = spriteProperty.objectReferenceValue as Sprite;

            position = EditorGUI.IndentedRect(position);

            var previousIndentLevel = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;

            var headerRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
            var headerName = string.IsNullOrWhiteSpace(keyNameProperty.stringValue)
                ? label.text
                : keyNameProperty.stringValue;
            EditorGUI.LabelField(headerRect, headerName, EditorStyles.boldLabel);

            var keyNameRect = new Rect(
                position.x,
                headerRect.yMax + Spacing,
                position.width,
                EditorGUIUtility.singleLineHeight);
            EditorGUI.PropertyField(keyNameRect, keyNameProperty, new GUIContent("Name"));

            var previewRect = new Rect(
                position.x,
                keyNameRect.yMax + Spacing,
                PreviewSize,
                PreviewSize);
            var spriteFieldRect = new Rect(
                position.x,
                previewRect.yMax + Spacing,
                position.width,
                EditorGUIUtility.singleLineHeight);

            DrawSpritePreview(previewRect, sprite);
            EditorGUI.PropertyField(spriteFieldRect, spriteProperty, GUIContent.none);

            EditorGUI.indentLevel = previousIndentLevel;
            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUIUtility.singleLineHeight * 3f + PreviewSize + Spacing * 4f;
        }

        private static void DrawSpritePreview(Rect rect, Sprite sprite)
        {
            GUI.Box(rect, GUIContent.none, EditorStyles.helpBox);

            if (sprite == null)
            {
                DrawCenteredMiniLabel(rect, "No Sprite");
                return;
            }

            var texture = sprite.texture;

            if (texture == null)
            {
                DrawCenteredMiniLabel(rect, "No Preview");
                return;
            }

            var paddedRect = new Rect(rect.x + 3f, rect.y + 3f, rect.width - 6f, rect.height - 6f);
            if (TryDrawSpriteTexture(paddedRect, sprite, texture))
                return;

            var previewTexture = AssetPreview.GetAssetPreview(sprite)
                ?? AssetPreview.GetMiniThumbnail(sprite) as Texture2D;

            if (previewTexture == null)
            {
                DrawCenteredMiniLabel(rect, "No Preview");
                return;
            }

            GUI.DrawTexture(paddedRect, previewTexture, ScaleMode.ScaleToFit, true);
        }

        private static void DrawCenteredMiniLabel(Rect rect, string text)
        {
            var previousAlignment = EditorStyles.miniLabel.alignment;
            EditorStyles.miniLabel.alignment = TextAnchor.MiddleCenter;
            EditorGUI.LabelField(rect, text, EditorStyles.miniLabel);
            EditorStyles.miniLabel.alignment = previousAlignment;
        }

        private static Rect GetAspectFitRect(Rect rect, float aspect)
        {
            if (aspect <= 0f)
                return rect;

            var rectAspect = rect.width / rect.height;
            if (rectAspect > aspect)
            {
                var width = rect.height * aspect;
                return new Rect(rect.x + (rect.width - width) * 0.5f, rect.y, width, rect.height);
            }

            var height = rect.width / aspect;
            return new Rect(rect.x, rect.y + (rect.height - height) * 0.5f, rect.width, height);
        }

        private static bool TryDrawSpriteTexture(Rect rect, Sprite sprite, Texture2D texture)
        {
            try
            {
                var spriteRect = sprite.textureRect;
                if (spriteRect.width <= 0f || spriteRect.height <= 0f)
                    return false;

                var fittedRect = GetAspectFitRect(rect, spriteRect.width / spriteRect.height);
                var textureCoordinates = new Rect(
                    spriteRect.x / texture.width,
                    spriteRect.y / texture.height,
                    spriteRect.width / texture.width,
                    spriteRect.height / texture.height);

                GUI.DrawTextureWithTexCoords(fittedRect, texture, textureCoordinates, true);
                return true;
            }
            catch (UnityException)
            {
                return false;
            }
        }
    }
}
