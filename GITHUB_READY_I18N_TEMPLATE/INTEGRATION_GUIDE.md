# I18n Template Integration Guide
## Step-by-Step Setup for Unity Projects

This guide walks you through integrating the I18n Template system into your Unity project, from initial setup to full implementation.

## Prerequisites

- Unity 2020.3 LTS or newer
- TextMeshPro package installed
- Basic understanding of Unity UI system

## Quick Start (5 Minutes)

### 1. Import Scripts
Copy these four scripts to your project's Scripts folder:
- `I18nTemplateManager.cs`
- `I18nLanguageDropdown.cs` 
- `I18nText.cs`
- `I18nTemplateTester.cs` (optional, for testing)

### 2. Create Manager GameObject
1. Create an empty GameObject in your scene
2. Name it "I18nTemplateManager"
3. Add the `I18nTemplateManager` script
4. The system is now ready with default fonts!

### 3. Test Basic Functionality
1. Add `I18nTemplateTester` to another GameObject
2. Run the scene
3. Press **Space** to cycle through languages
4. You should see translations for common UI terms

## Complete Setup (15 Minutes)

### Step 1: Font Configuration

For full multilingual support, set up fonts for special languages:

#### Download Required Fonts
- **Thai**: [Noto Sans Thai](https://fonts.google.com/noto/specimen/Noto+Sans+Thai)
- **Chinese**: [Noto Sans TC](https://fonts.google.com/noto/specimen/Noto+Sans+TC)
- **Korean**: [Noto Sans KR](https://fonts.google.com/noto/specimen/Noto+Sans+KR)
- **Japanese**: [Noto Sans JP](https://fonts.google.com/noto/specimen/Noto+Sans+JP)

#### Create TMP Font Assets
1. Import font files to `Assets/Fonts/`
2. Open **Window > TextMeshPro > Font Asset Creator**
3. For each font:
   - Set **Source Font File**
   - Set **Sampling Point Size**: 36
   - Set **Padding**: 5
   - Set **Atlas Resolution**: 1024 x 1024
   - Click **Generate Font Atlas**
   - Save as TMP Font Asset

#### Configure I18nTemplateManager
1. Select your I18nTemplateManager GameObject
2. In Inspector, assign your TMP Font Assets:
   - **Default Font**: For Latin languages
   - **Chinese Font**: For Traditional Chinese
   - **Korean Font**: For Korean
   - **Thai Font**: For Thai
   - **Japanese Font**: For Japanese

### Step 2: UI Integration

#### Converting Existing Text Components

Replace existing Text/TextMeshPro components with I18nText:

```csharp
// Before: Static text
textComponent.text = "Play Game";

// After: Localized text  
// 1. Add I18nText component to the GameObject
// 2. Set translation key: "ui_play" 
// 3. The component handles the rest automatically
```

#### Using I18nText Component

1. **Add to existing TextMeshPro UI elements**:
   - Select your text GameObject
   - Add `I18nText` component
   - Set **Translation Key** (e.g., "ui_play")
   - Enable **Apply Font Changes** for automatic font switching

2. **Component Properties**:
   - **Translation Key**: The lookup key for translations
   - **Apply Font Changes**: Auto-update font based on language
   - **Force Uppercase**: Convert text to uppercase
   - **Fallback Text**: Text shown if translation not found

#### Language Selection UI

Add a language dropdown to your settings menu:

1. Create a **TMP Dropdown** in your UI
2. Add `I18nLanguageDropdown` component
3. Configure options:
   - **Show Language Codes**: Display codes like (EN), (ES)
   - **Apply Font Changes**: Update dropdown font automatically
4. The dropdown automatically populates with all supported languages

### Step 3: Programmatic Usage

#### Basic Translation Access

```csharp
using I18nTemplate;

public class GameUI : MonoBehaviour
{
    void Start()
    {
        var i18n = I18nTemplateManager.Instance;
        
        // Get translation for current language
        string playText = i18n.GetText("ui_play");
        
        // Get translation for specific language
        string spanishPlay = i18n.GetText("ui_play", SystemLanguage.Spanish);
        
        // Get translation with fallback
        string customText = i18n.GetText("custom_key", "Default Text");
    }
}
```

#### Language Change Events

```csharp
public class LanguageAwareUI : MonoBehaviour
{
    void Start()
    {
        // Subscribe to language changes
        I18nTemplateManager.OnLanguageChanged += OnLanguageChanged;
        I18nTemplateManager.OnFontChanged += OnFontChanged;
    }
    
    void OnDestroy()
    {
        // Clean up subscriptions
        if (I18nTemplateManager.OnLanguageChanged != null)
            I18nTemplateManager.OnLanguageChanged -= OnLanguageChanged;
        if (I18nTemplateManager.OnFontChanged != null)
            I18nTemplateManager.OnFontChanged -= OnFontChanged;
    }
    
    private void OnLanguageChanged()
    {
        Debug.Log($"Language changed to: {I18nTemplateManager.Instance.CurrentLanguage}");
        RefreshUI();
    }
    
    private void OnFontChanged()
    {
        Debug.Log("Font updated for new language");
        UpdateFonts();
    }
}
```

#### Manual Language Switching

```csharp
public class LanguageSelector : MonoBehaviour
{
    public void SetToSpanish()
    {
        I18nTemplateManager.Instance.CurrentLanguage = SystemLanguage.Spanish;
    }
    
    public void SetToEnglish()
    {
        I18nTemplateManager.Instance.CurrentLanguage = SystemLanguage.English;
    }
    
    public void CycleLanguage()
    {
        var current = I18nTemplateManager.Instance.CurrentLanguage;
        var supported = I18nTemplateManager.SupportedLanguages;
        
        int currentIndex = System.Array.IndexOf(supported, current);
        int nextIndex = (currentIndex + 1) % supported.Length;
        
        I18nTemplateManager.Instance.CurrentLanguage = supported[nextIndex];
    }
}
```

## Advanced Integration

### Adding Custom Translations

```csharp
public class CustomTranslations : MonoBehaviour
{
    void Start()
    {
        var i18n = I18nTemplateManager.Instance;
        
        // Add single translation
        i18n.AddTranslation("my_custom_key", SystemLanguage.English, "Hello World");
        i18n.AddTranslation("my_custom_key", SystemLanguage.Spanish, "Hola Mundo");
        
        // Add multiple translations at once
        var translations = new Dictionary<string, string>
        {
            { "EN", "Welcome" },
            { "ES", "Bienvenido" },
            { "FR", "Bienvenue" },
            { "DE", "Willkommen" }
        };
        
        i18n.AddTranslations("welcome_message", translations);
    }
}
```

### Dynamic Font Loading

For projects with many languages, you might want to load fonts dynamically:

```csharp
public class DynamicFontLoader : MonoBehaviour
{
    [SerializeField] private TMP_FontAsset[] specialFonts;
    
    void Start()
    {
        I18nTemplateManager.OnLanguageChanged += LoadFontForLanguage;
    }
    
    private void LoadFontForLanguage()
    {
        var currentLang = I18nTemplateManager.Instance.CurrentLanguage;
        
        // Load specific font based on language
        TMP_FontAsset fontToLoad = GetFontForLanguage(currentLang);
        
        if (fontToLoad != null)
        {
            I18nTemplateManager.Instance.SetFonts(
                defaultFont: fontToLoad,
                chineseFont: currentLang == SystemLanguage.ChineseTraditional ? fontToLoad : null,
                // ... configure other special fonts as needed
            );
        }
    }
    
    private TMP_FontAsset GetFontForLanguage(SystemLanguage language)
    {
        // Your font loading logic here
        return specialFonts[0]; // Example
    }
}
```

### Built-in Translation Keys

The template includes 50+ pre-translated keys for common UI elements:

#### Navigation & Actions
- `ui_play`, `ui_settings`, `ui_quit`, `ui_back`, `ui_continue`
- `ui_pause`, `ui_resume`, `ui_restart`, `ui_menu`
- `save`, `load`, `delete`, `confirm`, `cancel`

#### Game States
- `game_over`, `victory`, `level_complete`, `loading`, `please_wait`

#### Settings
- `audio`, `graphics`, `controls`, `language`, `quality`
- `master_volume`, `music_volume`, `sfx_volume`
- `low`, `medium`, `high`

#### Scoring
- `score`, `high_score`, `level`, `progress`

#### Status Messages
- `error`, `success`

## Best Practices

### 1. Consistent Key Naming
Use descriptive, hierarchical keys:
```
ui_menu_play          (instead of just "play")
settings_audio_music  (instead of "music")
game_score_final      (instead of "final_score")
```

### 2. Fallback Strategy
Always provide fallbacks:
```csharp
string text = i18n.GetText("custom_key", "Default Text");
```

### 3. Font Performance
- Use appropriate font atlas sizes for your target platforms
- Consider creating multiple font variants for different text sizes
- Test memory usage with all language fonts loaded

### 4. Testing Workflow
1. Test with `I18nTemplateTester` during development
2. Verify all UI elements with different languages
3. Check text overflow/clipping with longer translations
4. Test font rendering quality across devices

### 5. Build Optimization
For production builds:
- Include only fonts for languages you actually support
- Consider dynamic font loading for projects with many languages
- Use compressed font atlases where appropriate

## Common Issues & Solutions

### Text Not Updating
**Problem**: Text doesn't change when language switches
**Solution**: 
- Ensure UI element has `I18nText` component
- Verify translation key is correct
- Check that `I18nTemplateManager` is active in scene

### Font Not Switching
**Problem**: Font stays the same for special languages
**Solution**:
- Verify font assets are assigned in `I18nTemplateManager`
- Ensure `Apply Font Changes` is enabled on `I18nText` components
- Check that TMP font assets include required characters

### Missing Translations
**Problem**: Seeing `[translation_key]` instead of text
**Solution**:
- Verify translation key exists in the system
- Check spelling and capitalization of key
- Add custom translations if needed

### Performance Issues
**Problem**: Frame drops when switching languages
**Solution**:
- Pre-load frequently used fonts
- Optimize font atlas sizes
- Consider caching translated strings

## Migration from Other Systems

### From Unity Localization Package
The I18n Template system is lighter weight and easier to set up:

```csharp
// Old Unity Localization way
var localizedString = new LocalizedString("My Table", "my_key");
string text = localizedString.GetLocalizedString();

// I18n Template way
string text = I18nTemplateManager.Instance.GetText("my_key");
```

### From Custom Localization
Replace your existing system gradually:

1. Keep existing translations, add I18n Template alongside
2. Convert UI elements one-by-one to use `I18nText`
3. Migrate custom keys using `AddTranslation()`
4. Remove old system once fully migrated

## Next Steps

After integration:

1. **Customize translations**: Add your game-specific terms
2. **Style your language selector**: Customize the dropdown appearance
3. **Add more languages**: Extend beyond the default 15 languages
4. **Optimize for your platform**: Adjust font assets for mobile/desktop
5. **Test thoroughly**: Verify all languages work correctly in your game

The I18n Template system is designed to grow with your project - start simple and add complexity as needed!