# ⚡ Two Wattmeter VR Lab — Unity XR Project

A complete Virtual Reality educational laboratory for 3-phase power measurement using the Two Wattmeter Method.

Built with Unity 2022.3 LTS + XR Interaction Toolkit + OpenXR.  
Supports Meta Quest 2/3, PC VR (SteamVR), and WebXR.

---

## Formulas

```
W1 = VL × IL × cos(30° − φ)
W2 = VL × IL × cos(30° + φ)
P  = W1 + W2
Q  = √3 × (W1 − W2)
PF = cos(φ) = P / S
```

---

## Project Structure

```
Assets/
  Scripts/
    TwoWattmeterSystem.cs   ← Core simulation engine
    VRWireConnector.cs      ← Wire grab-and-snap interaction
    WattmeterDisplay.cs     ← Needle + digital display
    ResultsPanel.cs         ← UI results + PF calculation
    LabManager.cs           ← 10-step lab flow + scoring
  Scenes/                   ← Create LabScene.unity here
  Prefabs/                  ← Save wire/wattmeter prefabs
  Materials/                ← URP materials
  Audio/                    ← Sound effects
Docs/                       ← All guides and documents
Packages/
  manifest.json             ← Auto-installs Unity packages
ProjectSettings/
  ProjectVersion.txt        ← Unity 2022.3 LTS
.gitignore
README.md
```

---

## How to Open in Unity

1. Clone or download this repository
2. Open **Unity Hub** → **Open** → **Add project from disk**
3. Select this folder
4. Unity auto-installs all packages from manifest.json
5. Create new scene: `Assets/Scenes/LabScene.unity`

---

## Platform Support

| Platform | SDK | Notes |
|----------|-----|-------|
| Meta Quest 2/3 | OpenXR | Recommended |
| PC VR (SteamVR) | OpenXR | High quality |
| WebXR | WebGL | Browser-based |

---

*Unity 2022.3 LTS · XR Interaction Toolkit 2.5 · OpenXR · TextMeshPro*
