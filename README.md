# Emberturn & Stickitect

[Watch both gameplay trailers and browse the screenshots](https://boxodev.github.io/unity-showcase/)

**Bokhodir Jumakulov** · Unity 6 · C# · Zenject · Windows

[Emberturn](#emberturn) · [Stickitect](#stickitect) · [Input code](Grab.cs) · [Scoring](ChallengeJudge.cs) · [Results UI](ChallengeResultPresenter.cs)

Two personal Unity projects built with Claude Code. These are screenshots and selected C# files from the games. The examples refer to other classes in the private Unity projects and do not compile in isolation.

## Emberturn

**How do you tell which layer a player meant to turn?**

The game includes 50 twisty puzzles. On a cube, two possible rotations can look almost identical near a corner. The same gesture has to remain predictable when the player moves the camera or switches to a geared puzzle.

| Standard cube | Geared puzzle |
| --- | --- |
| ![Emberturn cube in play](emberturn.png) | ![Emberturn geared puzzle](gears.png) |

[Read the HUD controller](HudController.cs) · [Read the gesture logic](Grab.cs)

The HUD controller uses Zenject's initialization, tick and disposal hooks to manage event subscriptions, localized prompts, timed confirmations and win effects.

1. Identify the layers passing through the selected piece. Reject axes that cannot give a meaningful movement on the touched face.
2. Project a small rotation onto the screen. Compare that direction with the drag using a dot product.
3. Resolve close matches using the touched position and camera orientation. Keep blocked moves separate so a clearly blocked gesture can give feedback instead of rotating a different layer.

The puzzle model checks which turns are legal. The input controller can ask that question without having to know how each puzzle is constructed.

## Stickitect

**Can you meet the same load target with a lighter structure?**

Players build with matchsticks, test the structure and inspect the first failure. The game has 50 challenges, five tutorials and a free-build mode.

| Challenge 17 under load | The same structure failing |
| --- | --- |
| ![Load test in progress](load.png) | ![Structure breaking during a test](failure.png) |

[Read the scoring rules](ChallengeJudge.cs) · [Read the results presenter](ChallengeResultPresenter.cs)

- The pure C# judge checks the build rules and required load. A successful design earns extra stars for using less material.
- The presenter converts that result into feedback, a personal best and the appropriate next actions. It handles replay availability and the end of the challenge series.
- A small UI detail matters here. If rounding to one decimal would make an overweight design look eligible, the presenter shows a second decimal so the player can see why it missed the target.

The structural calculations run separately from Unity views. Zenject supplies the dependencies, keeping scoring decisions independent of the screen layout.
