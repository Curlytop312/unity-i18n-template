# Unity Font Setup Guide
## Required Fonts for Complete i18n Support

The I18n Template System supports 15 languages with automatic font switching. For complete functionality, you'll need to download and configure specific fonts for languages that require special character sets.

## Font Requirements by Language

### Latin-based Languages (Use Default Font)
- **English (EN)**: Any standard font
- **Spanish (ES)**: Any standard font  
- **Portuguese (PT)**: Any standard font
- **French (FR)**: Any standard font
- **German (DE)**: Any standard font
- **Italian (IT)**: Any standard font
- **Polish (PL)**: Any standard font
- **Turkish (TR)**: Any standard font
- **Vietnamese (VI)**: Any standard font
- **Indonesian (ID)**: Any standard font
- **Filipino/Tagalog (TL)**: Any standard font

### Languages Requiring Special Fonts

#### Thai (TH)
- **Recommended Font**: Noto Sans Thai
- **Download**: [Google Fonts - Noto Sans Thai](https://fonts.google.com/noto/specimen/Noto+Sans+Thai)
- **Alternative**: Kanit, Sarabun

#### Chinese Traditional (ZH-TW) 
- **Recommended Font**: Noto Sans TC
- **Download**: [Google Fonts - Noto Sans TC](https://fonts.google.com/noto/specimen/Noto+Sans+TC)
- **Alternative**: Source Han Sans TC

#### Korean (KO)
- **Recommended Font**: Noto Sans KR
- **Download**: [Google Fonts - Noto Sans KR](https://fonts.google.com/noto/specimen/Noto+Sans+KR)
- **Alternative**: Malgun Gothic

#### Japanese (JA)
- **Recommended Font**: Noto Sans JP
- **Download**: [Google Fonts - Noto Sans JP](https://fonts.google.com/noto/specimen/Noto+Sans+JP)
- **Alternative**: Source Han Sans JP

## Unity Setup Instructions

### Step 1: Download Fonts
1. Visit the Google Fonts links above
2. Download the recommended fonts for your target languages
3. Extract the font files (usually .ttf or .otf format)

### Step 2: Import Fonts to Unity
1. Create a folder in your Unity project: `Assets/Fonts/`
2. Drag the downloaded font files into this folder
3. Unity will automatically import them as Font assets

### Step 3: Create TextMesh Pro Font Assets
1. In Unity, go to **Window > TextMeshPro > Font Asset Creator**
2. For each imported font:
   - Set **Source Font File** to your imported font
   - Set **Sampling Point Size** to 36-48 for good quality
   - Set **Padding** to 5
   - Set **Packing Method** to Fast
   - For Asian fonts, set **Character Set** to Unicode Range and include:
     - Basic Latin (U+0020-U+007F)
     - Latin-1 Supplement (U+0080-U+00FF)  
     - Language-specific ranges as needed
   - Click **Generate Font Atlas**
   - Click **Save** and name it appropriately (e.g., "NotoSansTC_TMP")

### Step 4: Configure I18nTemplateManager
1. Find your I18nTemplateManager GameObject in the scene
2. In the Inspector, assign your created TMP Font Assets:
   - **Default Font**: Any standard font for Latin languages
   - **Chinese Font**: Your Chinese TMP Font Asset
   - **Korean Font**: Your Korean TMP Font Asset  
   - **Thai Font**: Your Thai TMP Font Asset
   - **Japanese Font**: Your Japanese TMP Font Asset

### Step 5: Test Font Switching
1. Add the `I18nTemplateTester` script to a GameObject
2. Run the scene
3. Press **Space** to cycle through languages
4. Verify fonts change appropriately for each language

## Alternative Setup: Use Unity Package

If you prefer a complete setup with fonts included:

1. Download the complete Unity Package from the releases
2. Import the package into your project
3. The package includes pre-configured TMP Font Assets
4. Add the I18nTemplateManager prefab to your scene

## Troubleshooting

### Fonts Not Switching
- Verify TMP Font Assets are assigned in I18nTemplateManager
- Check that font assets are properly generated with correct character sets
- Ensure your UI components are using TextMeshPro components (not legacy Text)

### Missing Characters
- Regenerate your TMP Font Assets with broader Unicode ranges
- For Asian languages, ensure you include the appropriate Unicode blocks
- Consider increasing the texture atlas size for complex fonts

### Performance Issues
- Use smaller texture atlas sizes for mobile builds
- Consider creating separate font variants for different text sizes
- Optimize character sets to include only needed characters

## Font Licensing Notes

- **Noto Fonts**: Open Font License, free for commercial use
- **Source Han Fonts**: Open Font License, free for commercial use
- Always verify licensing terms before using fonts in commercial projects

## Integration with Your Project

The I18n Template system is designed to be drop-in compatible:

1. Copy all scripts to your project
2. Set up fonts as described above
3. Use `I18nText` components on your UI elements
4. Use `I18nLanguageDropdown` for language selection
5. Access translations via `I18nTemplateManager.Instance.GetText(key)`

The template includes 50+ pre-translated UI terms in all 15 languages, giving you an instant foundation for multilingual Unity projects.