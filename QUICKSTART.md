# Quick Start Guide - Clash Test Creator

## 5-Minute Setup

### Prerequisites
✓ Navisworks 2024 installed
✓ Open NWF or NWD file with search sets

### Installation
1. Run `ClashTestCreator-Setup.msi`
2. Click "Install"
3. Restart Navisworks
4. Find "Clash Tools" tab in ribbon

### First Use

#### Step 1: Prepare Your Search Sets

Create this folder structure in Manage Search Sets (Ctrl+F12):

```
📁 1. DISCIPLINES
   📄 ARCH
   📄 STRC
   📄 MEP

📁 2. CLASH TEST
   📁 ARCH
      📄 Floors
      📄 Walls
   📁 STRC
      📄 Structural Columns
      📄 Structural Framing
   📁 MEP
      📄 Domestic Water
      📄 Conduit
```

**Notes:**
- Folder names can be anything (e.g., "Disciplines", "DISC", "Trades")
- Discipline names can be anything (e.g., "Architecture", "Mechanical")
- Subfolder names MUST match discipline names
- Search sets are your actual search criteria

#### Step 2: Run the Tool

1. Click **"Clash Test Creator"** button (Clash Tools tab)

2. Enter folder names:
   - **Discipline Folder:** `1. DISCIPLINES`
   - **Clash Test Folder:** `2. CLASH TEST`

3. Click **"Validate"**
   - ✓ Should show "Structure is valid!"
   - If errors appear, follow the suggestions

4. Click **"Preview Tests"**
   - Shows what will be created
   - Example: "ARCH vs STRC", "ARCH vs MEP", "STRC vs MEP"

5. Click **"Create Tests"**
   - Confirm the dialog
   - Tests are created automatically!

#### Step 3: View Results

1. Open **Clash Detective** (Ctrl+F7)
2. See your new tests in the Tests list
3. Each test has proper selections already configured
4. Run the tests!

## Common Scenarios

### Scenario 1: Different Folder Names

If your folders are named differently:

```
📁 Disciplines        ← Enter this as "Discipline Folder"
📁 Clash Selections   ← Enter this as "Clash Test Folder"
```

The tool is flexible - use whatever names you have!

### Scenario 2: More Disciplines

Works with any number:

```
📁 1. DISCIPLINES
   📄 ARCH
   📄 STRC
   📄 MEP-PLUMBING
   📄 MEP-HVAC
   📄 MEP-ELECTRICAL
   📄 FIRE-PROTECTION
```

Will create: ARCH vs STRC, ARCH vs MEP-PLUMBING, ARCH vs MEP-HVAC, etc.
(All unique combinations!)

### Scenario 3: Empty Discipline Folders

If a discipline folder has no search sets:

```
📁 ARCH
   (empty)
```

The tool will:
1. Still create the tests
2. Use the discipline search set itself for selection
3. Show a suggestion to add search sets

### Scenario 4: Existing Tests

If tests already exist with the same names:

- ✓ **Overwrite existing clash tests** (checked) → Replaces them
- ☐ **Overwrite existing clash tests** (unchecked) → Skips them

## Tips & Tricks

### 💾 Save Presets

Save your configuration for reuse:
1. Configure once
2. Click "Save Preset..."
3. Name it (e.g., "Hospital Project")
4. Click "Load Preset..." next time

### 📅 Add Timestamps

Enable **"Add timestamp to test names"** to create:
- `ARCH vs STRC [2026-01-02 14-30]`

Useful for tracking different runs!

### 🔍 Browse for Folders

Don't remember the exact name?
- Click **"Browse..."** button
- Select from list of available folders

### ⚡ Keyboard Shortcuts

- **Ctrl+F12** → Open Manage Search Sets
- **Ctrl+F7** → Open Clash Detective

## Troubleshooting

### ❌ "Discipline folder 'X' not found"

**Solution:** Click "Browse..." and select the correct folder from the list

### ❌ "No matching folder in Clash Test folder"

**Problem:** You have a discipline "ARCH" but no "ARCH" subfolder in Clash Test folder

**Solution:**
1. Open Manage Search Sets (Ctrl+F12)
2. Create missing folders under your Clash Test folder
3. Name them exactly like your disciplines

### ⚠️ "Folder contains no search sets"

**Not an error!** The tool will still work, but suggests adding search sets.

**To add search sets:**
1. Create search criteria (Category = Walls, Level = 1, etc.)
2. Save them in the discipline subfolder
3. Re-run the tool

### ❌ Tests created but selections are empty

**Cause:** Search sets don't match any geometry

**Solution:**
1. Manually run your search sets first
2. Verify they return results
3. Check search criteria (Hidden elements? Correct categories?)

## Next Steps

1. ✓ Tests created
2. Open Clash Detective (Ctrl+F7)
3. Configure test settings (Tolerance, etc.)
4. Run clash tests
5. Review results!

## Support

- 📖 Full documentation: `README.md`
- 🐛 Issues: Contact your BIM manager
- 💡 Feature requests: Welcome!

## Video Tutorial

[Link to video tutorial if available]

---

**Questions?** Check the full README.md for detailed documentation.
