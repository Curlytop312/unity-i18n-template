using UnityEngine;
using TMPro;
using I18nTemplate;

namespace I18nTemplate
{
    /// <summary>
    /// Template component for auto-updating localized text.
    /// Add this to any TextMeshPro component to automatically translate and update fonts.
    /// Automatically subscribes to language and font change events.
    /// </summary>
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class I18nText : MonoBehaviour
    {
        [Header("Localization Settings")]
        [Tooltip("Translation key for this text (leave empty to auto-generate from text content)")]
        [SerializeField] private string translationKey;
        
        [Tooltip("Apply automatic font changes based on current language")]
        [SerializeField] private bool applyFontChanges = true;
        
        [Tooltip("Convert text to uppercase")]
        [SerializeField] private bool forceUppercase = false;
        
        [Tooltip("Fallback text if translation is not found")]
        [SerializeField] private string fallbackText;
        
        private TextMeshProUGUI textComponent;
        private I18nTemplateManager i18nManager;
        private string originalText;
        
        void Start()
        {
            textComponent = GetComponent<TextMeshProUGUI>();
            originalText = textComponent.text;
            
            // Use fallback text if specified, otherwise use original text
            if (string.IsNullOrEmpty(fallbackText))
                fallbackText = originalText;
            
            // Auto-generate translation key if not set
            if (string.IsNullOrEmpty(translationKey) && !string.IsNullOrEmpty(originalText))
            {
                translationKey = GenerateKeyFromText(originalText);
            }
            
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
            SetupEventListeners();
            UpdateText();
            UpdateFont();
        }
        
        /// <summary>
        /// Set up event listeners for language and font changes
        /// </summary>
        private void SetupEventListeners()
        {
            I18nTemplateManager.OnLanguageChanged += OnLanguageChanged;
            
            if (applyFontChanges)
            {
                I18nTemplateManager.OnFontChanged += OnFontChanged;
            }
        }
        
        /// <summary>
        /// Handle language change event
        /// </summary>
        private void OnLanguageChanged()
        {
            UpdateText();
        }
        
        /// <summary>
        /// Handle font change event
        /// </summary>
        private void OnFontChanged()
        {
            if (applyFontChanges)
            {
                UpdateFont();
            }
        }
        
        /// <summary>
        /// Update the text with current translation
        /// </summary>
        private void UpdateText()
        {
            if (i18nManager == null || string.IsNullOrEmpty(translationKey))
            {
                return;
            }
            
            // Get translated text
            string translatedText = i18nManager.GetText(translationKey, fallbackText);
            
            // Apply formatting
            if (forceUppercase)
            {
                translatedText = translatedText.ToUpper();
            }
            
            textComponent.text = translatedText;
        }
        
        /// <summary>
        /// Update the font with current language font
        /// </summary>
        private void UpdateFont()
        {
            if (i18nManager == null || !applyFontChanges) return;
            
            TMP_FontAsset currentFont = i18nManager.CurrentFont;
            if (currentFont != null)
            {
                textComponent.font = currentFont;
            }
        }
        
        /// <summary>
        /// Set new translation key and update text immediately
        /// </summary>
        /// <param name="newKey">New translation key</param>
        public void SetTranslationKey(string newKey)
        {
            translationKey = newKey;
            UpdateText();
        }
        
        /// <summary>
        /// Set new fallback text
        /// </summary>
        /// <param name="newFallback">New fallback text</param>
        public void SetFallbackText(string newFallback)
        {
            fallbackText = newFallback;
            UpdateText();
        }
        
        /// <summary>
        /// Force refresh of both text and font
        /// </summary>
        public void RefreshText()
        {
            UpdateText();
            UpdateFont();
        }
        
        /// <summary>
        /// Generate a translation key from text content
        /// </summary>
        /// <param name="text">Source text</param>
        /// <returns>Generated translation key</returns>
        private string GenerateKeyFromText(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            
            return text.ToLower()
                      .Replace(" ", "_")
                      .Replace("(", "")
                      .Replace(")", "")
                      .Replace("!", "")
                      .Replace("?", "")
                      .Replace(":", "")
                      .Replace(".", "")
                      .Replace(",", "")
                      .Replace("-", "_")
                      .Replace("/", "_")
                      .Replace("\\", "_");
        }
        
        /// <summary>
        /// Get the current translation key
        /// </summary>
        public string GetTranslationKey()
        {
            return translationKey;
        }
        
        /// <summary>
        /// Check if this text component has a valid translation
        /// </summary>
        public bool HasValidTranslation()
        {
            if (i18nManager == null || string.IsNullOrEmpty(translationKey))
                return false;
                
            return i18nManager.HasTranslation(translationKey, i18nManager.CurrentLanguage);
        }
        
        #if UNITY_EDITOR
        [ContextMenu("Auto-Generate Translation Key")]
        private void EditorGenerateTranslationKey()
        {
            if (textComponent == null)
                textComponent = GetComponent<TextMeshProUGUI>();
                
            string text = textComponent.text;
            translationKey = GenerateKeyFromText(text);
            
            Debug.Log($"[I18nText] Generated translation key: '{translationKey}' from text: '{text}'");
            
            // Mark the object as dirty for Unity Editor
            #if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
            #endif
        }
        
        [ContextMenu("Test Current Translation")]
        private void EditorTestTranslation()
        {
            if (I18nTemplateManager.Instance != null && !string.IsNullOrEmpty(translationKey))
            {
                string translation = I18nTemplateManager.Instance.GetText(translationKey, "[NOT FOUND]");
                Debug.Log($"[I18nText] Translation for '{translationKey}': '{translation}'");
            }
            else
            {
                Debug.Log("[I18nText] Cannot test translation - I18nTemplateManager not found or no translation key set");
            }
        }
        #endif
    }
}