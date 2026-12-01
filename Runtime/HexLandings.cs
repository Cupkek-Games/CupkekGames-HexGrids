using System;
using System.Collections.Generic;

namespace CupkekGames.HexGrids
{
    /// <summary>
    /// Where a unit lands beside another: pure rules over predicates, so a game can ask them of
    /// its real board and of a board it only imagines (a preview while a piece is carried) and
    /// get the same answer.
    /// </summary>
    public static class HexLandings
    {
        /// <summary>
        /// The free tile beside <paramref name="target"/> that <paramref name="score"/> rates
        /// highest: the first ring around it, then the next, up to <paramref name="rings"/>; equal
        /// scores go to the tile met first in <see cref="HexShapes.Ring"/>'s fixed order. False
        /// when no tile within the rings is free.
        /// </summary>
        /// <param name="isFree">Whether a unit may land on a tile (on the field, open, nobody there).</param>
        /// <param name="score">How good a landing a tile is: the way behind the target, or nearness to where the unit leaps from.</param>
        public static bool TryLand(HexCoord target, Func<HexCoord, bool> isFree, Func<HexCoord, float> score, int rings,
            out HexCoord landing)
        {
            if (isFree == null) throw new ArgumentNullException(nameof(isFree));
            if (score == null) throw new ArgumentNullException(nameof(score));

            var ring = new List<HexCoord>(6 * Math.Max(1, rings));
            for (int radius = 1; radius <= rings; radius++)
            {
                HexShapes.Ring(target, radius, ring);
                bool found = false;
                float best = float.NegativeInfinity;
                landing = default;
                foreach (HexCoord hex in ring)
                {
                    if (!isFree(hex)) continue;
                    float value = score(hex);
                    if (found && value <= best) continue;
                    found = true;
                    best = value;
                    landing = hex;
                }

                if (found) return true;
            }

            landing = default;
            return false;
        }
    }
}
