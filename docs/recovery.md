# Recovery overview

The original Unity project was unavailable, but the original Android APK and published article were preserved. A static recovery performed in December 2026 used Python to inspect the APK, decompress the UnityFS container, enumerate serialized objects and match embedded media against Unity resource offsets.

| Evidence | Result |
| --- | --- |
| Unity engine | 6000.0.46f1 |
| Android package | com.MARTHAProject.TrainingApp |
| Android version / visible menu | 1.8 / Beta 1.9 |
| Backend | IL2CPP, Release, ARM64, metadata v31 |
| APK | 317,568,827 bytes; CRC checks passed |
| UnityFS payload | 470,077,589 decompressed bytes in 19 nodes |
| Compiled scenes | 4 |
| Serialized objects | 14,369 |
| Separately extracted media (private) | 3 MP4 videos and 17 FSB audio banks |

SHA-256 of original APK: `256110b53dbd56fde5cf22c0c63dec701cf8d571427e383e5fe566becd20f998`.

Recovered video object names: `PromoBio`, `DefibTutorial` and `MantPrev`. They were extracted using exact serialized resource offsets and sizes; their contents and playback have not been reviewed. Audio banks are preserved in FSB format, not decoded to WAV.

## Original scene paths

- `Assets/Scenes/1 Menu.unity`
- `Assets/Scenes/HospitalPack/Hospital/DemoScene/2 VR.unity`
- `Assets/Scenes/3 AR.unity`
- `Assets/Scenes/4 ELECTRO.unity`

## Representative scripts

Original names and selected metadata symbols provide evidence of the project's design. Reimplemented source in the starter is **new code**, not a byte-for-byte decompilation.

| Original metadata identity | Reconstruction |
| --- | --- |
| SceneChanger / ChangeScene | Scene selection in generated starter scenes |
| ImageGalleryVR / ShowNextImage / ShowPreviousImage | Paginated text/illustration viewer |
| VideoToggleUIButton | Toggle a configured VideoPlayer |
| PlayAudioOnGrab | Trigger a configured AudioSource |
| ToggleMenuSmoothFollow | Toggle and smoothly follow a configured camera |
| ButtonImageToggleFade | Fade between two configured button images |

Compiled Mesh, Texture2D, Material, AnimationClip and MonoBehaviour objects were inventoried, not individually restored to editable Unity assets. Counts include Unity and SDK components. The local recovery folder is excluded from version control; it retains the serialized nodes, native binary, metadata, named media and object inventory. The APK is unchanged.

## Next steps

1. Reimport the private UnityFS files in a compatible AssetRipper release.
2. Use a compatible Cpp2IL version to inspect native method mappings; confirm behavior rather than assuming source equivalence.
3. Restore only assets whose rights are confirmed and replace the remainder with licensed alternatives.
4. Restore Meta XR/OpenXR, hand tracking, passthrough and the original interaction setup.
5. Validate the generated project in Unity and on Meta Quest 3S.

External tool downloads were unavailable in the recovery environment; Unity/AssetRipper/Cpp2IL were not run. No secrets review or license clearance of the original APK was completed.
