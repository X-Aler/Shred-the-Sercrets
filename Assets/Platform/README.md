# Platform integration

Use Unity menu Build > Platform > Select Yandex Games or Select CrazyGames.
Wait for script compilation and asset import, then choose Build selected platform.
Outputs go to Builds/YandexGames and Builds/CrazyGames.

The selector clears the active Unity Build Profile to avoid its embedded PlayerSettings overriding the platform symbol or HTML template. Select the platform again after activating an existing profile.

PLATFORM_CRAZYGAMES selects CrazyGames; its absence selects Yandex. SDK assemblies and JavaScript plugins use matching define constraints. The inactive SDK Resources directory is renamed to PlatformResources so Unity does not automatically include it. The selector reverses the rename when switching back; keep the resulting resource folder moves with the selected project configuration.

Game scripts depend on PlatformServices and IPlatformService. Only adapters access SDK APIs. Existing Yandex coins and upgradeLevels fields are preserved. CrazyGames uses a separate JSON record shred.progress.v1 through SDK Data. No cross-platform save transfer is performed.

Rewarded bonuses require a successful SDK callback. CrazyGames pauses time and audio during ads and restores their previous values. Interstitial requests have a 180-second minimum interval on CrazyGames. The game remains on the loading screen if SDK initialization cannot finish, preventing defaults from overwriting platform saves.

SDK updates: preserve the vendor assembly definitions, plugin define constraints and UNITY_EDITOR guards around vendor editor scripts. Verify both player builds after updating either SDK. Optional packages used by CrazyGames editor tooling may require additional assembly references when installed.

PluginYG 2.01 with Storage 1.04 defines the game fields in `Assets/PluginYourGames/GameProgressYG.cs`. Keep that partial class in the Vendor.Yandex assembly outside the replaceable Storage module. It also exposes cloud load status to the adapter. The SDK's example scenes are separate from the enabled game scene.

## Yandex Games

`YandexPlatformService` waits for cloud progress before initializing gameplay. A failed read is retried after ten seconds. A missing save reported by a successful read is a new player.

`Coin` saves after crediting earnings. `UpgradeManager` saves after both the debit and the level change. Each changed snapshot is stored immediately under `shred.yandex.v1.<playerId>` through the plugin's browser storage helper. The shared PluginYG local key stays disabled. On reload a valid local snapshot wins only if its `idSave` is newer than the SDK snapshot. Equal revisions use the cloud copy. The Editor keeps using PluginYG's Editor save file.

The adapter sends the same revision through the SDK's confirmed cloud write API. Writes are serialized at least four seconds apart. A failed write queues another attempt with the latest balance and levels. See [Yandex player data limits](https://yandex.ru/dev/games/doc/ru/sdk/sdk-player).

The [rewarded video callbacks](https://yandex.ru/dev/games/doc/ru/sdk/sdk-adv) confirm a specific request before its close event activates the five-minute bonus. Errors and unconfirmed closes return the button without starting the bonus or cooldown.

After updating PluginYG, preserve the error and duplicate event handling in `RewardedAdv_js.js` and the player retry in `CloudStorage_js.js`. Both files are under the respective module's `Scripts/Editor/CopyCode` directory and are copied into new Yandex builds.
