# Underwater movement • Unity scene archive

This early Unity study explores motion and camera perspective in an underwater scene. The repository preserves scene assets and C# components from the prototype.

## How it works

Inspect [the scene](DemoGame.unity) and [the rotation component](rotate_X.cs). The rotation speed is exposed in degrees per second, with a default of 60. Multiplying by frame time keeps a constant angular speed across frame rates.

A complete run needs the original Unity project metadata and compatible assets. This snapshot lacks `ProjectSettings` and a package manifest. The original author also linked an [external asset archive](https://www.dropbox.com/s/tl5dyw7ozspyq9j/Assets.zip?dl=0), whose availability is unverified.

## Offline check

```sh
git ls-files -- DemoGame.unity rotate_X.cs
```

## Results and limits

The scene and rotation source are tracked. The timing change has been reviewed at source level. No Unity build or gameplay result is claimed.
