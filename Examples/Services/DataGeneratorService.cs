using System.Timers;
using RealTimeTest.Models;
using Timer = System.Timers.Timer;

namespace RealTimeTest.Services
{
    public class DataGeneratorService : IDataProvider
    {
        private Timer _timer;
        private readonly TestSettings _settings;
        private DateTime _startTime;

        private double frequency = 0.8; // Частота в Гц

        public event Action<DataPointSet> DataGenerated;
        public TestSettings Settings => _settings;

        public DataGeneratorService(TestSettings settings)
        {
            _settings = settings;
        }

        public void Start()
        {
            Stop();
            _startTime = DateTime.Now;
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
                _timer.Elapsed -= TimerElapsed;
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

        private void TimerElapsed(object sender, ElapsedEventArgs e)
        {
            double elapsed = (DateTime.Now - _startTime).TotalSeconds;
            var data = new DataPointSet
            {
                Time = elapsed,
                // Цель движется по полному диапазону
                Target = GenerateTargetValue(elapsed),
                // Левый и правый глаза «следят» за целью с небольшим временным сдвигом
                LeftEye = GenerateLeftEyeValue(elapsed),
                RightEye = GenerateRightEyeValue(elapsed)
            };

            DataGenerated?.Invoke(data);
        }

        /// <summary>
        /// Генерация значения для цели – синусоида, покрывающая полный диапазон [ValueMin, ValueMax].
        /// </summary>
        private double GenerateTargetValue(double time)
        {
            return (Math.Sin(2 * Math.PI * frequency * time) + 1) / 2
                     * (_settings.ValueMax - _settings.ValueMin) + _settings.ValueMin;
        }

        /// <summary>
        /// Генерация значения для левого глаза – синусоида с задержкой (эмулирует следование за целью).
        /// </summary>
        private double GenerateLeftEyeValue(double time)
        {
            double delay = 0.3; // задержка 300 мс
            return (Math.Sin(2 * Math.PI * frequency * (time - delay)) + 1) / 2
                     * (_settings.ValueMax - _settings.ValueMin) + _settings.ValueMin;
        }

        /// <summary>
        /// Генерация значения для правого глаза – синусоида с большей задержкой.
        /// </summary>
        private double GenerateRightEyeValue(double time)
        {
            double delay = 0.5; // задержка 500 мс
            return (Math.Sin(2 * Math.PI * frequency * (time - delay)) + 1) / 2
                     * (_settings.ValueMax - _settings.ValueMin) + _settings.ValueMin;
        }
    }
}
