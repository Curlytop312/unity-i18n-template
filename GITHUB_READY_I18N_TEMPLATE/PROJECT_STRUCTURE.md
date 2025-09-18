# Unity I18n Template - Project Structure
## Complete File Organization and Architecture

This document outlines the complete file structure and organization of the Unity I18n Template system.

## GitHub Repository Structure

```
GITHUB_READY_I18N_TEMPLATE/
├── Scripts/                          # Core system scripts
│   ├── I18nTemplateManager.cs        # Main localization manager singleton
│   ├── I18nLanguageDropdown.cs       # UI dropdown component for language selection
│   ├── I18nText.cs                   # Auto-updating text component
│   └── I18nTemplateTester.cs         # Testing and validation framework
├── README.md                         # Main project documentation
├── INTEGRATION_GUIDE.md              # Step-by-step integration instructions
├── FONT_SETUP_GUIDE.md              # Font download and setup instructions
├── UNITY_PACKAGE_GUIDE.md           # Guide for creating Unity packages
├── EXAMPLE_SCENE_GUIDE.md           # Complete demo scene setup
├── PROJECT_STRUCTURE.md             # This file - project organization
└── LICENSE                          # MIT license file
```

## Unity Project Integration Structure

When integrated into a Unity project, the recommended organization is:

```
Assets/
├── I18nTemplate/                     # Main template folder
│   ├── Scripts/                      # Core localization scripts
│   │   ├── Core/
│   │   │   ├── I18nTemplateManager.cs
│   │   │   ├── I18nText.cs
│   │   │   └── I18nLanguageDropdown.cs
│   │   ├── Testing/
│   │   │   └── I18nTemplateTester.cs
│   │   └── Extensions/               # Optional custom extensions
│   │       └── CustomTranslations.cs
│   ├── Fonts/                        # Font assets folder
│   │   ├── TMP_FontAssets/          # TextMeshPro font assets
│   │   │   ├── DefaultFont_TMP.asset
│   │   │   ├── ChineseFont_TMP.asset
│   │   │   ├── KoreanFont_TMP.asset
│   │   │   ├── ThaiFont_TMP.asset
│   │   │   └── JapaneseFont_TMP.asset
│   │   └── SourceFonts/             # Original font files (optional)
│   │       ├── NotoSansTC-Regular.ttf
│   │       ├── NotoSansKR-Regular.ttf
│   │       ├── NotoSansJP-Regular.ttf
│   │       └── NotoSansThai-Regular.ttf
│   ├── Prefabs/                     # Ready-to-use prefabs
│   │   ├── I18nTemplateManager.prefab
│   │   ├── LanguageSelector.prefab
│   │   └── LocalizedUI.prefab
│   ├── Scenes/                      # Demo and test scenes
│   │   ├── I18nTemplateDemo.unity
│   │   └── LanguageTestScene.unity
│   └── Documentation/               # Integration documentation
│       ├── README.md
│       ├── INTEGRATION_GUIDE.md
│       └── API_REFERENCE.md
├── StreamingAssets/                 # For runtime translation loading (optional)
│   └── Translations/
│       ├── custom_translations_en.json
│       ├── custom_translations_es.json
│       └── ...
└── Resources/                       # For dynamic font loading (optional)
    └── I18nFonts/
        ├── ChineseFont.asset
        ├── KoreanFont.asset
        └── ...
```

## Script Architecture

### Core Components

#### I18nTemplateManager.cs
- **Purpose**: Central singleton managing all localization functionality
- **Responsibilities**:
  - Language switching and persistence
  - Translation storage and retrieval
  - Font management and switching
  - Event broadcasting for UI updates
- **Dependencies**: PlayerPrefs, TextMeshPro
- **Size**: ~700 lines, comprehensive implementation

#### I18nText.cs
- **Purpose**: UI component for auto-updating localized text
- **Responsibilities**:
  - Automatic translation updates
  - Font switching integration
  - Event subscription management
  - Editor integration for easy setup
- **Dependencies**: I18nTemplateManager, TextMeshPro
- **Usage**: Attach to any TextMeshPro UI element

#### I18nLanguageDropdown.cs
- **Purpose**: Ready-to-use language selection dropdown
- **Responsibilities**:
  - Auto-population with supported languages
  - Language switching on selection
  - Font updates for dropdown elements
  - Display name localization
- **Dependencies**: I18nTemplateManager, TMP_Dropdown
- **Usage**: Attach to any TMP_Dropdown

#### I18nTemplateTester.cs
- **Purpose**: Comprehensive testing and validation framework
- **Responsibilities**:
  - Language cycling and testing
  - Translation validation
  - Font switching verification
  - Debug UI and console logging
- **Dependencies**: All core components
- **Usage**: Development and testing only

### Data Flow Architecture

```
User Input (Language Change)
         ↓
I18nTemplateManager.CurrentLanguage
         ↓
OnLanguageChanged Event
         ↓
┌─────────────────┬─────────────────┐
│                 │                 │
I18nText         I18nLanguageDropdown  Other Subscribers
Components       Component              (Custom Scripts)
│                 │                 │
UpdateText()     UpdateSelection()   Custom Logic
UpdateFont()     UpdateFont()        
```

