using UnityEngine;
using UnityEngine.UI;
using TMPro;
using I18nTemplate;

namespace I18nTemplate
{
    /// <summary>
    /// Template UI component for language selection dropdown.
    /// Drop this script on any TMP_Dropdown to automatically populate it with available languages.
    /// Automatically handles font switching and maintains selection state.
    /// </summary>
    [RequireComponent(typeof(TMP_Dropdown))]
    public class I18nLanguageDropdown : MonoBehaviour
    {
        [Header("Configuration")]
        [Tooltip("Show language codes alongside display names (e.g., 'English (EN)')")]
        [SerializeField] private bool showLanguageCodes = false;
        
        [Tooltip("Apply font changes to this dropdown automatically")]
        [SerializeField] private bool applyFontChanges = true;
        
        private TMP_Dropdown dropdown;
        private I18nTemplateManager i18nManager;
        
        void Start()
        {
            dropdown = GetComponent<TMP_Dropdown>();
            
            // Wait for I18nTemplateManager to initialize
            StartCoroutine(WaitForI18nManager());
        }
        
        void OnDestroy()
        {
            // Clean up event subscriptions
            if (I18nTemplateManager.OnLanguageChanged != null)
                I18nTemplateManager.OnLanguageChanged -= OnLanguageChanged;
            
            if (I18nTemplateManager.OnFontChanged != null && applyFontChanges)
                I18nTemplateManager.OnFontChanged -= OnFontChanged;
        }
        
        private System.Collections.IEnumerator WaitForI18nManager()
        {
            // Wait until I18nTemplateManager is available
            while (I18nTemplateManager.Instance == null)
            {
                yield return null;
            }
            
            i18nManager = I18nTemplateManager.Instance;
            InitializeDropdown();
            SetupEventListeners();
            UpdateDropdownSelection();
        }
        
        /// <summary>
        /// Initialize dropdown with all supported languages
        /// </summary>
        private void InitializeDropdown()
        {
            dropdown.options.Clear();
            
            foreach (SystemLanguage language in I18nTemplateManager.SupportedLanguages)
            {
                string displayName = I18nTemplateManager.GetLanguageDisplayName(language);
                string langCode = I18nTemplateManager.GetLanguageCode(language);
                
                string optionText = showLanguageCodes ? $"{displayName} ({langCode})" : displayName;
                dropdown.options.Add(new TMP_Dropdown.OptionData(optionText));
            }
            
            dropdown.RefreshShownValue();
        }
        
        /// <summary>
        /// Set up event listeners for dropdown and language manager
        /// </summary>
        private void SetupEventListeners()
        {
            // Listen to dropdown selection changes
            dropdown.onValueChanged.AddListener(OnDropdownValueChanged);
            
            // Listen to language manager events
            I18nTemplateManager.OnLanguageChanged += OnLanguageChanged;
            
            if (applyFontChanges)
            {
                I18nTemplateManager.OnFontChanged += OnFontChanged;
            }
        }
        
        /// <summary>
        /// Handle dropdown selection change
        /// </summary>
        private void OnDropdownValueChanged(int selectedIndex)
        {
            if (selectedIndex >= 0 && selectedIndex < I18nTemplateManager.SupportedLanguages.Length)
            {
                SystemLanguage selectedLanguage = I18nTemplateManager.SupportedLanguages[selectedIndex];
                i18nManager.CurrentLanguage = selectedLanguage;
            }
        }
        
        /// <summary>
        /// Handle language change from external sources
        /// </summary>
        private void OnLanguageChanged()
        {
            UpdateDropdownSelection();
        }
        
        /// <summary>
        /// Handle font change for the current language
        /// </summary>
        private void OnFontChanged()
        {
            if (i18nManager == null) return;
            
            TMP_FontAsset currentFont = i18nManager.CurrentFont;
            if (currentFont != null)
            {
                // Update dropdown's caption text font
                if (dropdown.captionText != null)
                {
                    dropdown.captionText.font = currentFont;
                }
                
                // Update dropdown item template font
                if (dropdown.itemText != null)
                {
                    dropdown.itemText.font = currentFont;
                }
                
                // Also update the label if it exists
                Transform label = dropdown.transform.Find("Label");
                if (label != null)
                {
                    TextMeshProUGUI labelText = label.GetComponent<TextMeshProUGUI>();
                    if (labelText != null)
                    {
                        labelText.font = currentFont;
                    }
                }
            }
        }
        
        /// <summary>
        /// Update dropdown selection to match current language
        /// </summary>
        private void UpdateDropdownSelection()
        {
            if (i18nManager == null) return;
            
            SystemLanguage currentLanguage = i18nManager.CurrentLanguage;
            int languageIndex = System.Array.IndexOf(I18nTemplateManager.SupportedLanguages, currentLanguage);
            
            if (languageIndex >= 0 && languageIndex < dropdown.options.Count)
            {
                dropdown.SetValueWithoutNotify(languageIndex);
            }
        }
        
        /// <summary>
        /// Public method to manually refresh the dropdown
        /// </summary>
        public void RefreshDropdown()
        {
            if (i18nManager != null)
            {
                InitializeDropdown();
                UpdateDropdownSelection();
            }
        }
    }
}