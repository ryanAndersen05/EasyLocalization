using EmptyHouseGames.EasyLocalization;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    [CustomEditor(typeof(EHLocalizationTable))]
    public class EHLocalizationTableEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            if (GUILayout.Button("Export JSON"))
            {
                ExportJsonTable();
            }
        }

        private void ExportJsonTable()
        {
            EHLocalizationTable table = target as EHLocalizationTable;
            if (table)
            {
                table.ExportJSONFiles();
            }
            Debug.Log("ExportJsonTable() - Successfully Completed Export");
        }
    }
}