---
status: reviewed
updated: 2026-12-03
---
# 01.03 - Rendering text and image model

## Model

**fact**: The owned renderer converts retained WPF drawing operations to CPU-rendered surfaces.
PresentationCore retains visuals, drawing APIs, image ownership and text integration.
The selected dependencies are SkiaSharp 3.119.4 and HarfBuzzSharp 8.3.1.5.
Fontconfig and FreeType supply Linux font services.
No accelerated-rendering qualification is established.

Scientific image storage is separate from display conversion.
Gray16 and RGB48 source data must retain their format, precision, stride and ownership.
Display pixel differences do not authorize changes to scientific samples.

## Accepted policies

| Subject | Decision | Validation constraint |
| --- | --- | --- |
| Bidi and word classes | Use Unicode 17. | Preserve the bounded Unicode tests and record Windows differences. |
| Source derivatives | Maintain 34 attributed Unicode algorithm/data sources. | Preserve licenses and provenance. Do not import a platform framework. |
| Renderer sampling | Accept documented backend differences. | Preserve WPF modes and scientific samples. Do not claim Windows pixel identity. |
| Odd-width processing | Process every real pixel correctly. | Keep raw samples unchanged. Do not reproduce the original padding bug. |
| Cache image scaling | Use accepted area downsampling and linear enlargement. | Retain declared WIC/Fant differences and exact mirror behavior. |

## Documents and controls

The managed document layout serves selected NINA Markdown and editor use.
It uses the owned text formatter and renderer with real WPF document objects.
General printing, pagination and rich-text editing remain later qualification targets.
AvalonEdit, MdXaml and OxyPlot retain their application roles.

## Traceability

This model supports REQ-01, REQ-03 and REQ-05.
Implementation is in PresentationCore portability, text and imaging sources.
Read [[04 - Validation/07 - Scientific imaging results]] and [[04 - Validation/08 - Framing renderer results]].
Read [[05 - Decisions/0010 - Use managed document layout for NINA]] for document scope.

## Sources

- [Package profile](../../src/Portability/Packaging/PackageProfile.json).
- [[05 - Decisions/0004 - Maintain attributed Unicode 17 sources]]
- [[06 - Sources/01 - Conversation decision register#C02 - Unicode behavior]]
- [[06 - Sources/01 - Conversation decision register#C16 - Scientific processing differences]]
