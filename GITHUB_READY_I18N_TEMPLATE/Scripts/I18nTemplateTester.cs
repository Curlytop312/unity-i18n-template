using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using I18nTemplate;

namespace I18nTemplate
{
    /// <summary>
    /// Template testing script for i18n system.
    /// Demonstrates all features and validates functionality across all 15 supported languages.
    /// Includes UI controls and debug information for easy testing.
    /// </summary>
    public class I18nTemplateTester : MonoBehaviour
    {
        [Header("UI References (Optional)")]
        [SerializeField] private TextMeshProUGUI statusText;
        [SerializeField] private TextMeshProUGUI sampleText;
        [SerializeField] private Button cycleLanguageButton;
        [SerializeField] private Button testAllButton;
        
        [Header("Test Settings")]
        [SerializeField] private float languageTestDelay = 1.5f;
        [SerializeField] private bool showDebugGUI = true;
        
        private I18nTemplateManager i18nManager;
        private bool isTestingInProgress = false;
        
        // Sample translation keys to test
        private readonly string[] testKeys = {
            "ui_play", "ui_settings", "ui_quit", "game_over", "score", "high_score", 
            "loading", "audio", "language", "confirm", "cancel"
        };
        
        void Start()
        {
            StartCoroutine(WaitForI18nManager());
        }
        
        void OnDestroy()
        {
            // Clean up event subscriptions
            if (I18nTemplateManager.OnLanguageChanged != null)
                I18nTemplateManager.OnLanguageChanged -= OnLanguageChanged;
            
            if (I18nTemplateManager.OnFontChanged != null)
                I18nTemplateManager.OnFontChanged -= OnFontChanged;
        }
        
        private IEnumerator WaitForI18nManager()
        {
            // Wait for I18nTemplateManager to initialize
            while (I18nTemplateManager.Instance == null)
            {
                yield return null;
            }
            
            i18nManager = I18nTemplateManager.Instance;
            SetupEventListeners();
            SetupUI();
            UpdateUI();
            
            Debug.Log("[I18nTemplateTester] Template testing system initialized");
            LogSystemInfo();
        }
        
        private void SetupEventListeners()
        {
            I18nTemplateManager.OnLanguageChanged += OnLanguageChanged;
            I18nTemplateManager.OnFontChanged += OnFontChanged;
            
            // Setup button listeners
            if (cycleLanguageButton != null)
            {
                cycleLanguageButton.onClick.AddListener(CycleToNextLanguage);
            }
            
            if (testAllButton != null)
            {
                testAllButton.onClick.AddListener(() => StartCoroutine(TestAllLanguages()));
            }
        }
        
        private void SetupUI()
        {
            // Set up button labels using template translations
            if (cycleLanguageButton != null)
            {
                var buttonText = cycleLanguageButton.GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null)
                {
                    buttonText.text = "Cycle Language";
                }
            }
            
