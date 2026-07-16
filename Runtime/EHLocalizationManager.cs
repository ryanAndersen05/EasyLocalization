using System;
using System.Collections.Generic;
using UnityEngine;

namespace EmptyHouseGames.EasyLocalization
{
    public class EHLocalizationManager : MonoBehaviour
    {
        private static EHLocalizationManager instance;

        public static EHLocalizationManager Instance
        {
            get
            {
                if (instance) return instance;
                instance = GameObject.FindAnyObjectByType<EHLocalizationManager>();
                return instance;
            }
        }

        [SerializeField] private ELanguage defaultLanguage;
        [SerializeField] private EHLocalizationTable[] localizationTables = Array.Empty<EHLocalizationTable>();
        private ELanguage currentLanguage;
        private Dictionary<int, EHLocalizationTable> tableDictionary;
        
        private void Awake()
        {
            if (instance)
            {
                return;
            }
            instance = this;

            tableDictionary = new Dictionary<int, EHLocalizationTable>();
            foreach (EHLocalizationTable localizationTable in localizationTables)
            {
                tableDictionary.Add(localizationTable.GetHashCode(), localizationTable);
                if (localizationTable.DefaultBeginLoaded)
                {
                    LoadTable(localizationTable);
                }
            }
        }

        public void LoadTable(EHLocalizationTable table)
        {
            if (!table)
            {
                Debug.LogWarning("LoadTable() - Invalid table");
                return;
            }
            if (tableDictionary.ContainsKey(table.GetHashCode()))
            {
                return;
            }

            EHLocalizationTable tableInstance = Instantiate(table);
            tableInstance.SetLanguage(currentLanguage);
        }

        public void UnloadLocalizationTable(EHLocalizationTable table)
        {
            if (!table)
            {
                Debug.LogWarning(("UnloadTable() - Invalid Table"));
                return;
            }
            if (!tableDictionary.ContainsKey(table.GetHashCode()))
            {
                return;
            }

            EHLocalizationTable tableInstance = tableDictionary[table.GetHashCode()];
            tableDictionary.Remove(table.GetHashCode());
            Destroy(tableInstance);
        }

        public EHLocalizationTable GetLocalizationTableByHash(int hashCode)
        {
            if (hashCode == 0) return null;
            
            EHLocalizationTable table = tableDictionary.GetValueOrDefault(hashCode, null);
            if (!table)
            {
                Debug.LogWarning("GetLocalizationTableByHash() - Could not find table. Perhaps you haven't loaded the table yet...");
                return null;
            }

            return table;
        }
    }
}