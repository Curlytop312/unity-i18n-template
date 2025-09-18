# Unity i18n Template 🌐

[![Unity](https://img.shields.io/badge/Unity-2022.3+-black?logo=unity)](https://unity3d.com)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![Platform](https://img.shields.io/badge/Platform-All%20Unity%20Targets-lightgrey)](https://docs.unity3d.com/Manual/PlatformSpecific.html)
[![Languages](https://img.shields.io/badge/Languages-15%20Supported-green)](#supported-languages)

A production-ready Unity internationalization (i18n) template supporting **15 languages** with automatic font switching, zero external dependencies, and comprehensive integration tools.

## 🚀 Quick Start

### Method 1: Download Unity Package (Recommended)
1. Download `UnityI18nTemplate.unitypackage` from [Releases](../../releases)
2. Import into your Unity project: `Assets → Import Package → Custom Package`
3. Follow the [Integration Guide](INTEGRATION_GUIDE.md)

### Method 2: Manual Installation
1. Download this repository as ZIP
2. Copy the `Scripts` folder to your project's `Assets/Scripts/I18n/`
3. Download required fonts (see [Font Setup](#font-setup))
4. Follow the [Integration Guide](INTEGRATION_GUIDE.md)

## ✨ Features

- **🌍 15 Language Support**: EN, ES, PT, FR, DE, IT, PL, TR, TH, VI, ID, TL, KO, ZH-TW, JA
- **🔤 Automatic Font Switching**: Smart font selection based on language/script
- **🎯 Zero Dependencies**: Uses only Unity built-ins + TextMesh Pro
- **🔧 Easy Integration**: Drop-in components with minimal setup
- **📱 Cross-Platform**: Works on all Unity build targets
- **🎮 Runtime Language Switching**: Change language without restart
- **💾 Persistent Settings**: Automatic language preference saving
- **🧪 Testing Tools**: Built-in validation and debugging components

## 📦 What's Included

### Core System
- **`I18nTemplateManager`**: Main localization system singleton
- **`I18nText`**: Auto-updating UI text component
- **`I18nLanguageDropdown`**: Ready-to-use language selector
- **`I18nTemplateTester`**: Comprehensive testing framework

### Integration Tools
- **Unity Package**: Ready-to-import `.unitypackage` file
- **Sample Scene**: Fully configured demonstration
- **Integration Guide**: Step-by-step setup instructions
- **Testing Checklist**: Validation procedures

## 🌐 Supported Languages

| Language | Code | Script | Font |
|----------|------|--------|------|
| English | EN | Latin | Audiowide |
| Spanish | ES | Latin | Audiowide |
| Portuguese | PT | Latin | Audiowide |
| French | FR | Latin | Audiowide |
| German | DE | Latin | Audiowide |
| Italian | IT | Latin | Audiowide |
| Polish | PL | Latin | Audiowide |
| Turkish | TR | Latin | Audiowide |
| Thai | TH | Thai | Noto Sans Thai |
| Vietnamese | VI | Latin + Diacritics | Noto Sans |
| Indonesian | ID | Latin | Audiowide |
| Filipino | TL | Latin | Audiowide |
| Korean | KO | Hangul | Noto Sans KR |
| Chinese (Traditional) | ZH-TW | Chinese | Noto Sans TC |
| Japanese | JA | Japanese | Noto Sans JP |

## 🔤 Font Setup

Due to GitHub file size limits, fonts are not included in this repository. Download them from:

### Required Fonts:
1. **Audiowide** (Latin languages): [Google Fonts](https://fonts.google.com/specimen/Audiowide)
2. **Noto Sans KR** (Korean): [Google Fonts](https://fonts.google.com/noto/specimen/Noto+Sans+KR)  
3. **Noto Sans TC** (Chinese): [Google Fonts](https://fonts.google.com/noto/specimen/Noto+Sans+TC)
4. **Noto Sans JP** (Japanese): [Google Fonts](https://fonts.google.com/noto/specimen/Noto+Sans+JP)
5. **Noto Sans Thai** (Thai): [Google Fonts](https://fonts.google.com/noto/specimen/Noto+Sans+Thai)

### Font Installation:
1. Download the fonts above
2. Import into Unity as TextMesh Pro Font Assets
3. Place in `Assets/Fonts/` folder
4. Name them: `AudiowideTMP`, `NotoSansKRTMP`, `NotoSansTCTMP`, `NotoSansJPTMP`, `NotoSansThaiTMP`

📖 **Detailed font setup instructions**: [FONT_SETUP_GUIDE.md](FONT_SETUP_GUIDE.md)

## 🛠️ Integration Guide

### Step 1: Install the Package
Choose one of the installation methods above.

### Step 2: Basic Setup
```csharp
// Get the localization manager
var i18n = I18nTemplateManager.Instance;

// Change language
i18n.SetLanguage("ES"); // Switch to Spanish

// Get localized text
string welcomeText = i18n.GetLocalizedString("welcome_message");
```

### Step 3: UI Components
```csharp
// Add I18nText component to any UI Text element
var i18nText = textComponent.gameObject.AddComponent<I18nText>();
i18nText.translationKey = "welcome_message";

// Add I18nLanguageDropdown to any Dropdown
var dropdown = dropdownComponent.gameObject.AddComponent<I18nLanguageDropdown>();
// Automatically populates with all supported languages
```

📖 **Complete integration guide**: [INTEGRATION_GUIDE.md](INTEGRATION_GUIDE.md)

## 🧪 Testing

The template includes comprehensive testing tools:

```csharp
// Add I18nTemplateTester to any GameObject for debug UI
var tester = gameObject.AddComponent<I18nTemplateTester>();

// Test all languages programmatically
tester.TestAllLanguages();
```

## 📱 Platform Support

Tested and verified on:
- ✅ **WebGL**: Full support with font loading
- ✅ **Windows Standalone**: Complete functionality  
- ✅ **Android**: Mobile-optimized
- ✅ **iOS**: Full iOS support
- ✅ **macOS**: Native macOS builds
- ✅ **Linux**: All distributions

## 🏗️ Architecture

### Singleton Pattern
```csharp
I18nTemplateManager.Instance.SetLanguage("JA");
```

### Event-Driven Updates
```csharp
I18nTemplateManager.OnLanguageChanged += (newLanguage) => {
    Debug.Log($"Language changed to: {newLanguage}");
};
```

### Font Management
Automatic font switching based on language requirements with fallback support.

## 📄 License

MIT License - see [LICENSE](LICENSE) file for details.

### Font Licensing
- **Audiowide**: SIL Open Font License 1.1
- **Noto Fonts**: SIL Open Font License 1.1

## 🤝 Contributing

Contributions are welcome! Please read our contributing guidelines and submit pull requests.

### Adding New Languages
1. Update `I18nTemplateManager.InitializeTemplateTranslations()`
2. Add font support in `GetFontForLanguage()`
3. Update documentation
4. Test thoroughly

## 📞 Support

- 🐛 **Bug Reports**: [GitHub Issues](../../issues)
- 💡 **Feature Requests**: [GitHub Issues](../../issues)
- 💬 **Discussions**: [GitHub Discussions](../../discussions)

## 🎯 Use Cases

Perfect for:
- **Indie Games**: Easy localization for global reach
- **Mobile Apps**: Multi-language mobile applications  
- **Educational Tools**: Learning applications with language support
- **Business Apps**: Corporate Unity applications with i18n needs
- **Prototypes**: Quick language support for testing

## 🔄 Version History

- **v1.0.0**: Initial release with 15 language support
- **v1.1.0**: Added testing framework and improved font handling
- **v1.2.0**: Cross-platform optimizations and build tools

## 🌟 Star This Repository

If this template helps your project, please ⭐ star this repository to help others discover it!

---

**Made with ❤️ for the Unity community**

*Helping developers create globally accessible games and applications*