# Unity Build Automation

Editor version configured for this project:

- Unity 2020.3.48f1 (LTS)

Use the exact editor version `2020.3.48f1` in Unity Build Automation. The project was originally marked as Unity 2022.3.62f3; this change updates the editor marker for the 2020.3 LTS build target.

Note: Unity does not officially support downgrading a project. If the build agent reports package incompatibilities, resolve or downgrade the affected packages in `Packages/manifest.json` and regenerate `Packages/packages-lock.json` using Unity 2020.3.48f1.
