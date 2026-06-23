namespace DriftKing.Data
{
    /// <summary>The five upgradeable subsystems of every car.</summary>
    public enum UpgradeType
    {
        Engine = 0,      // raises top speed
        Tires = 1,       // raises grip / drift control
        Brakes = 2,      // shortens braking distance
        Turbo = 3,       // raises acceleration / boost
        Suspension = 4   // raises handling / stability
    }
}
