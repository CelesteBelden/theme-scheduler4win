# Icon Placeholders

This directory contains placeholder files for the application icons. You should replace these with actual .ico files.

## Required Icons

### app-icon.ico
The main application icon used for:
- Application executable
- Settings window
- Installer

**Recommended sizes**: 16x16, 32x32, 48x48, 256x256 pixels
**Format**: ICO (Windows Icon)

### tray-light.ico
System tray icon when in light theme mode.

**Recommended sizes**: 16x16, 32x32 pixels
**Format**: ICO
**Appearance**: Should be visible on light taskbar backgrounds

### tray-dark.ico
System tray icon when in dark theme mode.

**Recommended sizes**: 16x16, 32x32 pixels
**Format**: ICO
**Appearance**: Should be visible on dark taskbar backgrounds

## Creating Icons

You can create .ico files using:
- **Online tools**: [favicon.io](https://favicon.io), [icoconvert.com](https://icoconvert.com)
- **Graphics software**: Adobe Photoshop, GIMP (with ICO plugin), Inkscape
- **Icon editors**: IcoFX, Greenfish Icon Editor Pro

## Design Recommendations

### App Icon
- Simple, recognizable design
- Represents theme/day-night concept
- Colors: Consider using sun/moon imagery or light/dark contrast
- Clear at small sizes (16x16)

### Tray Icons
- Minimal design (very small display area)
- High contrast
- Distinct between light and dark versions
- Monochrome or simple 2-color design works best

### Example Concepts
- 🌓 Half moon for theme switching
- 🌗 Sun/moon combination
- 🎨 Palette with light/dark sections
- ☀️🌙 Simple sun or moon shapes

## Installation

Once you have your .ico files:
1. Replace the placeholder files in this directory
2. Ensure filenames match exactly: `app-icon.ico`, `tray-light.ico`, `tray-dark.ico`
3. Rebuild the project

The build process will automatically copy these to the output directory.
