using RealTimeTest.Models;
using System.Timers;
using Timer = System.Timers.Timer;

namespace RealTimeTest.Services
{
    public class FileDataService : IDataProvider
    {
        private Timer? _timer;
        private readonly TestSettings _settings = new();
        private readonly List<EyeRecord> _records = new();
        private int _currentIndex = 0;
        private double _loopOffset = 0;

        public event Action<DataPointSet>? DataGenerated;

        public TestSettings Settings => _settings;

        public FileDataService(TestSettings settings, List<EyeRecord> records)
        {
            _settings = settings;
            _records = records;
        }

        public void Start()
        {
            _timer = new Timer(_settings.StepMilliseconds);
            _timer.Elapsed += TimerElapsed;
            _timer.AutoReset = true;
            _timer.Start();
        }

        public void Stop()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Dispose();
                _timer = null;
            }
        }

        public void Pause()
        {
            _timer?.Stop();
        }

        public void Resume()
        {
            _timer?.Start();
        }

        private void TimerElapsed(object? sender, ElapsedEventArgs? e)
        {
            if (_records.Count == 0)
                return;

            // Если достигнут конец списка, зациклить данные:
            if (_currentIndex >= _records.Count)
            {
                // Вычисляем общую длительность записи файла
                double loopDuration = (_records.Last().DateTime - _records[0].DateTime).TotalSeconds;
                _loopOffset += loopDuration;
                _currentIndex = 0;
            }

            var record = _records[_currentIndex++];
            // Вычисляем относительное время с учетом смещения
            double relativeTime = _loopOffset + ((_records[_currentIndex - 1].DateTime - _records[0].DateTime).TotalSeconds);

            // Используем данные из структуры: для примера берем значение X (горизонтальное движение)
            double leftValue = record.Left.X;
            double rightValue = record.Right.X;
            double targetValue = record.Target != null ? record.Target.X : double.NaN;

            var dataPoint = new DataPointSet
            {
                Time = relativeTime,
                LeftEye = leftValue,
                RightEye = rightValue,
                Target = targetValue
            };

            DataGenerated?.Invoke(dataPoint);
        }
    }
}