### Translation System Architecture

```
Translation Key: "ui_play"
         ↓
I18nTemplateManager.GetText()
         ↓
Dictionary Lookup: "ui_play_EN"
         ↓
┌─────────────────┬─────────────────┐
│     Found       │   Not Found     │
│                 │                 │
Return            Try English       
Translation       Fallback
                  │
                  Return Fallback
                  or [ui_play]
```

### Font Management Architecture

```
Language Change
         ↓
I18nTemplateManager.CurrentFont (getter)
         ↓
Language Script Detection
         ↓
┌──────┬──────┬──────┬──────────┐
│Latin │Thai  │Chinese│Korean/JP │
│      │      │       │          │
Default│Thai  │Chinese│Asian     │
Font   │Font  │Font   │Font      │
         ↓
OnFontChanged Event
         ↓
All UI Components Update Fonts
```

## Integration Patterns

### Pattern 1: Component-Based Integration
```csharp
// Attach I18nText to existing UI elements
var textElement = GetComponent<TextMeshProUGUI>();
var i18nText = gameObject.AddComponent<I18nText>();
i18nText.SetTranslationKey("ui_play");
```

### Pattern 2: Programmatic Integration
```csharp
// Direct translation access in scripts
public class GameUI : MonoBehaviour
{
    void UpdateUI()
    {
        var i18n = I18nTemplateManager.Instance;
        scoreText.text = i18n.GetText("score") + ": " + currentScore;
        levelText.text = i18n.GetText("level") + ": " + currentLevel;
    }
}
```

### Pattern 3: Event-Driven Integration
```csharp
// Subscribe to language changes
public class CustomUI : MonoBehaviour
{
    void Start()
    {
        I18nTemplateManager.OnLanguageChanged += RefreshCustomUI;
    }
    
    void OnDestroy()
    {
        I18nTemplateManager.OnLanguageChanged -= RefreshCustomUI;
    }
}
```

## Memory Architecture

### Translation Storage
- **Dictionary<string, string>**: Key-value translation storage
- **Memory Usage**: ~50KB for all 15 languages with 50+ keys each
- **Access Pattern**: O(1) hashtable lookup
- **Persistence**: PlayerPrefs for language preference only

### Font Management
- **Asset References**: TMP_FontAsset references held by manager
- **Memory Usage**: Variable, depends on font atlas sizes
- **Loading Pattern**: All fonts loaded at start (can be optimized)
- **Fallback Chain**: Special font → Default font → Built-in

### Event System
- **Static Events**: Low memory overhead
- **Subscription Pattern**: Automatic cleanup on destroy
- **Thread Safety**: Main thread only (Unity requirement)

## Build Considerations

### Platform-Specific Builds
```
WebGL Build:
├── All scripts included
├── Font assets included in build
├── No PlayerPrefs limitations
└── Full functionality

Mobile Builds (iOS/Android):
├── Optimized font atlas sizes
├── Selective language support
├── Memory-conscious font loading
└── Platform-specific font fallbacks

Standalone Builds:
├── Full feature set
├── All fonts included
├── Persistent settings
└── Development tools available
```

### Build Optimization Strategies
1. **Font Pruning**: Include only fonts for target languages
2. **Atlas Optimization**: Reduce font atlas sizes for mobile
3. **Script Stripping**: Remove testing components from builds
4. **Asset Bundling**: Consider dynamic font loading for large projects

## Extension Points

### Adding New Languages
1. **Update SupportedLanguages array** in I18nTemplateManager
2. **Add GetLanguageCode case** for new language
3. **Add GetLanguageDisplayName case** for native name
4. **Initialize template translations** for the new language
5. **Test font compatibility** and add special font if needed

### Custom Translation Sources
```csharp
// Extend with external translation loading
public class WebTranslationLoader : MonoBehaviour
{
    async void LoadTranslations()
    {
        var webTranslations = await FetchFromAPI();
        var i18n = I18nTemplateManager.Instance;
        
        foreach (var translation in webTranslations)
        {
            i18n.AddTranslation(translation.key, translation.language, translation.value);
        }
    }
}
```

### Custom UI Components
```csharp
// Create custom localized components
public class I18nButton : MonoBehaviour
{
    [SerializeField] private string translationKey;
    private Button button;
    private TextMeshProUGUI buttonText;
    
    void Start()
    {
        button = GetComponent<Button>();
        buttonText = GetComponentInChildren<TextMeshProUGUI>();
        
        I18nTemplateManager.OnLanguageChanged += UpdateButtonText;
        UpdateButtonText();
    }
    
    void UpdateButtonText()
    {
        if (buttonText != null)
        {
            buttonText.text = I18nTemplateManager.Instance.GetText(translationKey);
        }
    }
}
```

This architecture ensures scalability, maintainability, and ease of integration while providing comprehensive internationalization support for Unity projects.