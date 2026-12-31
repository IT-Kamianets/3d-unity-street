# 3d-unity-street

What stands around a building: a street with houses, trees and cars, its weather and its light. The building in the middle belongs to the game.

### Install

In Unity open Window > Package Manager > + > Add package from git URL and enter the URL with the version tag:

```text
https://github.com/IT-Kamianets/3d-unity-street.git#v<version>
```

or add it to `Packages/manifest.json` of the game (pin a tag, never a branch):

```json
{
  "dependencies": {
    "com.itkamianets.3d-unity-street": "https://github.com/IT-Kamianets/3d-unity-street.git#v0.1.0"
  }
}
```

The versions are listed on the [releases page](https://github.com/IT-Kamianets/3d-unity-street/releases) with their changelog. Unity needs 6000.7 or newer.

### Logic

- `StreetBuilder` (editor): builds the ground, the road, the lawns, the grass, the far side of the street, the weather, the sun and the look of the picture. Its fields say how much place the building needs.
- `StreetModels` (editor): 20 models with real sizes and at most 3,000 triangles each (houses, offices, a station, trees, cars, lamps, a bus stop). `Place(parent, "maple")`.
- `ShapeKit` (editor): soft boxes, painted materials, floors, bricks, lawns and grass, all saved under `Assets/Generated`.
- `DayLight`, `WeatherView`, `Haze`, `PlaceView`, `Smoke` (runtime): the sun and the lamps follow the clock, rain and snow fall outside only, far houses fade in first person, and each part of the city has its own houses.

### Status

Used by Coffee Shop Business Simulator.