            if (testAllButton != null)
            {
                var buttonText = testAllButton.GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null)
                {
                    buttonText.text = "Test All Languages";
                }
            }
        }
        
        private void OnLanguageChanged()
        {
            Debug.Log($"[I18nTemplateTester] Language changed to: {i18nManager.CurrentLanguage} ({I18nTemplateManager.GetLanguageDisplayName(i18nManager.CurrentLanguage)})");
            UpdateUI();
        }
        
        private void OnFontChanged()
        {
            TMP_FontAsset currentFont = i18nManager.CurrentFont;
            Debug.Log($"[I18nTemplateTester] Font changed to: {(currentFont ? currentFont.name : "null")}");
            UpdateFonts();
        }
        
        private void UpdateUI()
        {
            if (statusText != null)
            {
                string langDisplay = I18nTemplateManager.GetLanguageDisplayName(i18nManager.CurrentLanguage);
                string langCode = I18nTemplateManager.GetLanguageCode(i18nManager.CurrentLanguage);
                statusText.text = $"Current: {langDisplay} ({langCode})";
            }
            
            if (sampleText != null)
            {
                // Display several template translations
                string welcome = i18nManager.GetText("ui_play", "Play");
                string settings = i18nManager.GetText("ui_settings", "Settings");
                string quit = i18nManager.GetText("ui_quit", "Quit");
                
                sampleText.text = $"{welcome} | {settings} | {quit}";
            }
            
            UpdateFonts();
        }
        
        private void UpdateFonts()
        {
            TMP_FontAsset currentFont = i18nManager.CurrentFont;
            if (currentFont == null) return;
            
            // Update all text components with current font
            ApplyFontToComponent(statusText, currentFont);
            ApplyFontToComponent(sampleText, currentFont);
            
            // Update button text fonts
            if (cycleLanguageButton != null)
            {
                var buttonText = cycleLanguageButton.GetComponentInChildren<TextMeshProUGUI>();
                ApplyFontToComponent(buttonText, currentFont);
            }
            
            if (testAllButton != null)
            {
                var buttonText = testAllButton.GetComponentInChildren<TextMeshProUGUI>();
                ApplyFontToComponent(buttonText, currentFont);
            }
        }
        
        private void ApplyFontToComponent(TextMeshProUGUI textComponent, TMP_FontAsset font)
        {
            if (textComponent != null && font != null)
            {
                textComponent.font = font;
            }
        }
        
        /// <summary>
        /// Cycle to the next supported language
        /// </summary>
        public void CycleToNextLanguage()
        {
            if (i18nManager == null) return;
            
            SystemLanguage currentLang = i18nManager.CurrentLanguage;
            SystemLanguage[] supportedLangs = I18nTemplateManager.SupportedLanguages;
            
            int currentIndex = System.Array.IndexOf(supportedLangs, currentLang);
            int nextIndex = (currentIndex + 1) % supportedLangs.Length;
            
            i18nManager.CurrentLanguage = supportedLangs[nextIndex];
        }
        
        /// <summary>
        /// Test all supported languages sequentially
        /// </summary>
        public IEnumerator TestAllLanguages()
        {
            if (isTestingInProgress)
            {
                Debug.Log("[I18nTemplateTester] Test already in progress");
                yield break;
            }
            
            isTestingInProgress = true;
            SystemLanguage originalLanguage = i18nManager.CurrentLanguage;
            
            Debug.Log("=== STARTING COMPREHENSIVE LANGUAGE TEST ===");
            Debug.Log($"Testing {I18nTemplateManager.SupportedLanguages.Length} languages with {testKeys.Length} translation keys each");
            
            foreach (SystemLanguage language in I18nTemplateManager.SupportedLanguages)
            {
                Debug.Log($"\n--- Testing {I18nTemplateManager.GetLanguageCode(language)}: {I18nTemplateManager.GetLanguageDisplayName(language)} ---");
                
                // Switch to test language
                i18nManager.CurrentLanguage = language;
                
                // Test translations
                TestTranslationsForLanguage(language);
                
                // Test font assignment
                TestFontForLanguage(language);
                
                // Wait before next language
                yield return new WaitForSeconds(languageTestDelay);
            }
            
            // Return to original language
            i18nManager.CurrentLanguage = originalLanguage;
            
            Debug.Log("\n=== LANGUAGE TEST COMPLETED ===");
            LogTestSummary();
            
            isTestingInProgress = false;
        }
        
        /// <summary>
        /// Test translations for a specific language
        /// </summary>
        private void TestTranslationsForLanguage(SystemLanguage language)
        {
            string langCode = I18nTemplateManager.GetLanguageCode(language);
            int foundTranslations = 0;
            
            foreach (string key in testKeys)
            {
                string translation = i18nManager.GetText(key, language, "[NOT FOUND]");
                bool hasTranslation = i18nManager.HasTranslation(key, language);
                
                if (hasTranslation && !translation.Equals("[NOT FOUND]"))
                    foundTranslations++;
                
                Debug.Log($"  {key}: \"{translation}\" (found: {hasTranslation})");
            }
            
            Debug.Log($"  → Translation Coverage: {foundTranslations}/{testKeys.Length} ({(foundTranslations * 100 / testKeys.Length)}%)");
        }
        
        /// <summary>
        /// Test font assignment for a specific language
        /// </summary>
        private void TestFontForLanguage(SystemLanguage language)
        {
            TMP_FontAsset font = i18nManager.CurrentFont;
            string fontName = font != null ? font.name : "NULL";
            
            bool needsSpecialFont = language == SystemLanguage.ChineseTraditional ||
                                  language == SystemLanguage.Korean ||
                                  language == SystemLanguage.Thai ||
                                  language == SystemLanguage.Japanese;
            
            Debug.Log($"  → Font: {fontName} (Special font needed: {needsSpecialFont})");
        }
        
        /// <summary>
        /// Log system information and statistics
        /// </summary>
        private void LogSystemInfo()
        {
            Debug.Log("=== I18N TEMPLATE SYSTEM INFO ===");
            Debug.Log($"Supported Languages: {I18nTemplateManager.SupportedLanguages.Length}");
            
            foreach (SystemLanguage lang in I18nTemplateManager.SupportedLanguages)
            {
                string code = I18nTemplateManager.GetLanguageCode(lang);
                string display = I18nTemplateManager.GetLanguageDisplayName(lang);
                Debug.Log($"  {code}: {display}");
            }
            
            var stats = i18nManager.GetTranslationStats();
            Debug.Log("\nTranslation Statistics:");
            foreach (var kvp in stats)
            {
                Debug.Log($"  {kvp.Key}: {kvp.Value} translations");
            }
        }
        
        /// <summary>
        /// Log test completion summary
        /// </summary>
        private void LogTestSummary()
        {
            var stats = i18nManager.GetTranslationStats();
            int totalTranslations = 0;
            
            foreach (var kvp in stats)
                totalTranslations += kvp.Value;
            
            Debug.Log($"Total translations in system: {totalTranslations}");
            Debug.Log($"Average translations per language: {totalTranslations / stats.Count}");
            Debug.Log("Template testing completed successfully!");
        }
        
        #region Keyboard Controls
        void Update()
        {
            if (i18nManager == null) return;
            
            // Space: Cycle language
            if (Input.GetKeyDown(KeyCode.Space))
            {
                CycleToNextLanguage();
            }
            
            // T: Test all languages
            if (Input.GetKeyDown(KeyCode.T) && !isTestingInProgress)
            {
                StartCoroutine(TestAllLanguages());
            }
            
            // R: Reset to English
            if (Input.GetKeyDown(KeyCode.R))
            {
                i18nManager.CurrentLanguage = SystemLanguage.English;
            }
        }
        #endregion
        
        #region Debug GUI
        void OnGUI()
        {
            if (!showDebugGUI || i18nManager == null) return;
            
            // Main debug panel
            Rect debugRect = new Rect(10, 10, 350, 140);
            GUI.Box(debugRect, "I18n Template Debug Panel");
            
            // Current language info
            string langDisplay = I18nTemplateManager.GetLanguageDisplayName(i18nManager.CurrentLanguage);
            string langCode = I18nTemplateManager.GetLanguageCode(i18nManager.CurrentLanguage);
            GUI.Label(new Rect(20, 35, 330, 20), $"Language: {langDisplay} ({langCode})");
            
            // Current font info
            TMP_FontAsset font = i18nManager.CurrentFont;
            string fontName = font != null ? font.name : "Default/None";
            GUI.Label(new Rect(20, 55, 330, 20), $"Font: {fontName}");
            
            // Controls help
            GUI.Label(new Rect(20, 80, 330, 20), "SPACE: Cycle Language | T: Test All | R: Reset to English");
            
            // Test status
            if (isTestingInProgress)
            {
                GUI.Label(new Rect(20, 100, 330, 20), "Status: Running language test...");
            }
            else
            {
                string totalKeys = i18nManager.GetAllTranslationKeys().Length.ToString();
                GUI.Label(new Rect(20, 100, 330, 20), $"Status: Ready ({totalKeys} translation keys loaded)");
            }
            
            // Sample translation display
            string sampleTranslation = i18nManager.GetText("ui_play", "Play");
            GUI.Label(new Rect(20, 120, 330, 20), $"Sample: \"ui_play\" → \"{sampleTranslation}\"");
        }
        #endregion
        
        #region Editor Context Menu Methods
        #if UNITY_EDITOR
        [ContextMenu("Test Current Language Only")]
        private void TestCurrentLanguageOnly()
        {
            if (i18nManager != null)
            {
                Debug.Log($"=== Testing Current Language: {i18nManager.CurrentLanguage} ===");
                TestTranslationsForLanguage(i18nManager.CurrentLanguage);
                TestFontForLanguage(i18nManager.CurrentLanguage);
            }
        }
        
        [ContextMenu("Print All Translation Keys")]
        private void PrintAllTranslationKeys()
        {
            if (i18nManager != null)
            {
                string[] keys = i18nManager.GetAllTranslationKeys();
                Debug.Log($"All Translation Keys ({keys.Length} total):");
                foreach (string key in keys)
                {
                    Debug.Log($"  - {key}");
                }
            }
        }
        
        [ContextMenu("Validate System Integrity")]
        private void ValidateSystemIntegrity()
        {
            if (i18nManager != null)
            {
                Debug.Log("=== SYSTEM INTEGRITY CHECK ===");
                
                // Check each language has core translations
                string[] coreKeys = { "ui_play", "ui_settings", "ui_quit", "ui_back" };
                
                foreach (SystemLanguage lang in I18nTemplateManager.SupportedLanguages)
                {
                    string langCode = I18nTemplateManager.GetLanguageCode(lang);
                    int foundCore = 0;
                    
                    foreach (string key in coreKeys)
                    {
                        if (i18nManager.HasTranslation(key, lang))
                            foundCore++;
                    }
                    
                    string status = foundCore == coreKeys.Length ? "✓" : "✗";
                    Debug.Log($"{status} {langCode}: {foundCore}/{coreKeys.Length} core translations");
                }
                
                Debug.Log("System integrity check completed");
            }
        }
        #endif
        #endregion
    }
}