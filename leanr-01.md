LEARN 01 - What I Did and Why

What I did:
1) Created a small 2D game starter using C# scripts in `Assets/Scripts/`.
2) Added `FirstGameBootstrap.cs` to automatically create core objects at Play time:
   - Player
   - Platforms/ground
   - Goal trigger
   - Fall zone
   - Camera follow
   - Basic UI text
3) Added `PlayerController2D.cs` for movement and jump.
4) Added `CameraFollow2D.cs` so camera smoothly follows the player.
5) Added `GameManager.cs` for game state (win/lose/restart).
6) Added `GoalTrigger.cs` and `FallZone.cs` for level result logic.

Why I did it:
1) Fast learning loop:
   - You can press Play immediately without manual scene setup.
2) Clear architecture:
   - Each script has one main responsibility.
   - Easier to read, debug, and improve step by step.
3) Beginner-friendly gameplay loop:
   - Move -> Jump -> Reach Goal -> Win
   - Fall -> Lose -> Press R -> Retry
4) Scalable base:
   - You can later replace generated blocks with real sprites/prefabs.
   - You can add enemies, coins, checkpoints, and multiple levels on top of this.

How to learn from this:
1) Open each script and read from top to bottom.
2) Change one value at a time (speed, jump force, camera smooth time).
3) Press Play after each change and observe behavior.
4) Write down:
   - What changed
   - Why it changed
   - What you want to improve next

Next learning task suggestion:
- Create `learn-02` by replacing runtime-generated platforms with scene-placed prefabs.
