# Glimmer Grotto Jam

## Drive link

`https://drive.google.com/drive/folders/1b-fvrojMYTQWQoJ7j7zOmm49_JZSdSTW?usp=sharing`

## Team

* `21050141026`, Yusif Jabbarzade (`josejabbar`)
* `23050111066`, Beste Taşçılar (`1beste)`

## Who built what

* Yusif Jabbarzade: `Level4.unity`, Deck A Card 6 — Double Jump, `Assets/Scripts/PlayerMovement.cs`
* Beste Taşçılar: `Level5.unity`, Deck A Card 7 — Gloop Drops Coins, `Assets/Scripts/Bullet.cs`, `Assets/Scripts/EnemyMovement.cs`, `Assets/Scripts/CoinPickup.cs`

## Deck B card

* Deck B Card 2 — Upward, `Level4.unity`

## Theme

* **What the cave remembers:** Defeated Gloops do not respawn after losing a life (storing scene name, object name, starting position, and defeat position); uncollected dropped coins respawn at the saved defeat position so they are never lost; collected coins (including previously collected Gloop drops) stay removed; and the unlocked upper-right shortcut wall in `Level5.unity` stays open. When all 4 lives run out or a new game starts from `MainMenu.unity`, `ResetMemory()` clears all stored memory.
* **Where the player sees it:** Across level reloads after losing a life (especially in `Level5.unity`, where defeated Gloops, collected or uncollected dropped coins, and the upper-right shortcut visibly persist).
* **Script file(s):** `Assets/Scripts/EnemyMovement.cs`, `Assets/Scripts/CoinPickup.cs`, `Assets/Scripts/ShortcutUnlock.cs`, `Assets/Scripts/GameSession.cs`, `Assets/Scripts/MenuManager.cs`

## Controls

* Move: `A / D` or `Left / Right Arrow`
* Jump / Double Jump: `Space`
* Climb Ladder: `W / S` or `Up / Down Arrow`
* Fire Star: `Enter Left `or` Left Mouse Button`

## Known bugs 

* `None.`
