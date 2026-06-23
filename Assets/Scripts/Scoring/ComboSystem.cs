using UnityEngine;
using DriftKing.Utilities;

namespace DriftKing.Scoring
{
    /// <summary>
    /// Manages the discrete combo multiplier ladder (x1, x2, x3, x5, x10).
    /// The multiplier climbs the longer a continuous drift is sustained and
    /// drops back to x1 if the drift chain is broken (or the bank timer runs
    /// out after the player stops drifting).
    /// </summary>
    public class ComboSystem
    {
        private static readonly int[] Ladder = { 1, 2, 3, 5, 10 };

        // Seconds of continuous drift required to reach each ladder step.
        private static readonly float[] Thresholds = { 0f, 2.5f, 5f, 8f, 12f };

        private float _chainTime;
        private int _index;

        public int Multiplier => Ladder[_index];
        public bool IsChaining => _chainTime > 0f;

        /// <summary>Advances the combo while a drift is active.</summary>
        public void Tick(float deltaTime)
        {
            _chainTime += deltaTime;

            int newIndex = 0;
            for (int i = Ladder.Length - 1; i >= 0; i--)
            {
                if (_chainTime >= Thresholds[i])
                {
                    newIndex = i;
                    break;
                }
            }

            if (newIndex != _index)
            {
                _index = newIndex;
                EventBus.Publish(new ComboChanged(Multiplier));
            }
        }

        /// <summary>Breaks the combo and resets back to x1.</summary>
        public void Reset()
        {
            if (_index == 0 && _chainTime == 0f)
                return;
            _chainTime = 0f;
            _index = 0;
            EventBus.Publish(new ComboChanged(Multiplier));
        }
    }
}
