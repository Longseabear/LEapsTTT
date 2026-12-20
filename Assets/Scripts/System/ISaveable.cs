namespace TTT.System
{
    public interface ISaveable
    {
        public abstract object Save();
        public abstract void Restore(object parameter);
    }
}
