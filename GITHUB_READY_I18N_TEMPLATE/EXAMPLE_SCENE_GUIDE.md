# Example Scene Setup Guide
## Creating a Demo Scene with I18n Template

This guide shows how to create a complete demonstration scene showcasing all I18n Template features.

## Scene Setup

### 1. Create New Scene
1. **File > New Scene**
2. Choose **2D** or **UI** template
3. Save as `I18nTemplateDemo.unity`

### 2. UI Canvas Setup
1. **Right-click in Hierarchy > UI > Canvas**
2. Set Canvas **Render Mode** to **Screen Space - Overlay**
3. Add **CanvasScaler** component:
   - **UI Scale Mode**: Scale With Screen Size
   - **Reference Resolution**: 1920 x 1080
   - **Screen Match Mode**: Match Width Or Height
   - **Match**: 0.5

### 3. Create I18nTemplateManager
1. **Create Empty GameObject** → Name: `I18nTemplateManager`
2. **Add `I18nTemplateManager` script**
3. **Position**: (0, 0, 0)
4. **Configure fonts** (see Font Setup Guide)

## UI Layout

### Header Section
```
Canvas
└── Header Panel (UI Panel)
    ├── Title Text (TextMeshPro - UI)
    ├── Current Language Display (TextMeshPro - UI)
    └── Language Selector (TMP Dropdown)
```

#### Title Text Setup
- **Component**: TextMeshPro - UI
- **Text**: "I18n Template Demo"
- **Add**: `I18nText` component
- **Translation Key**: `demo_title`
- **Font Size**: 36
- **Alignment**: Center
- **Apply Font Changes**: ✓

#### Language Display Setup
- **Component**: TextMeshPro - UI  
- **Text**: "Current Language: English"
- **Add**: `I18nText` component
- **Translation Key**: `current_language_label`
- **Font Size**: 18
- **Apply Font Changes**: ✓

#### Language Selector Setup
- **Component**: TMP Dropdown
- **Add**: `I18nLanguageDropdown` component
- **Show Language Codes**: ✓
- **Apply Font Changes**: ✓
- **Width**: 200px
- **Height**: 40px

### Main Content Section
```
Canvas
└── Content Panel (UI Panel)
    ├── Sample Text Section
    │   ├── Sample Title (TextMeshPro - UI)
    │   └── Sample Description (TextMeshPro - UI)
    ├── Button Section
    │   ├── Play Button (UI Button)
    │   ├── Settings Button (UI Button)
    │   └── Quit Button (UI Button)
    └── Info Section
        ├── Score Label (TextMeshPro - UI)
        ├── High Score Label (TextMeshPro - UI)
        └── Progress Label (TextMeshPro - UI)
```

#### Sample Text Setup
**Sample Title:**
- **Text**: "Welcome to the Game"
- **Translation Key**: `welcome_title`
- **Font Size**: 28
- **Apply Font Changes**: ✓

**Sample Description:**
- **Text**: "This is a demonstration of the internationalization system"
- **Translation Key**: `welcome_description` 
- **Font Size**: 16
- **Apply Font Changes**: ✓

#### Button Section Setup
**Play Button:**
- **Button Text**: "Play"
- **Add `I18nText`** to button's Text child
- **Translation Key**: `ui_play`
- **Font Size**: 20

**Settings Button:**
- **Button Text**: "Settings"
- **Translation Key**: `ui_settings`
- **Font Size**: 20

**Quit Button:**
- **Button Text**: "Quit"
- **Translation Key**: `ui_quit`
- **Font Size**: 20

#### Info Section Setup
**Score Label:**
- **Text**: "Score: 0"
- **Translation Key**: `score_label`

**High Score Label:**
- **Text**: "High Score: 1000"  
- **Translation Key**: `high_score_label`

**Progress Label:**
- **Text**: "Progress: 50%"
- **Translation Key**: `progress_label`

### Testing Section
```
Canvas  
└── Testing Panel (UI Panel)
    ├── Test Controls
    │   ├── Cycle Language Button (UI Button)
    │   ├── Test All Languages Button (UI Button)
    │   └── Reset to English Button (UI Button)
    ├── Debug Info
    │   ├── Current Font Label (TextMeshPro - UI)
    │   ├── Language Code Label (TextMeshPro - UI)
    │   └── Translation Count Label (TextMeshPro - UI)
    └── Test Status (TextMeshPro - UI)
```

#### Test Controls Setup
**Cycle Language Button:**
```csharp
public void OnCycleLanguage()
{
    var i18n = I18nTemplateManager.Instance;
    var current = i18n.CurrentLanguage;
    var supported = I18nTemplateManager.SupportedLanguages;
    
    int currentIndex = System.Array.IndexOf(supported, current);
    int nextIndex = (currentIndex + 1) % supported.Length;
    
    i18n.CurrentLanguage = supported[nextIndex];
}
```

**Test All Languages Button:**
```csharp
public void OnTestAllLanguages()
{
    var tester = FindObjectOfType<I18nTemplateTester>();
    if (tester != null)
    {
        StartCoroutine(tester.TestAllLanguages());
    }
}
```

