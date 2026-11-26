namespace Code.Combat.Attacks
{
    public interface IAttackSource //공격의 출처가 될 수 있는 인터페이스
    {
        public IAttackSource Source { get; } //더 위의 조상 ex) 스킬이 IAttackSource를 상속받았을때 해당 스킬의 소유자가 Source가 됨.

        public IAttackSource GetTopSource()
        {
            IAttackSource topSource = this;

            while (topSource.Source != null)
                topSource = topSource.Source;
            
            return topSource;
        }
    }
}