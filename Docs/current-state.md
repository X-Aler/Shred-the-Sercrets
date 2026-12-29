# Current state

## Yandex Games moderation

- PluginYG 2.01 and Storage 1.04 are integrated. The existing `coins` and `upgradeLevels` fields moved outside the replaceable module. See [platform integration](../Assets/Platform/README.md).
- The five-minute ×2 timer starts only after the SDK confirms the request and the ad closes. An error or early close permits another attempt.
- Earnings and purchases save the balance and upgrades together. A local copy covers reloads during a pending cloud write when browser storage is available. If cloud loading fails, startup waits and retries to avoid overwriting progress. Existing losses cannot be reconstructed from a zero balance alone.
- Reduced music, UI and machine levels, softened loop transitions and limited overlapping effects. The portal rating was changed to 6+ by moderation. It is managed in the Yandex draft.
- Audio review used the supplied recordings and source clip levels. The resulting in-game mix still needs a listening check.
- The requested release uses the Yandex Games WebGL template for desktop and mobile browsers. Use the existing platform menu and verify the resulting archive in `Builds`. No gameplay tests or publication were requested.
- Pending verification in a Yandex draft includes completed, skipped and failed ads, an immediate refresh after earning coins and after a purchase, and a reload with an existing cloud save.
