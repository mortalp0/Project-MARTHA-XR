# Getting started

The portfolio starter uses Unity 6 and C#. It is intentionally independent of the Meta XR SDK to make the reconstructed architecture approachable.

1. Install Unity 6000.0.46f1 through Unity Hub.
2. Select **Add project from disk** and open the `unity-project` folder.
3. Allow Unity to resolve its built-in packages and compile the scripts.
4. In the Editor choose **MARTHA > Generate Portfolio Demo**. This creates four new illustrative scenes, adds them to Build Settings and opens the menu. It refuses to overwrite existing generated scenes.
5. Press Play. Navigate with mouse clicks between scenes, open the example manual gallery and switch pages.
6. Inspect the scripts in `Assets/MARTHA/Scripts` and the scene-generation code in `Assets/MARTHA/Editor`.

The example panels are illustrative portfolio content, not actual preventive-maintenance instructions. The AR and electrosurgery scenes are placeholders describing the original modules. To use the audio/video scripts, assign an authorized AudioClip or VideoClip in the editor and wire the public methods to interaction events. If the desktop UI ignores input, select Input Manager (Old) or Both in Project Settings > Player > Active Input Handling.

## Verification checklist (pending Unity installation)

- Unity imports the project with no compilation errors.
- Generate Portfolio Demo creates four scenes.
- The menu opens each scene and Back returns to the menu.
- Previous/Next buttons respect the first and last page.
- No original APK, extracted media or third-party assets are in the public repository.
- Before any headset release, restore XR settings and test tracking, passthrough, interaction and compatibility on Quest 3S.

The static source and archive were checked; Unity and headset execution are not yet verified.
