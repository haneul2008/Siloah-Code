namespace Code.Enemies.Core
{
    public enum EnemyHitReactionGrade
    {
        Standard = 0,
        Light = 1,
        Elastic = 2,
        Heavy = 3,
        Unflinching = 4,
    }

    public readonly struct EnemyHitReactionPreset
    {
        public readonly float PositionMultiplier;
        public readonly float DurationMultiplier;
        public readonly float SquashMultiplier;
        public readonly float RotationDegrees;
        public readonly float CounterSwingMultiplier;
        public readonly float SettleSwingMultiplier;

        private EnemyHitReactionPreset(
            float positionMultiplier,
            float durationMultiplier,
            float squashMultiplier,
            float rotationDegrees,
            float counterSwingMultiplier,
            float settleSwingMultiplier)
        {
            PositionMultiplier = positionMultiplier;
            DurationMultiplier = durationMultiplier;
            SquashMultiplier = squashMultiplier;
            RotationDegrees = rotationDegrees;
            CounterSwingMultiplier = counterSwingMultiplier;
            SettleSwingMultiplier = settleSwingMultiplier;
        }

        public static EnemyHitReactionPreset Get(EnemyHitReactionGrade grade)
        {
            return grade switch
            {
                EnemyHitReactionGrade.Light => new EnemyHitReactionPreset(1.2f, 0.9f, 1.1f, 9f, 1.15f, 1.1f),
                EnemyHitReactionGrade.Elastic => new EnemyHitReactionPreset(0.85f, 1.15f, 1.35f, 5f, 1.3f, 1.25f),
                EnemyHitReactionGrade.Heavy => new EnemyHitReactionPreset(0.55f, 1.08f, 0.6f, 3.5f, 0.65f, 0.45f),
                EnemyHitReactionGrade.Unflinching => new EnemyHitReactionPreset(0.22f, 0.75f, 0.2f, 1.2f, 0.2f, 0.15f),
                _ => new EnemyHitReactionPreset(1f, 1f, 1f, 7f, 1f, 0.9f),
            };
        }
    }
}
