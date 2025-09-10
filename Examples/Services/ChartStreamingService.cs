using OxyPlot;
using OxyPlot.Axes;
using RealTimeTest.Models;
using RealTimeTest.Services.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using UChartControl.Interfaces;

namespace RealTimeTest.Services
{
    public class ChartStreamingService
    {
        private IChartControl? _chart;
        private IDataProvider? _provider;
        private bool _isConnected;
        private bool _isPaused;

        private bool _stopRequested;
        private double _visibleInterval = 5.0;
        private StreamingMode _mode = StreamingMode.Scrolling;
        private double? _maxExpectedTime = null; // для ограниченного по времени потока

        private string _leftId = "left";
        private string _rightId = "right";
        private string _targetId = "target";

        private readonly List<DataPoint> _leftHistory = new();
        private readonly List<DataPoint> _rightHistory = new();
        private readonly List<DataPoint> _targetHistory = new();

        private bool _preserveHistory = false;
        public void EnableHistory(bool enable) => _preserveHistory = enable;

        public Action<double>? OnTimeChanged;
        public Action<string>? OnStatusChanged;
        
        public void SetVisibleInterval(double seconds) => _visibleInterval = seconds;
        public void SetDuration(double seconds) => _maxExpectedTime = seconds;//_provider?.Settings.TestDuration = seconds ;
        public void SetMode(StreamingMode mode) => _mode = mode;

        public bool HasFixedDuration => _maxExpectedTime.HasValue;
        public double DurationSeconds => _maxExpectedTime ?? 0;

        public void Connect(IChartControl chart, IDataProvider provider,
                            string leftId = "left", string rightId = "right", string targetId = "target",
                        double? expectedDuration = null)
        {
            _chart = chart;
            _provider = provider;

            _leftId = leftId;
            _rightId = rightId;
            _targetId = targetId;

            _provider.DataGenerated += OnDataGenerated;
            _maxExpectedTime = expectedDuration;
            _isConnected = true;
            _stopRequested = false;
        }

        //public void Start() => _provider?.Start();
        public void Start()
        {
            if (_provider == null) return;
            _isPaused = false;
            _provider.Start();
            OnStatusChanged?.Invoke("🟢 Running");    // Start
            if (_maxExpectedTime.HasValue)
                _provider.Settings.TestDuration = (int)_maxExpectedTime.Value;
        }
        //public void Stop() => _provider?.Stop();
        public void Stop()
        {
            if (_provider == null) return;
            _stopRequested = true;
            _provider.Stop();
            OnStatusChanged?.Invoke("⏹ Stopped");    // Stop
        }

        //public void Pause() => _isPaused = true;
        public void Pause()
        {
            _isPaused = true;
            _provider?.Pause();
            OnStatusChanged?.Invoke("⏸ Paused");     // Pause
        }
        //public void Resume() => _isPaused = false;
        public void Resume()
        {
            _isPaused = false;
            _provider?.Resume();
            OnStatusChanged?.Invoke("🟢 Running");    // Resume
        }

        public void Disconnect()
        {
            if (_provider != null)
                _provider.DataGenerated -= OnDataGenerated;
            _provider = null;
            _chart = null;
            _isConnected = false;
            _maxExpectedTime = null;
        }

        private void OnDataGenerated(DataPointSet data)
        {
            if (!_isConnected || _chart == null || _isPaused || _stopRequested)
                return;

            var time = data.Time;
            OnTimeChanged?.Invoke(time);

            var left = new DataPoint(time, data.LeftEye);
            var right = new DataPoint(time, data.RightEye);
            var target = new DataPoint(time, data.Target);

            if (_preserveHistory)
            {
                _leftHistory.Add(left);
                _rightHistory.Add(right);
                _targetHistory.Add(target);
            }

            /*
            if (_mode == StreamingMode.Historical)
            {
                _leftHistory.Add(left);
                _rightHistory.Add(right);
                _targetHistory.Add(target);
            }
            */

            Application.Current.Dispatcher.Invoke(() =>
            {
                _chart.AddPoint(_leftId, left);
                _chart.AddPoint(_rightId, right);
                _chart.AddPoint(_targetId, target);

                //if (_mode == StreamingMode.Scrolling)
                //    TrimSeries(time);

                UpdateXAxis(time);

                if (_maxExpectedTime.HasValue && time >= _maxExpectedTime.Value)
                {
                    Stop();
                    OnStatusChanged?.Invoke("⌛ Completed");
                }
            });
        }

