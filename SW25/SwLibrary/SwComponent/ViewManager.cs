using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SwComponent
{
    public class ViewManager<TEnum> where TEnum : Enum 
    {
        private readonly Panel _container;
        private readonly Dictionary<TEnum, IViewControl> _views = new Dictionary<TEnum, IViewControl>();
        private TEnum _currentKey;
        public TEnum Current => _currentKey;
        private IViewControl _currentView;

        private readonly Timer _timer;

        public ViewManager(Panel container, int intervalMs = 100)
        {
            _container = container;
            _timer = new Timer { Interval = intervalMs };
            _timer.Tick += Timer_Tick;
        }

        /// <summary>
        /// 뷰 등록 (Panel에 자동 추가)
        /// </summary>
        /// <param name="key"></param>
        /// <param name="view"></param>
        public void Register(TEnum key, IViewControl view)
        {
            _views[key] = view;

            if (view is Control ctrl)
            {
                ctrl.Dock = DockStyle.Fill;
                ctrl.Visible = false;
                _container.Controls.Add(ctrl);
            }
        }

        /// <summary>
        /// 화면 단순 전환
        /// </summary>
        /// <param name="key"></param>
        public void Show(TEnum key)
        {
            if (_currentView != null && _currentKey.Equals(key))
            {
                // 같은 뷰라도 다시 들어오면 타이머 리셋
                if (!_timer.Enabled)
                    _timer.Start();
                _currentView.Open();
                return;
            }

            if (_currentView is IViewControl oldView && oldView is Control oldCtrl)
            {
                oldView.Close();
                oldCtrl.Visible = false;
            }

            if (_views.TryGetValue(key, out var newView) && newView is Control newCtrl)
            {
                newView.Open();
                newCtrl.Visible = true;
                _currentKey = key;
                _currentView = newView;

                 // 보이는 뷰가 있을 때만 작동
                if (!_timer.Enabled)
                    _timer.Start();
            }
        }

        /// <summary>
        /// 타이머 중지
        /// </summary>
        public void Stop() => _timer.Stop();

        public void Get()
        {
            foreach (IViewControl view in _views.Values)
            {
                view.Get();
            }
        }

        public void Get(TEnum key)
        {
            _views[key].Get();
        }

        public void Set()
        {
            foreach (IViewControl view in _views.Values)
            {
                view.Set();
            }
        }

        public void Set(TEnum key)
        {
            _views[key].Set();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_currentView is IViewControl ctrl)
                ctrl.OnTick();
        }

        /// <summary>
        /// 모든 뷰 정리 및 패널 초기화
        /// </summary>
        public void Dispose()
        {
            _container.Controls.Clear();

            foreach(var view in _views)
            {
                view.Value.Release();
            }

            _timer.Enabled = false;
            _timer.Dispose();
        }
    }
}
