# Kawaii Monsters v1.0.0

Developed in Unity 6000.5.9f1. Use a Unity 6 Universal Render Pipeline project.
The shared demos use Universal RP 17.6.0, Input System 1.20.0 and Unity UI 2.5.0
(includes TextMeshPro). Import the
whole .unitypackage. Each character pack works on its own, and packs can be
installed together. Tools and shared demo content use the same asset identities
across packs and coexist with Little Monsters.

## Customize colors

1. Select a Kawaii prefab in the Project window or an instance in the Scene.
2. Open **Kawaii Character Colors**. Adjust Hue, Color Intensity, Grayscale,
   Black Point, Gray Point and White Point. **Randomize Colors** rolls hue and
   intensity and keeps your grayscale and level settings. **Reset Colors**
   restores the original palette.
3. In the Inspector preview, select an animation to check the palette during
   playback. Scene instances update in the Scene view as you edit.

Choose **Apply Palette to Prefab** to persist the draft on the selected prefab,
or drag another Kawaii prefab into **Target Prefab** to transfer it. Choose
**Save as New Prefab** to create a prefab variant that shares the source
sprites, material and animations. The original prefab keeps its palette.
**Save Palette Preset** creates a reusable .asset. Drag it into **Load Palette
Preset** on another character to reuse those six values. Resetting a draft
in the Project window takes effect on the prefab asset when you apply it.

At runtime, call `SetPalette`, `UsePreset`, `RandomizeColors` or `ResetColors`
on `KawaiiCharacterColors`. Palette values are stored per character and
applied through its SpriteRenderer. Prefab variants and presets do not
duplicate textures. The supplied unlit palette material is for URP.

## Animations and demos

Each pack includes 10 characters, eight clips per character, Animator
controllers, prefabs, portraits and original transparent 4096 × 4096 PNG
atlases on a 512 × 512 px frame grid. Animation metadata preserves FPS, the
authored sequence and a fixed pivot. Unity prefabs use 256 pixels per unit.
The PNG files retain their original color and resolution. Unity imports the
atlases at full resolution with high-quality texture compression.

Animator states are `idle`, `happy`, `cry`, `walk`, `attack`, `jump`, `hit`
and `death`. Idle is the default. Death/Sleep plays once and holds the last
pose. From a script use, for example, `Animator.Play("attack")`.

To try the shared demos, in a demo project choose **Tools → Rubys Studio →
Configure Demos** and open **Monster Atelier/Demo/Shared/Demo Menu.unity**.
The shared demos discover imported packs automatically. The shared menu and
Atelier retain their Little Monsters artwork and headings. Each Kawaii pack
includes a themed Star Spark projectile for Mini Survivor.

Personal and commercial use in finished projects is allowed. Credit to
Ruby’s Studio is optional. Standalone redistribution and resale are prohibited.
The original character artwork was created with AI assistance. Shared third
party notices and licenses are in the package.
