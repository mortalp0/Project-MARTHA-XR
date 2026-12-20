# Project M.A.R.T.H.A. — Mixed Reality for Biomedical Training

**Medical Augmented Reality Training for Hardware Assistance**

## About my project

I developed M.A.R.T.H.A. in 2025 as part of my Biomedical Engineering degree at Universidad Politécnica de Chiapas, with the aim of completing my graduation requirements and conducting scientific research. My objective was to explore how mixed reality could support the training of biomedical engineers in preventive maintenance of medical equipment.

I designed the original application for Meta Quest 3S using Unity and C#, integrating a virtual laboratory, interactive equipment models, technical manuals and multimedia guides, as well as an augmented reality experience using passthrough. The work was developed with academic collaborators and led to a published scientific article, of which I am the first and corresponding author.

**Manuel Eduardo Pabón Rodrigo** — Biomedical Engineer · Project author and developer.

## Why this repository exists

A demonstration build of M.A.R.T.H.A. was presented at a science fair during my university studies. Unfortunately, the original Unity project files and source code were subsequently lost. The demonstration APK and the scientific article are the surviving records of the original development.

This repository is my effort to preserve, document and showcase that work. Its technical foundation is the APK that I presented at the science fair. For this portfolio, the preserved build was analyzed through static inspection and resource extraction to identify the original scenes, assets, architecture and code metadata. The available C# examples were reconstructed using that evidence and the published research, rather than recovered as an intact copy of the original source code.

My goal is to make the development process, research outcomes and technical design accessible as part of my professional portfolio, while respecting the rights of my collaborators and third-party asset creators.

## Original application gallery

These five screenshots were previously shared on my [LinkedIn project portfolio](https://www.linkedin.com/in/mpabonr/) and show the original M.A.R.T.H.A. application, not the reconstructed Unity starter.

![M.A.R.T.H.A. Beta 1.8 main menu with VR and AR modes](docs/martha-main-menu.jpg)

*Main menu — access to the virtual and augmented reality experiences.*

| Virtual workbench | Simulated hospital room |
| --- | --- |
| ![Biomedical workbench with medical equipment and training resources](docs/martha-workbench.jpg) | ![Virtual hospital room with a patient bed and instructional video panel](docs/martha-virtual-room.jpg) |

| Interactive equipment inspection | Augmented reality tablet |
| --- | --- |
| ![Virtual equipment inspection using interactive tools](docs/martha-equipment-interaction.jpg) | ![AR tablet interface with service manual and hand tracking](docs/martha-ar-tablet.jpg) |

These screenshots are provided as portfolio documentation. Visible institutional marks, equipment models and third-party materials remain subject to their respective rights; the underlying resources and manuals are not included.

## Published research & original screenshots

**Plataforma de capacitación en mantenimiento preventivo de equipos médicos con realidad mixta en Meta Quest**

*Revista Tecnología Digital*, Vol. 15, No. 3 (2025), pp. 71–82 · ISSN 2007-9400.

**[Read the full scientific article (official PDF)](https://revistatecnologiadigital.com/pdf/15_03_007_plataforma_capacitaci%C3%B3n_mantenimiento_preventivo_equipos_medicos_realidad_mixta_Meta_Quest.pdf)**

| Original application | View the published screenshots |
| --- | --- |
| Main menu, virtual biomedical laboratory, video player and manual viewer | [Figure 2 — page 75](https://revistatecnologiadigital.com/pdf/15_03_007_plataforma_capacitaci%C3%B3n_mantenimiento_preventivo_equipos_medicos_realidad_mixta_Meta_Quest.pdf#page=5) |
| Mixed-reality passthrough interface | [Figure 3 — page 76](https://revistatecnologiadigital.com/pdf/15_03_007_plataforma_capacitaci%C3%B3n_mantenimiento_preventivo_equipos_medicos_realidad_mixta_Meta_Quest.pdf#page=6) |

The figures show the original 2025 application, not the recovered desktop starter. The official PDF and its numbered figures remain hosted by the journal; this repository links to them rather than redistributing copies of the publication.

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

## Open to collaboration and student mentorship

I am sharing this project not only to document my academic work, but also to contribute to the continued development of biomedical research and emerging technologies. I am open to collaborating with students, researchers and developers interested in applying augmented reality, virtual reality and mixed reality to biomedical engineering.

If you are working on a university project, a research initiative or an application in this field, I would be happy to share my experience, offer guidance where I can, and exchange ideas about development, implementation and research. My goal is to help others build on these technologies and encourage innovation in biomedical engineering.

Feel free to contact me directly:

- [LinkedIn — Eduardo Pabón](https://www.linkedin.com/in/mpabonr/)
- [Email — manuel.pabonr@outlook.com](mailto:manuel.pabonr@outlook.com)
- [GitHub — @mortalp0](https://github.com/mortalp0)

### Status

This is a **portfolio recovery edition, not the original source tree**. It is based on the science-fair demonstration APK. Its Unity serialized data and multimedia streams were recovered privately, and selected behaviors were reimplemented as readable C# examples. The original clinical training content and proprietary assets are not distributed. Unity compilation, VR hardware testing and full scene restoration remain pending. There is no APK download in this repository.

> Research prototype. Not a substitute for manufacturer instructions or professional biomedical training.
