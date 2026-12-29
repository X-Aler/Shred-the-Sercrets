# Runtime architecture

`GameBootstrapper` creates `GameServices` and starts `PlatformServices`. Once the selected SDK supplies progress, the bootstrapper restores the balance and upgrade levels, initializes the HUD and document spawner, then signals game readiness.

`Shradder` consumes a document and adds waste to a trashcan. The recycler spawns coins from the collected waste. At the end of the coin animation, `MoneyManager` credits the amount with the current income and ad multipliers. `MoneyUI` observes balance changes. A purchase debits the price before `UpgradeManager` records the new level and saves the combined state.

`CoinsButton` requests a rewarded placement through the platform adapter. A successful response starts the temporary income multiplier and countdown. The [platform notes](../Assets/Platform/README.md) describe the SDK boundaries.

`AudioManager` plays short effects on the scene source. It limits repeated triggers of the same clip and fades looping sources in and out over 150 ms. Multiple shredders share a source until the last one stops. The recycler plays continuously for a batch.
