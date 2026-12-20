# Project M.A.R.T.H.A. — Mixed Reality for Biomedical Training

**Medical Augmented Reality Training for Hardware Assistance**

A university research project by **Manuel Eduardo Pabón Rodrigo**, first and corresponding author, developed at Universidad Politécnica de Chiapas with academic collaborators (2025).

M.A.R.T.H.A. explores the use of immersive training to improve access to biomedical equipment manuals, videos and interactive learning resources. The original application was designed for Meta Quest 3S in Unity, with complementary VR and passthrough AR experiences.

## Published research & original screenshots

**Plataforma de capacitación en mantenimiento preventivo de equipos médicos con realidad mixta en Meta Quest**  
*Revista Tecnología Digital*, Vol. 15, No. 3 (2025), pp. 71–82 · ISSN 2007-9400.

**[Read the full scientific article (official PDF)](https://revistatecnologiadigital.com/pdf/15_03_007_plataforma_capacitaci%C3%B3n_mantenimiento_preventivo_equipos_medicos_realidad_mixta_Meta_Quest.pdf)**

| Original application | View the published screenshots |
| --- | --- |
| Main menu, virtual biomedical laboratory, video player and manual viewer | [Figure 2 — page 75](https://revistatecnologiadigital.com/pdf/15_03_007_plataforma_capacitaci%C3%B3n_mantenimiento_preventivo_equipos_medicos_realidad_mixta_Meta_Quest.pdf#page=5) |
| Mixed-reality passthrough interface | [Figure 3 — page 76](https://revistatecnologiadigital.com/pdf/15_03_007_plataforma_capacitaci%C3%B3n_mantenimiento_preventivo_equipos_medicos_realidad_mixta_Meta_Quest.pdf#page=6) |

The figures show the original 2025 application, not the recovered desktop starter. The PDF and figures remain hosted by the journal; this repository links to them rather than redistributing copies.

## What I developed

- A VR laboratory with interactive equipment models, audio guidance and multimedia access.
- A passthrough AR experience with movable information panels and hand tracking.
- A custom paginated technical-manual viewer.
- A Unity scene-based application with a menu and distinct training modules.

The original project was evaluated with nine biomedical engineering students; the preliminary System Usability Scale (SUS) score was **88.1 ± 8.9 / 100**. This measures perceived usability, not clinical efficacy or learning outcomes.

## Technology

| Original project | Portfolio reconstruction |
| --- | --- |
| Unity 6 (6000.0.46f1), C#, URP | Unity 6, C#; starter project with generated desktop scenes |
| Meta XR All-in-One 77.0.0, OpenXR, XR Interaction Toolkit | Representative scripts; XR integration not yet restored |
| Meta Quest 3S, controllers, hand tracking, passthrough | Desktop editor preview; no headset test performed |

## Architecture

```mermaid
flowchart TD
    Menu[Main menu] --> VR[Virtual laboratory]
    Menu --> AR[Passthrough training]
    Menu --> EL[Electrosurgery module]
    VR --> Media[Manual viewer / audio / video]
    AR --> Media
    EL --> Media
```

Four original compiled scenes were identified in the APK. The graph summarizes the historical design and is not a claim that all features work in the current reconstruction.

## Explore the portfolio

- [Research and publication](docs/research.md)
- [Recovery overview](docs/recovery.md)
- [Reconstructed Unity starter](unity-project/)
- [Setup and testing instructions](docs/getting-started.md)
- [Credits and resource rights](docs/credits.md)

### Status

This is a **portfolio recovery edition, not the original source tree**. The original build was statically analyzed, its Unity serialized data and multimedia streams recovered privately, and selected behaviors reimplemented as readable C# examples. The original clinical training content and proprietary assets are not distributed. Unity compilation, VR hardware testing and full scene restoration remain pending. There is no APK download in this repository.

> Research prototype. Not a substitute for manufacturer instructions or professional biomedical training.
