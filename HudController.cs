using System;
using MatchstickCube.Core;
using UnityEngine;
using Zenject;

namespace MatchstickCube
{
    /// <summary>Keeps the playing screen true to the game, and celebrates.</summary>
    public sealed class HudController : IInitializable, ITickable, IDisposable
    {
        const float Party = 2.4f, Asking = 3;

        readonly PuzzleGame game; readonly ITurns turns; readonly HudView hud; readonly IPuzzleView view; readonly ISoundView sound; readonly Records records; readonly Screens screens; readonly Words words; readonly TutorialController tutorial; readonly IConfettiView confetti;
        float wonAt, sayUntil, askUntil; bool glowing, askShuffle, record;

        public HudController(PuzzleGame game, ITurns turns, HudView hud, IPuzzleView view, ISoundView sound, Records records, Screens screens, Words words, TutorialController tutorial, IConfettiView confetti)
        { this.game = game; this.turns = turns; this.hud = hud; this.view = view; this.sound = sound; this.records = records; this.screens = screens; this.words = words; this.tutorial = tutorial; this.confetti = confetti; }

        public void Initialize()
        {
            hud.Shuffle += Shuffle; hud.Undo += Undo; hud.Restart += Restart; hud.Menu += Menu;
            game.Changed += Refresh; game.Won += Win; screens.Changed += Refresh; words.Changed += Refresh; tutorial.Moved += Refresh;
            Refresh();
        }

        public void Dispose()
        {
            hud.Shuffle -= Shuffle; hud.Undo -= Undo; hud.Restart -= Restart; hud.Menu -= Menu;
            game.Changed -= Refresh; game.Won -= Win; screens.Changed -= Refresh; words.Changed -= Refresh; tutorial.Moved -= Refresh;
        }

        public void Shuffle() { sound.Button(); if (Sure(true)) turns.Shuffle(); }
        void Undo() { sound.Button(); turns.Undo(); }
        void Restart() { sound.Button(); if (Sure(false)) turns.Restart(); }
        void Menu() { sound.Button(); screens.Go(GameScreen.Menu); }

        /// <summary>A game with moves in it is thrown away only on a second press.</summary>
        bool Sure(bool shuffle)
        {
            if (game.Phase != Phase.Playing || (Time.time < askUntil && askShuffle == shuffle)) { askUntil = 0; hud.Sure(false, false); return true; }
            askUntil = Time.time + Asking; askShuffle = shuffle; hud.Sure(shuffle, !shuffle);
            return false;
        }

        void Win()
        {
            if (screens.Learning) return;
            record = records.Add(game.Puzzle.Spec.Id, game.Seconds, game.Moves); sound.Win(); confetti.Throw(); wonAt = Time.time; glowing = true;
            Refresh();
        }

        /// <summary>Tells why a layer would not move.</summary>
        public void Blocked() { sound.Turn(0.25f); hud.Say(words[game.Puzzle.Spec.Works == Works.Dials ? "blocked.clock" : "blocked"]); sayUntil = Time.time + 2; }

        void Refresh()
        {
            bool still = game.Phase != Phase.Shuffling, won = game.Phase == Phase.Solved;
            if (!won || !screens.Playing) confetti.Clear();
            hud.Show(screens.Playing); hud.Name(words["name." + game.Puzzle.Spec.Id]);
            hud.Allow(still, game.CanUndo && tutorial.MayUndo, still && (game.Phase != Phase.Free || game.Moves > 0));
            hud.Moves(words.Count("moves", game.Moves)); hud.Clock(Ui.Clock(game.Seconds));
            askUntil = 0; hud.Sure(false, false);
            var best = records.For(game.Puzzle.Spec.Id);
            hud.Won(won && best != null, won ? $"{Ui.Clock(game.Seconds)}  ·  {words.Count("moves", game.Moves)}" : "", !won || best == null ? "" : record ? words["won.record"] : best.Solved == 1 ? words["won.first"] : words.Say("best", Ui.Clock(best.Seconds)));
            sayUntil = 0; hud.Say(Line());
        }

        string Line() => game.Phase == Phase.Ready ? words["ready"] : game.Phase == Phase.Free && game.Moves == 0 && !screens.Learning && words.Has("hint." + game.Puzzle.Spec.Id) ? words["hint." + game.Puzzle.Spec.Id] : "";

        public void Tick()
        {
            if (game.Phase == Phase.Playing) hud.Clock(Ui.Clock(game.Seconds));
            if (sayUntil > 0 && Time.time > sayUntil) { sayUntil = 0; hud.Say(Line()); }
            if (askUntil > 0 && Time.time > askUntil) { askUntil = 0; hud.Sure(false, false); }
            if (!glowing) return;
            float t = (Time.time - wonAt) / Party;
            glowing = t < 1;
            view.Glow = glowing ? Mathf.Sin(t * Mathf.PI) : 0;    // the matches catch fire once, slowly, and die down: no flicker
        }
    }
}
