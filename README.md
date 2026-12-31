# Unity Safe Save

A small save system for Unity that keeps player progress when the game closes or crashes during a save.

- Save and load any `[Serializable]` class in one line
- Keeps the previous good save as a backup
- Detects a damaged file and loads the backup instead
- No third-party dependencies

**Status: early version.** Test it on your target devices before release.

## Install

In Unity: **Window > Package Manager > + > Add package from git URL**

```
https://github.com/sajjaddfasdfds/unity-safe-save.git
```

## Use

```csharp
using System;
using SafeSave;

[Serializable]
public class PlayerData
{
    public int coins;
    public int level = 1;
}

// Save
SaveSystem.Save("player", new PlayerData { coins = 50, level = 3 });

// Load: gives a new PlayerData if there is no save yet
PlayerData data = SaveSystem.Load<PlayerData>("player");

// Delete the save and its backup
SaveSystem.Delete("player");
```

## Limits

- **Not anti-cheat.** The checksum finds damaged files; a player can still edit a save.
- Data types follow Unity's `JsonUtility`, so a `Dictionary` is not saved.
- Saves stay on the device. There is no cloud sync.
- WebGL has not been tested.

## Contributing

Issues and pull requests are welcome. Good first topics: Unity Test Framework tests, WebGL support, save versioning.

## License

[MIT](LICENSE)
