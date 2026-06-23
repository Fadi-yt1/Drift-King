using System;
using System.Collections.Generic;

namespace DriftKing.Utilities
{
    /// <summary>
    /// Lightweight, type-safe global event bus used to decouple gameplay
    /// systems from UI and managers. Publishers raise strongly-typed event
    /// structs; subscribers register handlers for those types.
    ///
    /// This keeps systems honest about the Dependency Inversion principle:
    /// the scoring system does not need a reference to the HUD, it simply
    /// publishes a <see cref="DriftScoreChanged"/> event.
    /// </summary>
    public static class EventBus
    {
        private static readonly Dictionary<Type, Delegate> Handlers = new Dictionary<Type, Delegate>();

        public static void Subscribe<T>(Action<T> handler) where T : struct
        {
            var type = typeof(T);
            if (Handlers.TryGetValue(type, out var existing))
                Handlers[type] = (Action<T>)existing + handler;
            else
                Handlers[type] = handler;
        }

        public static void Unsubscribe<T>(Action<T> handler) where T : struct
        {
            var type = typeof(T);
            if (!Handlers.TryGetValue(type, out var existing))
                return;

            var updated = (Action<T>)existing - handler;
            if (updated == null)
                Handlers.Remove(type);
            else
                Handlers[type] = updated;
        }

        public static void Publish<T>(T evt) where T : struct
        {
            if (Handlers.TryGetValue(typeof(T), out var existing))
                ((Action<T>)existing)?.Invoke(evt);
        }

        /// <summary>Clears all subscriptions. Call on full game reset / teardown.</summary>
        public static void Clear() => Handlers.Clear();
    }

    // ---------------------------------------------------------------------
    // Gameplay event payloads (immutable structs, allocation-free to publish)
    // ---------------------------------------------------------------------

    public readonly struct DriftStarted
    {
        public readonly float Angle;
        public DriftStarted(float angle) => Angle = angle;
    }

    public readonly struct DriftEnded
    {
        public readonly int BankedScore;
        public readonly float DistanceMeters;
        public DriftEnded(int bankedScore, float distanceMeters)
        {
            BankedScore = bankedScore;
            DistanceMeters = distanceMeters;
        }
    }

    public readonly struct DriftScoreChanged
    {
        public readonly int PendingScore;
        public readonly int Multiplier;
        public readonly float Angle;
        public readonly float SpeedKmh;
        public DriftScoreChanged(int pendingScore, int multiplier, float angle, float speedKmh)
        {
            PendingScore = pendingScore;
            Multiplier = multiplier;
            Angle = angle;
            SpeedKmh = speedKmh;
        }
    }

    public readonly struct ComboChanged
    {
        public readonly int Multiplier;
        public ComboChanged(int multiplier) => Multiplier = multiplier;
    }

    public readonly struct NearMiss
    {
        public readonly int Bonus;
        public readonly UnityEngine.Vector3 WorldPosition;
        public NearMiss(int bonus, UnityEngine.Vector3 worldPosition)
        {
            Bonus = bonus;
            WorldPosition = worldPosition;
        }
    }

    public readonly struct CoinsChanged
    {
        public readonly long Total;
        public readonly long Delta;
        public CoinsChanged(long total, long delta)
        {
            Total = total;
            Delta = delta;
        }
    }

    public readonly struct RunCompleted
    {
        public readonly int TotalScore;
        public readonly long CoinsEarned;
        public readonly float DriftDistanceMeters;
        public readonly float DistanceDrivenMeters;
        public RunCompleted(int totalScore, long coinsEarned, float driftDistanceMeters, float distanceDrivenMeters)
        {
            TotalScore = totalScore;
            CoinsEarned = coinsEarned;
            DriftDistanceMeters = driftDistanceMeters;
            DistanceDrivenMeters = distanceDrivenMeters;
        }
    }

    public readonly struct CarCrashed
    {
        public readonly UnityEngine.Vector3 WorldPosition;
        public CarCrashed(UnityEngine.Vector3 worldPosition) => WorldPosition = worldPosition;
    }

    public readonly struct MissionProgressUpdated
    {
        public readonly string MissionId;
        public readonly float Progress01;
        public MissionProgressUpdated(string missionId, float progress01)
        {
            MissionId = missionId;
            Progress01 = progress01;
        }
    }

    public readonly struct AchievementUnlocked
    {
        public readonly string AchievementId;
        public AchievementUnlocked(string achievementId) => AchievementId = achievementId;
    }
}