        private void TrimSeries(double currentTime)
        {
            double threshold = currentTime - _visibleInterval;
            _chart?.RemovePointBefore(_leftId, threshold);
            _chart?.RemovePointBefore(_rightId, threshold);
            _chart?.RemovePointBefore(_targetId, threshold);
        }

        private void UpdateXAxis(double currentTime)
        {
            if (_chart?.PlotModel == null)
                return;

            var xAxis = _chart.PlotModel.Axes.FirstOrDefault(a => a.Position == AxisPosition.Bottom) as LinearAxis;
            if (xAxis == null)
                return;

            double start = currentTime < _visibleInterval ? 0 : currentTime - _visibleInterval;
            double end = start + _visibleInterval;

            if (_maxExpectedTime.HasValue)
            {
                // Если достигли конца — зафиксировать окно в конце
                if (end >= _maxExpectedTime.Value)
                {
                    end = _maxExpectedTime.Value;
                    start = end - _visibleInterval;
                    if (start < 0) start = 0;
                }
            }

            xAxis.Zoom(start, end);
            _chart.RefreshPlot(false);
        }
        //private void UpdateXAxis(double currentTime)
        //{
        //    if (_chart?.PlotModel == null)
        //        return;

        //    var xAxis = _chart.PlotModel.Axes.FirstOrDefault(a => a.Position == AxisPosition.Bottom) as LinearAxis;
        //    if (xAxis == null)
        //        return;

        //    double end = currentTime;
        //    double start = currentTime - _visibleInterval;

        //    /*
        //    if (_maxExpectedTime.HasValue)
        //    {
        //        // если текущее окно заходит за пределы диапазона - фиксируем зум на финальной части
        //        if (end >= _maxExpectedTime.Value)
        //        {
        //            end = _maxExpectedTime.Value;
        //            start = end - _visibleInterval;
        //        }
        //    }
        //    */

        //    if (_maxExpectedTime.HasValue && end >= _maxExpectedTime.Value)
        //    {
        //        end = _maxExpectedTime.Value;
        //        start = end - _visibleInterval;
        //    }

        //    if (start < 0) start = 0;
        //    if (end < _visibleInterval) end = _visibleInterval;

        //    xAxis.Zoom(start, end);
        //    _chart.RefreshPlot(false);
        //}

        /// <summary>
        /// Отображает список точек сразу без таймера.
        /// </summary>
        public void LoadInstant(IChartControl chart, IEnumerable<DataPointSet> data,
                                string leftId = "left", string rightId = "right", string targetId = "target")
        {
            chart.UpdateSeries(leftId, data.Select(d => new DataPoint(d.Time, d.LeftEye)));
            chart.UpdateSeries(rightId, data.Select(d => new DataPoint(d.Time, d.RightEye)));
            chart.UpdateSeries(targetId, data.Select(d => new DataPoint(d.Time, d.Target)));
        }

        private void OnDataGeneratedPrev(DataPointSet data)
        {
            if (!_isConnected || _chart == null) return;
            Debug.WriteLine($"Data generated: {data}");
            // Выполняем в UI-потоке:
            Application.Current.Dispatcher.Invoke(() =>
            {
                _chart.AddPoint(_leftId, new DataPoint(data.Time, data.LeftEye));
                _chart.AddPoint(_rightId, new DataPoint(data.Time, data.RightEye));
                _chart.AddPoint(_targetId, new DataPoint(data.Time, data.Target));

                UpdateXAxis(data.Time);
                Debug.WriteLine($"Data invoked: {data}");
            });
        }
        
        private void UpdateXAxisPrev(double currentTime)
        {
            var xAxis = _chart.PlotModel.Axes.FirstOrDefault(a => a.Position == AxisPosition.Bottom) as LinearAxis;
            if (xAxis == null) return;

            if (currentTime < _provider.Settings.VisibleInterval)
                xAxis.Zoom(0, _provider.Settings.VisibleInterval);
            else
                xAxis.Zoom(currentTime - _provider.Settings.VisibleInterval, currentTime);
        }
    }
}
