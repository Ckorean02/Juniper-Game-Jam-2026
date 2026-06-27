using UnityEngine;
using UnityEditor;
using TMPro;

public class FontReplacer : EditorWindow
{
    public TMP_FontAsset targetFont;

    [MenuItem("Tools/Replace All Game Fonts")]
    public static void ShowWindow()
    {
        GetWindow<FontReplacer>("Font Replacer");
    }

    void OnGUI()
    {
        GUILayout.Label("Replace All TMP Fonts in Project", EditorStyles.boldLabel);
        targetFont = (TMP_FontAsset)EditorGUILayout.ObjectField("New Font Asset", targetFont, typeof(TMP_FontAsset), false);

        if (GUILayout.Button("Swap Fonts Everywhere"))
        {
            if (targetFont == null) return;

            // Find all TextMeshPro components in all prefabs/assets
            TextMeshProUGUI[] allTexts = Resources.FindObjectsOfTypeAll<TextMeshProUGUI>();
            int count = 0;

            foreach (TextMeshProUGUI textComp in allTexts)
            {
                textComp.font = targetFont;
                EditorUtility.SetDirty(textComp);
                count++;
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"Successfully replaced fonts on {count} text objects!");
        }
    }
}