using System;
using MatchstickLab.Structure;

namespace MatchstickLab
{
    /// <summary>Adds what a challenge has to say about a finished test.</summary>
    public sealed class ChallengeResultPresenter
    {
        readonly ChallengeJudge judge;

        public ChallengeResultPresenter(ChallengeJudge judge) { this.judge = judge; }

        /// <param name="best">The best score kept for this challenge; <paramref name="before"/> what it was when the test began.</param>
        /// <param name="allPassed">Every challenge there is has been passed.</param>
        public void Add(ResultContent content, Challenge c, TestResult r, bool hasNext, bool film, double best, double before, bool allPassed)
        {
            double grams = r.StructureMass * 1000;
            int stars = judge.Stars(c, r.Mass, grams);
            content.Stars = stars;
            content.NextStar = stars == 0 ? $"The target is {c.TargetKg:0.#} kg. It held {r.Mass:0.0} kg, {c.TargetKg - r.Mass:0.0} kg short."
                : stars == 1 ? Lighter("Two stars", c.TwoStarGrams, grams)
                : stars == 2 ? Lighter("Three stars", c.ThreeStarGrams, grams)
                : "All three stars.";
            content.Lesson = stars > 0 ? c.Lesson : null;
            // A pass says so, and leaves out the advice on repair.
            if (stars > 0)
            {
                content.Title = "Challenge passed";
                if (r.First.HasValue) content.Why = $"{FailureText.Reason(r.First.Value)} first, at {r.First.Value.Mass:0.0} kg.";
            }
            else if (r.Mass < c.TargetKg) content.Title = $"Not yet: {c.TargetKg - r.Mass:0.0} kg short";
            if (best > 0) content.Facts.Add(("Best score", $"{best:0}"));
            // Only a score that shows as a larger number is news.
            if (stars > 0 && before > 0 && Math.Round(r.Score) > Math.Round(before)) content.NewBest = "A new best score!";
            content.Buttons.Clear();
            if (stars > 0 && allPassed) content.Buttons.Add((ResultButton.Finish, "See your results"));
            else if (stars > 0 && hasNext) content.Buttons.Add((ResultButton.Next, "Next challenge"));
            content.Buttons.Add((ResultButton.TryAgain, "Try again"));
            content.Buttons.Add((ResultButton.List, "All challenges"));
            if (film) content.Buttons.Add((ResultButton.Slow, "Slow motion"));
        }

        // A second decimal when one would make a build that is too heavy look light enough.
        static string Lighter(string what, double limit, double grams) =>
            $"{what}: {limit:0.0#} g or lighter. Yours is {grams.ToString(Math.Round(grams, 1) <= limit ? "0.00" : "0.0")} g.";
    }
}
