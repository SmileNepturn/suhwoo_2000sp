using System;

namespace SwUtil
{
    public class SwTimer
    {
        private DateTime _target;
        private int _setDelay = 0;
        public int SetDelay => _setDelay;
        private bool _enabled = false;
        public bool Enabled { get { return _enabled; } }

        /// <summary>
        /// 경과 여부 (상태만 보고 싶을 때)
        /// </summary>
        public bool IsElapsed => _enabled && DateTime.Now >= _target;
        /// <summary>
        /// 남은 시간
        /// </summary>
        public TimeSpan Remaining => _enabled ? _target - DateTime.Now : TimeSpan.Zero;

        public SwTimer()
        {
        }

        /// <summary>
        /// 타이머 시작. 이미동작중이면 재시작 안함.
        /// </summary>
        /// <param name="msec">밀리세컨드로 대기시간 입력 [ms]</param>
        public void Start(int msec)
        {
            if (!_enabled)
            {
                _setDelay = msec;
                _target = DateTime.Now.Add(new TimeSpan(0, 0, 0, 0, _setDelay));

                _enabled = true;
            }
        }

        /// <summary>
        /// 타이머 중단
        /// </summary>
        /// <param name="msec">밀리세컨드로 대기시간 입력 [ms]</param>
        public void Stop()
        {
            _enabled = false;
        }

        /// <summary>
        /// 도달 여부를 체크하고, 도달 시 타이머 중지
        /// </summary>
        /// <returns>true:설정된 시간 도달  false:진행중</returns>
        public bool Check()
        {
            if (!_enabled) return false;

            if (DateTime.Now < _target)
                return false;

            Stop();
            return true;
        }

        /// <summary>
        /// 강제로 다시 시작
        /// </summary>
        /// <param name="msec"></param>
        public void Restart(int msec)
        {
            Stop();
            Start(msec);
        }
    }
}
