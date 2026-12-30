using System;
using MatchstickCube.Core;
using UnityEngine;

namespace MatchstickCube
{
    /// <summary>The layer a hand takes hold of when it pulls at a place in a direction.</summary>
    public struct Grab
    {
        public bool Found, Blocked;
        public int Axis, Layer;
        public Vector2 Way;         // where the place moves on the screen as the layer turns on
        public float PerPixel;      // degrees
        public bool Round;          // follows the hand round a point of the screen instead
        public Vector2 Centre; public float Sense;

        /// <summary>Of all layers through the touched piece, the one that moves the way the hand does.</summary>
        public static Grab Find(IPuzzleReader puzzle, IPuzzleView view, ICameraView eye, Touch t, Vector2 drag)
        {
            if (puzzle.Spec.Works == Works.Dials) return Dial(puzzle, view, eye, t);
            Grab best = default, stuck = default; float bestFit = 0, stuckFit = 0; drag.Normalize();
            for (int a = 0; a < puzzle.Axes.Count; a++)
            {
                Vector3 along = PieceShaper.V(puzzle.Axes[a].Along); int layer = -1;
                for (int l = 0; l < puzzle.Axes[a].Layers; l++) if (t.Piece.In(a, l)) layer = l;
                float pace = 1;
                if (layer >= 0 && Array.IndexOf(puzzle.Axes[a].Fixed, layer) >= 0)
                {
                    if (puzzle.Spec.Works != Works.Gears) continue;
                    // The middle of a geared puzzle is moved by the side that looks at the player, which goes twice as far.
                    layer = Vector3.Dot(view.Lie * along, Vector3.forward) < 0 ? 2 : 0; pace = 2;
                }
                if (Mathf.Abs(Vector3.Dot(along, t.Normal)) > 0.96f) continue;    // a side is not turned by its own face
                // How the surface goes, a small step on. Slanted out of the face, it is seen as sliding along it.
                Vector3 moves = Vector3.ProjectOnPlane(Vector3.Cross(along, t.Point), t.Normal);
                if (moves.magnitude < 0.1f) continue;    // too near the axis to tell a direction
                Vector2 seen = (eye.Screen(view.ToWorld(t.Point + moves * 0.05f)) - eye.Screen(view.ToWorld(t.Point))) * 20;
                float fit = Mathf.Abs(Vector2.Dot(drag, seen.normalized));
                // Round corners two layers can slide the very same way. Then the one whose end is nearer to the hand is meant,
                // and in the middle between them the one that looks at the player.
                int layers = puzzle.Axes[a].Layers, end = layer < 0 ? 0 : System.Math.Sign(2 * layer - layers + 1);
                Vector3 pole = along * end; fit += 0.07f * Vector3.Dot(pole, t.Point.normalized) - 0.02f * Vector3.Dot(view.Lie * pole, Vector3.forward);
                var g = new Grab { Found = true, Axis = a, Layer = layer, Way = seen.normalized, PerPixel = pace * Mathf.Rad2Deg / Mathf.Max(60, seen.magnitude) };
                if (layer >= 0 && puzzle.CanTurn(a, layer)) { if (fit > bestFit) { bestFit = fit; best = g; } }
                else if (fit > stuckFit) { stuckFit = fit; stuck = g; }
            }
            if (stuck.Found && stuckFit > bestFit + 0.2f) { stuck.Blocked = true; return stuck; }
            return best;
        }

        /// <summary>On a clock: a wheel, or any dial the hand is on. Blocked if no pin ties that dial to a wheel.</summary>
        static Grab Dial(IPuzzleReader puzzle, IPuzzleView view, ICameraView eye, Touch t)
        {
            float k = (float)puzzle.Spec.Scale; int wheel = t.Piece.Number - Clock.Wheels, dial = -1; bool front = t.Point.z < 0;
            if (wheel >= 0 && wheel < 4) dial = Clock.Corner(wheel);
            else
            {
                if (Mathf.Abs(t.Normal.z) > 0.5f || t.Piece.Number != Clock.Body) for (int d = 0; d < 9; d++) if (((Vector2)(t.Point - PieceShaper.V(Clock.Centre(d)) * k)).magnitude < (float)Clock.Dial * k) dial = d;
                if (dial < 0) return default;
                wheel = Clock.WheelFor(dial, front, puzzle.Pins);
            }
            Vector3 centre = PieceShaper.V(Clock.Centre(dial)) * k; centre.z = t.Point.z;
            return new Grab { Found = true, Blocked = wheel < 0, Axis = wheel, Layer = puzzle.Pins, Round = true, Centre = eye.Screen(view.ToWorld(centre)), Sense = Vector3.Dot(view.Lie * Vector3.forward, Vector3.forward) > 0 ? 1 : -1 };
        }

        /// <summary>The pin under the finger, or -1.</summary>
        public static int Pin(IPuzzleReader puzzle, Touch t)
        {
            if (puzzle.Spec.Works != Works.Dials) return -1;
            if (t.Piece.Number >= Clock.PinPieces) return t.Piece.Number - Clock.PinPieces;
            float k = (float)puzzle.Spec.Scale;
            for (int p = 0; p < 4; p++) if (t.Piece.Number == Clock.Body && ((Vector2)(t.Point - PieceShaper.V(Clock.PinCentre(p)) * k)).magnitude < (float)Clock.Pin * 1.7f * k) return p;
            return -1;
        }
    }
}
