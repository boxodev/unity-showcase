using System;
using System.Collections.Generic;

namespace MatchstickLab.Structure
{
    /// <summary>Says whether a build may be tested for a challenge and what its result is worth.</summary>
    public sealed class ChallengeJudge
    {
        readonly Func<Challenge, IReadOnlyList<IChallengeRule>> rules;

        public ChallengeJudge() : this(ChallengeRules.For) { }
        public ChallengeJudge(Func<Challenge, IReadOnlyList<IChallengeRule>> rules) => this.rules = rules;

        /// <summary>The first broken rule, then anything that makes the test pointless. Null when ready.</summary>
        public string Problem(Challenge challenge, Design design)
        {
            foreach (var rule in rules(challenge))
            {
                string broken = rule.Broken(design);
                if (broken != null) return broken;
            }
            return LoadTest.Problem(design);
        }

        /// <summary>None below the target; two and three for doing it with a lighter build.</summary>
        public int Stars(Challenge challenge, double heldKg, double structureGrams)
        {
            if (heldKg < challenge.TargetKg - 1e-9) return 0;
            if (structureGrams <= challenge.ThreeStarGrams + 1e-9) return 3;
            return structureGrams <= challenge.TwoStarGrams + 1e-9 ? 2 : 1;
        }
    }
}
