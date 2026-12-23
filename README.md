# Day and Night for Multi Engine

A clock of the game world that every player sees the same, a sun and a moon that follow it, and events when day and night
begin. A package for [Multi Engine](https://github.com/kaybenot/multi-engine), written in C#: nothing to compile but the
game's scripts.

![The Street Lamps sample in the morning, at noon and after sunset](https://raw.githubusercontent.com/kaybenot/multi-engine-day-night/main/.github/street-lamps.png)

- **Install:** Tools > Package Manager > Registry > Day and Night > Install.
- **Use:** add a `DayNight` component to one entity of the scene and press Play.
- **Manual:** [Documentation~/en/index.md](Documentation~/en/index.md).

## Releasing a version

Raise `version` in `package.json`, commit, and push the tag `v<version>`. The Release workflow signs the package with the
repository secret `ME_PACKAGE_SIGNING_KEY`, attaches the archive to a GitHub Release and writes the entry for the
[registry](https://github.com/kaybenot/multi-engine-packages) into its notes. Then open a pull request there with the entry.

MIT, see [LICENSE](LICENSE).
