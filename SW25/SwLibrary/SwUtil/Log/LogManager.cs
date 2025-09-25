using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

public enum ELogType
{
    SYSTEM,
    UI,
    SEQUENCE,
    SPINDLE,
    SECSGEM,
}

public enum ELogLevel
{
    INFO,
    WARN,
    ERROR
}

public class LogItem
{
    public DateTime Time { get; set; }
    public ELogType Type { get; set; }
    public ELogLevel Level { get; set; }
    /// <summary>
    /// 로그 파일 저장시 폴더명. 빈문자열로 입력시 사용안함.
    /// ex) 기본경로//날짜//파트//로그 저장 시간(시 기준).log
    /// </summary>
    public string Part { get; set; } = "";
    public string Message { get; set; }

    // 선택: 일반 로그도 정렬 열 맞춤
    private const int COL_TIME = 23;   // "yyyy-MM-dd HH:mm:ss.fff" = 23
    private const int COL_LEVEL = 7;   // INFO/WARN/ERROR

    public override string ToString()
    {
        return
            $"{Time:yyyy-MM-dd HH:mm:ss.fff} " +
            $"{Level,-COL_LEVEL}" +
            $"{Message}";
    }
}

public class LogManager
{
    private static readonly Lazy<LogManager> _instance = new Lazy<LogManager>(() => new LogManager());
    public static LogManager Instance => _instance.Value;

    // 원하는 열 너비 (필요시 조절)
    private const int COL_STATE = 8;
    private const int COL_SEQ = 25;
    private const int COL_STEP = 6;   // D3 + 여백
    private const int COL_SUBSTEP = 6;   // D3 + 여백
    private const int COL_MSG = 60;
    private const int COL_POS = 10;  // "123.456" 같은 숫자 폭
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture; // 숫자 형식은 InvariantCulture를 써서 소수점 구분자가 로케일에 따라 바뀌지 않게


    private readonly ConcurrentQueue<LogItem> _queue = new ConcurrentQueue<LogItem>();
    private readonly CancellationTokenSource _cts = new CancellationTokenSource();
    private readonly int _maxQueueSize = 10000;
    private string _logDir;

    private int _delDay = 30;

    private LogManager()
    {
        Task.Factory.StartNew(_ProcessQueue, _cts.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        Task.Factory.StartNew(_DeleteOldLogs, _cts.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
    }

    public void SetDirectory(string path)
    {
        _logDir = path;
        Directory.CreateDirectory(_logDir);
    }

    public void SetDeleteDay (int day)
    {
        _delDay = day;
    }

    public void Log(ELogType type, ELogLevel level, string message, string part = "")
    {
        if (_queue.Count >= _maxQueueSize)
            _queue.TryDequeue(out _); // 오래된 항목 제거

        _queue.Enqueue(new LogItem
        {
            Time = DateTime.Now,
            Type = type,
            Level = level,
            Part = part,
            Message = message
        });
    }

    private async Task _ProcessQueue()
    {
        while (!_cts.Token.IsCancellationRequested)
        {
            while (_queue.TryDequeue(out var logItem))
            {
                _SaveToFile(logItem);
            }

            await Task.Delay(10);
        }
    }

    private void _SaveToFile(LogItem log)
    {
        try
        {
            // 년/월/일 디렉터리 생성
            string datePath = Path.Combine(_logDir,
                                           log.Time.ToString("yyyy"),
                                           log.Time.ToString("MM"),
                                           log.Time.ToString("dd"),
                                           log.Type.ToString(),
                                           log.Part);

            Directory.CreateDirectory(datePath);

            string fileName = $"{log.Time:yyyyMMdd HH}.log";
            string filePath = Path.Combine(datePath, fileName);
            if (!File.Exists(filePath))
            {
                // 최초 생성시 헤더 생성
                if (log.Type == ELogType.SEQUENCE)
                { File.AppendAllText(filePath, _SeqLogHeader() + Environment.NewLine); }
            }

            File.AppendAllText(filePath, log.ToString() + Environment.NewLine);
        }
        catch
        {
            // 로그 저장 실패 무시
        }
    }

    private async Task _DeleteOldLogs()
    {
        while (!_cts.Token.IsCancellationRequested)
        {
            // 기간 설정 안하면 수행 안함
            if (_delDay == 0)
            { continue; }

            try
            {
                var files = Directory.GetFiles(_logDir, "*.log");
                var now = DateTime.Now;

                foreach (var file in files)
                {
                    var creationTime = File.GetCreationTime(file);
                    if ((now - creationTime).TotalDays > _delDay)
                    {
                        File.Delete(file);
                    }
                }
            }
            catch
            {
                // 삭제 실패 무시
            }

            await Task.Delay(TimeSpan.FromHours(1)); // 1시간 주기로 정리
        }
    }

    public void Stop()
    {
        _cts.Cancel();
    }

    // (선택) 헤더 출력용
    private string _SeqLogHeader()
    {
        return
            $"{"Time",-24}" +
            $"{"Level",-7}" +
            $"{"State",-COL_STATE}" +
            $"{"Sequence",-COL_SEQ}" +
            $"{"Step",-COL_STEP}" +
            $"{"Sub",-COL_SUBSTEP}" +
            $"{"Message",-COL_MSG}" +
            $"{"Pos(mm)",COL_POS}";
    }

    // 공통 라인 포맷터
    public string SeqLogLine(string state, string sequence, int step, int subStep, string msg, double? pos = null)
    {
        // 숫자 정렬: 폭 뒤에 서식 지정 (예: ,6:D3  ,10:0.###)
        return
            $"{state,-COL_STATE}" +
            $"{sequence,-COL_SEQ}" +
            $"{step,-COL_STEP:D3}" +
            $"{subStep,-COL_SUBSTEP:D3}" +
            $"{msg,-COL_MSG}" +
            $"{(pos.HasValue ? pos.Value.ToString("0.###", Inv) : string.Empty),COL_POS}";
    }
}
