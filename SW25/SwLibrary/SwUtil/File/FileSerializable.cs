namespace SwUtil.Files
{
    public abstract class FileSerializable<T> where T : class, new()
    {
        public abstract void Save(string filePath, T data, bool isBackup = false);
        public abstract T Load(string filePath);
    }    
}
