namespace Code.Combat.KnockBacks
{
    public interface IKnockBackable
    {
        public void KnockBack(KnockBackDataSO knockBackData, float xDirection, float knockbackMultiplier);
        public bool CheckIsAirborne();
    }
}