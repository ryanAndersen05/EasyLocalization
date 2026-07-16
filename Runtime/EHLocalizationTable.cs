using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace EmptyHouseGames.EasyLocalization
{
    [Serializable]
    public struct FLocalizationEntry
    {
        public string key;
        public string value;
        #if UNITY_EDITOR
        public string notes;
        #endif
    }
    
    [Serializable]
    struct FLocalizedJSON
    {
        public FLocalizationEntry[] entries;
    }
    
    [CreateAssetMenu(menuName = "Localization/LocalizationTable",fileName = "LocalizationTable", order = 0)]
    public class EHLocalizationTable : ScriptableObject
    {
        private static readonly string LocalizationPath = Path.Join("Assets", "Resources", "Localization");
        #if UNITY_EDITOR
        [SerializeField] private FLocalizationEntry[] entries = Array.Empty<FLocalizationEntry>();
        public FLocalizationEntry[] EDITORONLY_Entries => entries;
        #endif
        [SerializeField] private bool defaultBeginLoaded;
        public bool DefaultBeginLoaded => defaultBeginLoaded;
        public bool IsLoaded { get; private set; }

        private Dictionary<int, string> value;
        private ELanguage currentLanguage = ELanguage.None;

        private void Awake()
        {
            value = new Dictionary<int, string>();
        }

        public void SetLanguage(ELanguage language)
        {
            if (currentLanguage == language) return;
            value.Clear();
            
        }
        
        #if UNITY_EDITOR
        public void ExportJSONFiles()
        {
            FLocalizedJSON defaultJson = new FLocalizedJSON()
            {
                entries = entries,
            };
            
            ExportTableByPath(defaultJson, GetPathByLanguage(ELanguage.English));
            // ExportForeignTable(defaultJson, ELanguage.Japanese);
            // ExportForeignTable(defaultJson, ELanguage.Spanish);
            // ExportForeignTable(defaultJson, ELanguage.Turkish);
        }

        private void ExportForeignTable(FLocalizedJSON defaultJson, ELanguage language)
        {
            string foreignTablePath = GetPathByLanguage(language);
            FLocalizedJSON foreignJsonValue = ImportJsonByPath(foreignTablePath);
            Dictionary<FText, FLocalizationEntry> localizationEntries = new Dictionary<FText, FLocalizationEntry>();

            if (foreignJsonValue.entries != null)
            {
                foreach (FLocalizationEntry entry in foreignJsonValue.entries)
                {
                    FText text = new FText(entry.key, GetHashCode());
                    if (text.IsValid())
                    {
                        localizationEntries.Add(text, entry);
                    }
                }    
            }
            

            List<FLocalizationEntry> newLanguageEntries = new List<FLocalizationEntry>();
            foreach (FLocalizationEntry entry in defaultJson.entries)
            {
                FText text = new FText(entry.key, GetHashCode());
                newLanguageEntries.Add(localizationEntries.GetValueOrDefault(text, entry));
            }

            ExportTableByPath(new FLocalizedJSON()
            {
                entries = newLanguageEntries.ToArray()
            }, foreignTablePath);
        }

        private void ExportTableByPath(FLocalizedJSON jsonEntry, string path)
        {
            string fullPath = Path.GetFullPath(path);
            if (string.IsNullOrEmpty(path))
            {
                Debug.LogWarning("ExportTableByPath() - Invalid path. Can not save json file");
                return;
            }
            string directory = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string fileToJson = JsonUtility.ToJson(jsonEntry, true);

            try
            {
                StreamWriter sw = File.CreateText(fullPath);
                sw.Write(fileToJson);
                sw.Close();
                sw.Dispose();
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }
        #endif
        
        private FLocalizedJSON ImportJsonByPath(string path)
        {
            TextAsset jsonAsset = Resources.Load<TextAsset>(path);
            if (!jsonAsset)
            {
                return new FLocalizedJSON()
                {
                    entries = Array.Empty<FLocalizationEntry>()
                };
            }
            Resources.UnloadAsset(jsonAsset);
            return JsonUtility.FromJson<FLocalizedJSON>(jsonAsset.text);
        }
        
        #region override functions
        public override int GetHashCode()
        {
            return name.GetHashCode();
        }
        #endregion
        

        private static string GetExtensionByLanguage(ELanguage language)
        {
            switch (language)
            {
                case ELanguage.English: return "_en";
                case ELanguage.Japanese: return "_jp";
                case ELanguage.TraditionalChinese: return "_ct";
                case ELanguage.Turkish: return "_tr";
                case ELanguage.Spanish: return "_es";
            }

            Debug.LogWarning($"GetExtensionByLanguage() - No valid language found: {language}");
            return null;
        }

        private static string GetFolderByLanguage(ELanguage language)
        {
            switch (language)
            {
                case ELanguage.English: return "English";
                case ELanguage.Japanese: return "Japanese";
                case ELanguage.Spanish: return "Spanish";
                case ELanguage.Turkish: return "Turkish";
                case ELanguage.TraditionalChinese: return "Chinese";
                default:
                    Debug.LogWarning($"GetFolderByLanguage() - Invalid language {language}");
                    return null; 
            }
        }

        private string GetPathByLanguage(ELanguage language)
        {
            string extension = GetExtensionByLanguage(language);
            string folder = GetFolderByLanguage(language);
            if (string.IsNullOrEmpty(extension) || string.IsNullOrEmpty(folder))
            {
                Debug.LogError("GetJsonFileNameForLanguage() - Invalid language");
                return null;
            }

            return Path.Join(LocalizationPath, folder, $"{name}{extension}.json");
        }
    }
}