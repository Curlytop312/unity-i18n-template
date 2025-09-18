# Unity Package Creation Guide
## Creating .unitypackage for Distribution

This guide explains how to create a Unity package file from the I18n Template system for easy distribution and import into other Unity projects.

## Method 1: Using Unity Editor (Recommended)

### Step 1: Prepare Your Project
1. Ensure all I18n Template scripts are in your project
2. Create or verify folder structure:
   ```
   Assets/
   ├── Scripts/
   │   ├── I18nTemplateManager.cs
   │   ├── I18nLanguageDropdown.cs
   │   ├── I18nText.cs
   │   └── I18nTemplateTester.cs
   ├── Fonts/ (if including fonts)
   │   └── [Font assets]
   └── Prefabs/ (optional)
       └── I18nTemplateManager.prefab
   ```

### Step 2: Create the Package
1. In Unity Editor, select all assets you want to include:
   - Hold **Ctrl** (Windows) or **Cmd** (Mac)
   - Click on Scripts folder
   - Click on Fonts folder (if including)
   - Click on any prefabs you want to include

2. Right-click on the selected items
3. Choose **Export Package...**

### Step 3: Configure Export Settings
1. In the Export Package dialog:
   - **Package name**: `I18nTemplate_v1.0.unitypackage`
   - **Include dependencies**: ✓ Checked
   - **Include Library assets**: ✗ Unchecked
   - Review the list of assets to ensure all required files are included

2. Click **Export...**
3. Choose save location and name your package file

## Method 2: Scripts Only Package

For a minimal package without fonts (users download fonts separately):

### Assets to Include
```
Assets/
└── I18nTemplate/
    ├── Scripts/
    │   ├── I18nTemplateManager.cs
    │   ├── I18nLanguageDropdown.cs
    │   ├── I18nText.cs
    │   └── I18nTemplateTester.cs
    └── Documentation/
        ├── README.md
        ├── FONT_SETUP_GUIDE.md
        └── INTEGRATION_GUIDE.md
```

### Export Process
1. Create a new folder: `Assets/I18nTemplate/`
2. Move all template scripts into `Assets/I18nTemplate/Scripts/`
3. Add documentation files to `Assets/I18nTemplate/Documentation/`
4. Select the entire `I18nTemplate` folder
5. Export as package: `I18nTemplate_ScriptsOnly_v1.0.unitypackage`

## Method 3: Complete Package with Fonts

For a full package including pre-configured fonts:

### Required Steps
1. Download and configure all recommended fonts (see FONT_SETUP_GUIDE.md)
2. Create TMP Font Assets for all special languages
3. Create a prefab with I18nTemplateManager configured with all fonts
4. Test the complete setup thoroughly

### Package Structure
```
Assets/
└── I18nTemplate/
    ├── Scripts/
    │   └── [All template scripts]
    ├── Fonts/
    │   ├── TMP_FontAssets/
    │   │   ├── DefaultFont_TMP.asset
    │   │   ├── ChineseFont_TMP.asset
    │   │   ├── KoreanFont_TMP.asset
    │   │   ├── ThaiFont_TMP.asset
    │   │   └── JapaneseFont_TMP.asset
    │   └── SourceFonts/
    │       └── [Original font files]
    ├── Prefabs/
    │   └── I18nTemplateManager.prefab
    └── Documentation/
        └── [All documentation files]
```

## Package Testing

Before distributing your package:

1. **Create a new Unity project**
2. **Import your package**
3. **Test basic functionality**:
   - Create a scene with UI elements
   - Add I18nTemplateManager prefab
   - Add I18nText components to text elements
   - Test language switching
   - Verify font switching works correctly

4. **Test in different Unity versions**:
   - Test in minimum supported Unity version (2020.3 LTS+)
   - Test in latest Unity LTS version
   - Document any version-specific issues

## Distribution Checklist

Before releasing your package:

- [ ] All scripts compile without errors
- [ ] All required dependencies are included
- [ ] Font assets are properly configured (if included)
- [ ] Documentation is complete and accurate
- [ ] Package has been tested in clean Unity project
- [ ] Version number is clearly indicated
- [ ] License information is included
- [ ] File size is reasonable for intended distribution method

## Version Management

Use semantic versioning for your packages:

- **v1.0.0**: Initial release
- **v1.0.1**: Bug fixes
- **v1.1.0**: New features, backward compatible
- **v2.0.0**: Breaking changes

Include version info in:
- Package filename
- README documentation
- Script comments/headers

## Distribution Options

### GitHub Releases
1. Upload .unitypackage file to GitHub releases
2. Include detailed release notes
3. Provide installation instructions

### Unity Asset Store
1. Follow Unity Asset Store submission guidelines
2. Include comprehensive documentation
3. Provide example scenes and tutorials

### Direct Distribution
1. Host .unitypackage file on your own server
2. Provide download links in documentation
3. Consider file size limitations

## Troubleshooting Package Creation

### Large File Size
- Exclude source font files if TMP assets are included
- Consider creating separate packages (scripts-only vs. complete)
- Compress textures in TMP font assets

### Missing Dependencies
- Always check "Include dependencies" when exporting
- Manually verify TextMeshPro is properly referenced
- Test import in clean project

### Import Errors
- Ensure all scripts are in correct namespaces
- Verify Unity version compatibility
- Check for conflicting asset names

## Example Package Creation Script

For automated package creation, you can use Unity's package export API:

```csharp
using UnityEngine;
using UnityEditor;

public class I18nPackageBuilder
{
    [MenuItem("I18n/Build Package")]
    static void BuildPackage()
    {
        string[] assetPaths = {
            "Assets/I18nTemplate/Scripts",
            "Assets/I18nTemplate/Documentation"
        };
        
        AssetDatabase.ExportPackage(
            assetPaths,
            "I18nTemplate_v1.0.unitypackage",
            ExportPackageOptions.Recurse
        );
        
        Debug.Log("Package created successfully!");
    }
}
```

This automation ensures consistent package creation and reduces manual errors.