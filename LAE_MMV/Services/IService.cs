namespace LAE_MMV.Services
{
    public interface IService : IDisposable
    {
        bool IsInitialized { get; }
        Task InitializeAsync();
    }
}