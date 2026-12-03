# Unity Build Automation

Editor version configured for this project:

- Unity 2020.3.49f1 (LTS)

The build log confirmed that Unity Build Automation mounts and runs exactly `2020.3.49f1`.

## Unity 2020 package compatibility

`com.unity.ai.navigation` is pinned to `1.0.0-exp.4`. The former `1.1.6` package requires Unity 2022.3 LTS and caused this Unity 2020 compiler error:

```text
NavMeshSurface.cs(651,31): error CS0103: The name 'PrefabStageUtility' does not exist in the current context
```

The lockfile was updated together with `Packages/manifest.json` so the Build Automation agent resolves the compatible package version.
