# Underwater movement · A Unity timing study

In this submarine scene I wanted to understand why the same movement could feel different on two computers. Rotating by one degree per frame looks right at 60 frames per second. At 30, it takes twice as long to turn.

[The C# component](rotate_X.cs) exposes a default speed of 60 degrees per second. It multiplies that value by `Time.deltaTime` on each update and applies the result around the local X axis.

| Illustrative frame rate | Rotation per frame at the default setting | Rotation after one second |
|---|---:|---:|
| 30 FPS | 2° | 60° |
| 60 FPS | 1° | 60° |
| 120 FPS | 0.5° | 60° |

These are calculated values. The more revealing case is two uneven frames of 10 ms and 40 ms. Their rotations should add to `0.6° + 2.4° = 3°`, the same as one 50 ms update. That gives me a check for the movement rule even when frame timing varies.

The [scene](DemoGame.unity) and component are tracked. This archive lacks `ProjectSettings` and a package manifest. The review covered source only. Unity playback and gameplay remain unverified.

<details>
<summary>Inspect the partial archive</summary>

```sh
git ls-files -- DemoGame.unity rotate_X.cs
```

This lists the tracked files without opening the scene. A build requires the original project metadata and compatible assets. The original [external asset archive](https://www.dropbox.com/s/tl5dyw7ozspyq9j/Assets.zip?dl=0) is linked for provenance. Its availability is unverified.

</details>
