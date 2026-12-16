# Underwater movement · Unity scene archive

This early Unity study explores motion and camera perspective in an underwater scene. The repository preserves scene assets and C# components from the prototype.

## Why time belongs in an animation update

If an object advances one degree every frame, the apparent speed depends on how many frames the computer draws. The component instead expresses its speed in degrees per second and scales each update by elapsed time.

| Illustrative frame rate | Rotation per frame at the default setting | Rotation after one second |
|---|---:|---:|
| 30 FPS | 2° | 60° |
| 60 FPS | 1° | 60° |
| 120 FPS | 0.5° | 60° |

These are calculated examples. A running scene can have uneven frame times, so a practical check would compare the angle after the same elapsed interval in each run.

## Implementation

Inspect [the scene](DemoGame.unity) and [the rotation component](rotate_X.cs). The rotation speed is exposed in degrees per second, with a default of 60. Multiplying by frame time keeps a constant angular speed across frame rates.

A complete run needs the original Unity project metadata and compatible assets. This snapshot lacks `ProjectSettings` and a package manifest. The original author also linked an [external asset archive](https://www.dropbox.com/s/tl5dyw7ozspyq9j/Assets.zip?dl=0), whose availability is unverified.

## Local check

```sh
git ls-files -- DemoGame.unity rotate_X.cs
```

## Verification and limits

The scene and rotation source are tracked. The timing change has been reviewed at source level. No Unity build or gameplay result is claimed.
