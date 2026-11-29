# Memory Match Game

A two-player Windows Forms matching game with 40 cards and 20 pairs. All cards are shown for five seconds at the start. Players take turns flipping two cards; a match earns a point, and a mismatch closes after a short delay. The winner is announced when all pairs are found.

## Run

Requires Windows and the .NET 9 SDK.

```powershell
dotnet run --project MemoryMatchGame.csproj
```

`FrmGame.cs` controls the board, turns, score, and timers. `CardArt.cs` draws numbered card faces at runtime. The original course folder contained third-party icons and personal photos; none are included here.

The **Restart** button resets the game and scores. The application is local, stores no player information, and makes no network requests.
