# Creating the v1.0.0 Release

The automated release creation is having issues with the git executable path in this environment. Here's how to create the release manually:

## Option 1: Using GitHub Web Interface (Recommended)

1. **Go to the releases page:**
   https://github.com/lakshanmodules/cadence-windows/releases/new

2. **Fill in the release form:**
   - **Choose a tag:** `v1.0.0` (already exists)
   - **Release title:** `Cadence for Windows v1.0.0 — 100% Parity`
   - **Description:** Copy the contents of `installer/RELEASE-NOTES.md`

3. **Upload the portable package:**
   - Drag and drop: `installer/Output/Cadence-Portable-1.0.0.zip` (15 MB)

4. **Click:** "Publish release"

## Option 2: Using GitHub CLI (If git path issues are resolved)

```cmd
cd C:\Users\Lakshan\Cadence-Windows

# Set git executable (if needed)
set GIT_EXECUTABLE=C:\Program Files\Git\cmd\git.exe

# Create release
gh release create v1.0.0 ^
  --title "Cadence for Windows v1.0.0 — 100% Parity" ^
  --notes-file installer\RELEASE-NOTES.md ^
  installer\Output\Cadence-Portable-1.0.0.zip
```

## Option 3: Using GitHub API with curl

```cmd
cd C:\Users\Lakshan\Cadence-Windows

# Create release (without upload)
curl -X POST ^
  -H "Authorization: token YOUR_GITHUB_TOKEN" ^
  -H "Accept: application/vnd.github+json" ^
  https://api.github.com/repos/lakshanmodules/cadence-windows/releases ^
  -d "{\"tag_name\":\"v1.0.0\",\"name\":\"Cadence for Windows v1.0.0 — 100% Parity\",\"body\":\"See installer/RELEASE-NOTES.md\"}"

# Upload asset (separate step)
curl -X POST ^
  -H "Authorization: token YOUR_GITHUB_TOKEN" ^
  -H "Accept: application/vnd.github+json" ^
  -H "Content-Type: application/zip" ^
  --data-binary @installer\Output\Cadence-Portable-1.0.0.zip ^
  "https://uploads.github.com/repos/lakshanmodules/cadence-windows/releases/RELEASE_ID/assets?name=Cadence-Portable-1.0.0.zip"
```

## After Creating the Release

Once the release is published, update the README with working download links:

```cmd
cd C:\Users\Lakshan\Cadence-Windows

# Edit README.md and update the "Option 3: GitHub Release" section to:
```

```markdown
### Option 3: Download Pre-built Package

**[⬇️ Download Cadence-Portable-1.0.0.zip](https://github.com/lakshanmodules/cadence-windows/releases/download/v1.0.0/Cadence-Portable-1.0.0.zip)** (15 MB)

No build required. Extract and run:
- `Cadence.exe` — Main WPF application
- `cadence.exe` — CLI tool (27 commands)
```

Then commit and push:

```cmd
git add README.md
git commit -m "Update README with working download links"
git push origin main
```

## Files Ready for Release

- ✅ `installer/Output/Cadence-Portable-1.0.0.zip` (15 MB) — Ready to upload
- ✅ `installer/RELEASE-NOTES.md` — Ready to use as release description
- ✅ Tag `v1.0.0` — Already pushed to GitHub

## Release URL (After Creation)

Once created, the release will be available at:
https://github.com/lakshanmodules/cadence-windows/releases/tag/v1.0.0

Direct download link:
https://github.com/lakshanmodules/cadence-windows/releases/download/v1.0.0/Cadence-Portable-1.0.0.zip