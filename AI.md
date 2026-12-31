# AI.md: 3d-unity-street (for coding agents)

`com.itkamianets.3d-unity-street`: assemblies `ITKamianets.Engine.Street` (runtime) and `ITKamianets.Engine.Street.Editor` (namespace `ITKamianets.Engine.Street.EditorTools`). Unity 6000.7, URP. Metres; the front of the building looks against the z axis, the road is at z = -13.

| File | Public API |
| --- | --- |
| `Runtime/DayLight.cs` | `DayLight`: `Sun`, `Camera`, `Tint`, `Clouds`, `Lamps`, `Use(lamps)`, `Show(hours)` |
| `Runtime/WeatherView.cs` | `Fall`, `WeatherView.Show(fall, white)` |
| `Runtime/Haze.cs`, `PlaceView.cs`, `Smoke.cs` | components |
| `Runtime/StreetColours.cs` | colours of nature and sky, `FloorKind` |
| `Editor/StreetBuilder.cs` | `StreetBuilder`: `Street`, `Grass`, `Across`, `Weather`; static `Tree`, `StreetLamp`, `Planter`, `Building`, `Houses`, `Car`, `Kerb`, `Sun`, `Look`, `BuildHaze` |
| `Editor/ShapeKit.cs` | `Begin`, `Soft`, `Round`, `Ball`, `Group`, `Paint`, `Glow`, `Floor`, `Bricks`, `Lawn`, `SnowyLawn`, `GrassSquare`, `GrassTuft` |
| `Editor/StreetModels.cs` | `Place`, `SizeOf` |

## Usage rules

- Call `ShapeKit.Begin()` once at the start of a build of a scene: it empties the file with the shapes.
- Lawns stay green in winter: snow lies thin on them.
- The haze is for first person only. From above the camera itself stands so far away that the building would fade.

## Traps

- The scene must be saved with fog on, or a build leaves its shaders out. `DayLight` switches it off, `Haze` on again.
- A glTF model looks along the other side of z: `StreetModels.Place` turns it, so do not turn it twice.
- Pictures get their import settings from the postprocessor in `StreetModels.cs`; a new picture must be `<id>.jpg`, `<id>-normal.jpg` or `<id>-light.jpg`.