### 4. Add Testing Component
1. **Create Empty GameObject** → Name: `I18nTester`
2. **Add `I18nTemplateTester` script**
3. **Configure references**:
   - **Status Text**: Link to status display element
   - **Sample Text**: Link to sample text element
   - **Cycle Language Button**: Link to cycle button
   - **Test All Button**: Link to test all button

### 5. Additional Custom Translations
Create a script to add demo-specific translations:

```csharp
using UnityEngine;
using I18nTemplate;

public class DemoTranslations : MonoBehaviour
{
    void Start()
    {
        var i18n = I18nTemplateManager.Instance;
        
        // Add custom demo translations
        i18n.AddTranslations("demo_title", new Dictionary<string, string>
        {
            { "EN", "I18n Template Demo" },
            { "ES", "Demostración de Plantilla I18n" },
            { "FR", "Démonstration du Modèle I18n" },
            { "DE", "I18n-Vorlagen-Demo" },
            { "PT", "Demonstração do Template I18n" },
            { "IT", "Demo Template I18n" },
            { "PL", "Demo Szablonu I18n" },
            { "TR", "I18n Şablon Demosu" },
            { "TH", "การสาธิต Template I18n" },
            { "VI", "Demo Template I18n" },
            { "ID", "Demo Template I18n" },
            { "TL", "Demo ng I18n Template" },
            { "KO", "I18n 템플릿 데모" },
            { "ZH-TW", "I18n 模板演示" },
            { "JA", "I18nテンプレートデモ" }
        });
        
        i18n.AddTranslations("welcome_title", new Dictionary<string, string>
        {
            { "EN", "Welcome to the Game" },
            { "ES", "Bienvenido al Juego" },
            { "FR", "Bienvenue dans le Jeu" },
            { "DE", "Willkommen zum Spiel" },
            { "PT", "Bem-vindo ao Jogo" },
            { "IT", "Benvenuto nel Gioco" },
            { "PL", "Witamy w Grze" },
            { "TR", "Oyuna Hoş Geldiniz" },
            { "TH", "ยินดีต้อนรับสู่เกม" },
            { "VI", "Chào mừng đến với Game" },
            { "ID", "Selamat Datang di Game" },
            { "TL", "Maligayang pagdating sa Laro" },
            { "KO", "게임에 오신 것을 환영합니다" },
            { "ZH-TW", "歡迎來到遊戲" },
            { "JA", "ゲームへようこそ" }
        });
        
        // Add more custom translations as needed...
    }
}
```

## Scene Layout Tips

### Responsive Design
- Use **Anchor Presets** for responsive positioning
- Set **Content Size Fitter** on panels with dynamic text
- Use **Layout Groups** (Vertical/Horizontal/Grid) for organized layouts
- Test on different screen resolutions

### Text Overflow Handling
- Set **Overflow**: Ellipsis for long translations
- Use **Auto Size** options for dynamic text sizing
- Consider **Max Visible Characters** for very long text
- Test with longest translations (often German)

### Font Hierarchy
1. **Headers**: 24-36pt
2. **Body Text**: 14-18pt  
3. **Captions**: 12-14pt
4. **Button Text**: 16-20pt

## Testing Checklist

### Visual Testing
- [ ] All text elements display correctly in all 15 languages
- [ ] Fonts switch appropriately for special script languages
- [ ] No text overflow or clipping issues
- [ ] UI layout remains intact with different text lengths
- [ ] Button interactions work with all languages

### Functional Testing  
- [ ] Language dropdown populates correctly
- [ ] Language switching updates all UI elements
- [ ] Font switching works for Thai, Chinese, Korean, Japanese
- [ ] Settings persistence (language saved between sessions)
- [ ] Event system triggers properly

### Performance Testing
- [ ] No frame drops when switching languages
- [ ] Memory usage stays reasonable with all fonts loaded
- [ ] Fast startup time
- [ ] Smooth transitions between languages

## Sample Scene Download

The complete configured demo scene is available as:
- **Unity Package**: `I18nTemplateDemo.unitypackage`
- **Scene File**: `DemoScene.unity`
- **Complete Project**: Full demo project with all assets configured

## Advanced Features Demo

### Dynamic Translation Loading
Show how to add translations at runtime:

```csharp
public class DynamicTranslations : MonoBehaviour
{
    [SerializeField] private string[] newKeys;
    [SerializeField] private string[] englishValues;
    
    public void LoadDynamicTranslations()
    {
        var i18n = I18nTemplateManager.Instance;
        
        for (int i = 0; i < newKeys.Length; i++)
        {
            // Add English first
            i18n.AddTranslation(newKeys[i], SystemLanguage.English, englishValues[i]);
            
            // You could load other languages from a file or web service
            LoadTranslationFromWeb(newKeys[i]);
        }
    }
}
```

### Font Loading Demo
Demonstrate dynamic font loading:

```csharp
public class FontLoader : MonoBehaviour
{
    [SerializeField] private TMP_FontAsset[] additionalFonts;
    
    public void LoadFontForLanguage(SystemLanguage language)
    {
        // Logic to load appropriate font for the language
        TMP_FontAsset fontToUse = GetFontForLanguage(language);
        
        if (fontToUse != null)
        {
            I18nTemplateManager.Instance.SetFonts(defaultFont: fontToUse);
        }
    }
}
```

This complete demo scene showcases every feature of the I18n Template system and serves as a comprehensive reference for integration into your own projects.