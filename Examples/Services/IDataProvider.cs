using RealTimeTest.Models;
using System.Runtime;

namespace RealTimeTest.Services
{
    public interface IDataProvider
    {
        TestSettings Settings { get; }
        event Action<DataPointSet> DataGenerated;
        void Start();
        void Stop();
        void Pause();   // ✅ новая поддержка
        void Resume();  // ✅ новая поддержка
    }
}
