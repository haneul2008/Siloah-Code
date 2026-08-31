namespace Code.Enemies.Core.Spawner
{
    // 적이 위에서 떨어지거나
    // 달려오거나
    // 그냥 생성되는 여러 생성 방법을 위해서 만듬
    public enum EnemySpawnType
    {
        GenerateWithOffset, // 미리 Offset을 가지고 스폰하는 방식
        Create,             // 중간에 바로 스폰하는 방식
        Run,                // 맵 밖에 스폰되어 달려오는 방식
        Generate,           // 미리 스폰하는 방식
        Fall                // 하늘에서 적이 떨어지는 방식
        
    }
}