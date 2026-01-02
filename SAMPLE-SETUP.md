# Sample Navisworks File Setup Guide

This guide shows you how to set up a test Navisworks file to use with the Clash Test Creator plugin.

## Quick Setup (5 minutes)

### Step 1: Open or Create a Navisworks File

1. Open Navisworks 2024
2. Open an existing model (NWF/NWD) OR create a new file with appended models
3. File → Save As → Save as NWF

### Step 2: Open Manage Search Sets

Press **Ctrl+F12** or:
- View tab → Workspaces → Search Sets

### Step 3: Create Folder Structure

Right-click in the Search Sets window and select "New Folder" to create:

#### Root Folders (2 required)

```
📁 1. DISCIPLINES
📁 2. CLASH TEST
```

### Step 4: Create Discipline Search Sets

**In "1. DISCIPLINES" folder**, create search sets for each discipline:

#### Create "ARCH" Search Set:
1. Right-click "1. DISCIPLINES" → Add Search
2. Name: `ARCH`
3. Add criteria:
   - Property: Category
   - Condition: Contains
   - Value: `Wall` OR `Floor` OR `Roof` OR `Door` OR `Window`
4. Click OK

#### Create "STRC" Search Set:
1. Right-click "1. DISCIPLINES" → Add Search
2. Name: `STRC`
3. Add criteria:
   - Property: Category
   - Condition: Contains
   - Value: `Structural` OR `Column` OR `Beam` OR `Framing`
4. Click OK

#### Create "MEP" Search Set:
1. Right-click "1. DISCIPLINES" → Add Search
2. Name: `MEP`
3. Add criteria:
   - Property: Category
   - Condition: Contains
   - Value: `Mechanical` OR `Electrical` OR `Plumbing` OR `Duct` OR `Pipe` OR `Conduit`
4. Click OK

### Step 5: Create Selection Folders

**In "2. CLASH TEST" folder**, create subfolders:

1. Right-click "2. CLASH TEST" → New Folder → Name: `ARCH`
2. Right-click "2. CLASH TEST" → New Folder → Name: `STRC`
3. Right-click "2. CLASH TEST" → New Folder → Name: `MEP`

### Step 6: Create Selection Search Sets

#### For ARCH folder:

**Floors:**
1. Right-click "ARCH" folder → Add Search
2. Name: `Floors`
3. Add criteria:
   - Property: Category
   - Condition: Equals
   - Value: `Floors`
4. Click OK

**Walls:**
1. Right-click "ARCH" folder → Add Search
2. Name: `Walls`
3. Add criteria:
   - Property: Category
   - Condition: Equals
   - Value: `Walls`
4. Click OK

#### For STRC folder:

**Structural Columns:**
1. Right-click "STRC" folder → Add Search
2. Name: `Structural Columns`
3. Add criteria:
   - Property: Category
   - Condition: Contains
   - Value: `Column`
4. Click OK

**Structural Framing:**
1. Right-click "STRC" folder → Add Search
2. Name: `Structural Framing`
3. Add criteria:
   - Property: Category
   - Condition: Contains
   - Value: `Framing` OR `Beam`
4. Click OK

#### For MEP folder:

**Domestic Water:**
1. Right-click "MEP" folder → Add Search
2. Name: `Domestic Water`
3. Add criteria:
   - Property: Category
   - Condition: Contains
   - Value: `Pipe`
   - AND Property: Item → Type Name
   - Condition: Contains
   - Value: `Domestic` OR `Water`
4. Click OK

**Conduit:**
1. Right-click "MEP" folder → Add Search
2. Name: `Conduit`
3. Add criteria:
   - Property: Category
   - Condition: Contains
   - Value: `Conduit`
4. Click OK

**Exhaust Air:**
1. Right-click "MEP" folder → Add Search
2. Name: `Exhaust Air`
3. Add criteria:
   - Property: Category
   - Condition: Contains
   - Value: `Duct`
   - AND Property: Item → Type Name
   - Condition: Contains
   - Value: `Exhaust` OR `Return`
4. Click OK

### Step 7: Verify Structure

Your final structure should look like:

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
      📄 Exhaust Air
```

### Step 8: Test Search Sets

Before running the plugin, verify each search set works:

1. Select a search set
2. Click "Run" (or press F5)
3. Verify it selects geometry in the model
4. If nothing is selected, adjust the search criteria

**Note:** If your model doesn't have certain categories, modify the search criteria to match what your model actually contains.

## Alternative Model-Specific Setup

### For CAD-Heavy Models (DWG/DGN)

Use Layer-based searches instead:

**Example - ARCH folder:**
```
📄 A-WALL
📄 A-FLOOR
📄 A-CEILING
```

Search criteria:
- Property: Layer
- Condition: Equals
- Value: `A-WALL`

### For IFC Models

Use IFC Entity searches:

**Example - STRC folder:**
```
📄 IfcColumn
📄 IfcBeam
📄 IfcSlab
```

Search criteria:
- Property: Internal → Type
- Condition: Equals
- Value: `IfcColumn`

### For Multi-File Models

Use File-based searches:

**Example - By File:**
```
📄 Architecture.rvt
📄 Structure.rvt
📄 MEP.rvt
```

Search criteria:
- Property: File → File Name
- Condition: Equals
- Value: `Architecture.rvt`

## Tips for Your Actual Projects

### Best Practices

1. **Use consistent naming:**
   - Discipline codes (ARCH, STRC, MEP)
   - System names (match MEP naming convention)
   - Clear, descriptive names

2. **Create logical groupings:**
   - By level (Level 1, Level 2)
   - By system (Domestic Water, Sanitary)
   - By phase (Existing, New)

3. **Test before automating:**
   - Run each search set manually
   - Verify it selects what you expect
   - Adjust criteria as needed

4. **Document your structure:**
   - Keep a standard template
   - Use consistent folder names across projects
   - Save as a preset in the plugin

### Common Search Criteria

#### By Category (Revit)
```
Property: Category
Condition: Equals/Contains
Value: Walls, Floors, Pipes, Ducts, etc.
```

#### By Layer (CAD)
```
Property: Layer
Condition: Equals/Contains
Value: A-WALL, S-BEAM, M-DUCT, etc.
```

#### By Level
```
Property: Item → Level
Condition: Equals
Value: Level 1, Level 2, etc.
```

#### By File
```
Property: File → File Name
Condition: Equals/Contains
Value: Architecture.rvt
```

#### By Custom Property
```
Property: LcOaNode → Design Option
Property: Item → Department
Property: Item → Phase Created
```

## Troubleshooting Setup

### "Search set returns no results"

**Check:**
1. Property names match your model
2. Values are spelled correctly
3. Condition is appropriate (Equals vs Contains)
4. Model actually contains those elements

### "Plugin says folder not found"

**Check:**
1. Exact folder name (case-insensitive but spelling matters)
2. Folder is at root level (not nested)
3. Search Sets window is showing latest changes

### "No matching folder in Clash Test folder"

**Check:**
1. Subfolder name matches discipline name exactly
2. Subfolder is directly under "2. CLASH TEST"
3. Not using groups/nested folders

## Save Your Work

1. File → Save (Ctrl+S)
2. Save the search sets with the model
3. Test the plugin
4. Save as template for future projects

## Next Steps

After setup:
1. Save the file
2. Run the Clash Test Creator plugin
3. Click "Validate" to verify structure
4. Click "Preview Tests" to see what will be created
5. Click "Create Tests" to generate clash tests
6. Open Clash Detective to view results

---

**Ready to use the plugin!** Refer to QUICKSTART.md for usage instructions.
