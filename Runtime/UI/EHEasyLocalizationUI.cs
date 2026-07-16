using UnityEngine;
using TMPro;


namespace EmptyHouseGames.EasyLocalization.UI
{
    [RequireComponent(typeof(TMP_Text))]
    public class EHEasyLocalizationUI : MonoBehaviour
    {
        [SerializeField] private FText defaultText;
        private TMP_Text textField;


        private void Awake()
        {
            
        }

        public void SetText(FText text)
        {
            
        }
    }
}