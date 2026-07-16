using System;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace EmptyHouseGames.EasyLocalization
{
    public enum ELanguage
    {
        None,
        English,
        Japanese,
        TraditionalChinese,
        SimplifiedChinese,
        Turkish,
        Spanish,
    }
    
    [Serializable]
    public struct FText
    {
        [SerializeField] private string key;
        #if UNITY_EDITOR
        [SerializeField] private EHLocalizationTable table;
        #endif
        [SerializeField] private int keyHash;
        [SerializeField] private int tableHash;

        public FText(string key, int tableHash)
        {
            this.key = key;
            keyHash = key.GetHashCode();
            #if UNITY_EDITOR
            table = null;
            #endif
            this.tableHash = tableHash;
        }

        public bool IsValid() => keyHash != 0 && tableHash != 0;

        public static bool IsNullOrInvalid(FText text)
        {
            return !text.IsValid();
        }

        public override string ToString()
        {
            EHLocalizationTable table = EHLocalizationManager.Instance.GetLocalizationTableByHash(tableHash);
            if (!table)
            {
                return key;
            }
            return base.ToString();
        }

        public override int GetHashCode()
        {
            return keyHash;
        }
    }
    
    #if UNITY_EDITOR
    [CustomPropertyDrawer(typeof(FText))]
    public class FTextPropertyDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            label = EditorGUI.BeginProperty(position, label, property);

            SerializedProperty tableAsset = property.FindPropertyRelative("table");
            SerializedProperty tableHash = property.FindPropertyRelative("tableHash");
            SerializedProperty keyString = property.FindPropertyRelative("key");
            SerializedProperty keyHash = property.FindPropertyRelative("keyHash");
            
            position = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), label);
            EHLocalizationTable table = null;
            if (tableAsset != null)
            {
                table = tableAsset.objectReferenceValue as EHLocalizationTable;
                if (table)
                {
                    position.width /= 2f;
                }
                tableAsset.objectReferenceValue = EditorGUI.ObjectField(position, tableAsset.objectReferenceValue,
                    typeof(EHLocalizationTable), false);
                if (tableAsset.objectReferenceValue != null)
                {
                    tableHash.intValue = ((EHLocalizationTable) tableAsset.objectReferenceValue).GetHashCode();
                }
            }
            
            if (keyString != null)
            {
                if (table)
                {
                    position.position += new Vector2(position.width + 5, 0);
                    if (table.EDITORONLY_Entries.Length == 0)
                    {
                        EditorGUI.PropertyField(position, keyString);
                        keyHash.intValue = !string.IsNullOrEmpty(keyString.stringValue)
                            ? keyString.stringValue.GetHashCode()
                            : 0;
                    }
                    else
                    {
                        int currentIndex = 0;
                        string[] dropDown = new string[table.EDITORONLY_Entries.Length];
                        if (string.IsNullOrEmpty(keyString.stringValue))
                        {
                            keyString.stringValue = dropDown[0];
                            keyHash.intValue = keyString.stringValue.GetHashCode();
                        }
                        for (int i = 0; i < table.EDITORONLY_Entries.Length; ++i)
                        {
                            if (table.EDITORONLY_Entries[i].key == keyString.stringValue)
                                currentIndex = i;
                            dropDown[i] = table.EDITORONLY_Entries[i].key;
                        }
                        EditorGUI.BeginChangeCheck();
                        int newIndex = EditorGUI.Popup(position, currentIndex, dropDown);
                        if (EditorGUI.EndChangeCheck())
                        {
                            keyString.stringValue = dropDown[newIndex];
                            keyHash.intValue = keyString.stringValue.GetHashCode();
                        }
                    }
                }
            }
            EditorGUI.EndProperty();
        }
    }
    #endif
}