namespace Code.Statuses
{
    public interface IStatusHandler
    {
        public void ApplyStatus(StatusPayLoad payLoad);
        public void RemoveStatus(StatusType type);
    }
}