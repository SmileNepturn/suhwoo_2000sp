using SW25.MessageUI;
using SwComponent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SW25
{
    public enum EMessageType
    {
        NOTICE = 0,
        WARNING,
        ERROR,
    }

    public struct TInputMessage
    {
        /// <summary>
        /// 1번 항목 타이틀
        /// </summary>
        public string Title1;
        /// <summary>
        /// 2번 항목 타이틀
        /// </summary>
        public string Title2;
        /// <summary>
        /// 1번 항목 초기 입력값
        /// </summary>
        public string Input1;
        /// <summary>
        /// 2번 항목 초기 입력값
        /// </summary>
        public string Input2;
        /// <summary>
        /// 1번 항목 수정 가능여부
        /// </summary>
        public bool IsDisable1;
        /// <summary>
        /// 2번 항목 표시여부
        /// </summary>
        public bool IsVisible2;
    }

    public interface IInputControl<T>
    {
        event Action<T, T> OkRequested;
        event Action CancelRequested;
    }

    public interface IDialogControl
    {
        event Action YesRequested;
        event Action NoRequested;
    }

    public interface IDialogDrs
    {
        event Action InitRequested;
        event Action PeriRequested;
        event Action NoRequested;
    }

    public interface ICloseRequestable
    {
        event EventHandler CloseRequested;
    }

    public static class MessageManager
    {
        /// <summary>
        /// 기본적인 메시지창 출력 NOTICE/WARNING 출력 가능
        /// </summary>
        /// <param name="type"></param>
        /// <param name="text"></param>
        public static void ShowNotice(EMessageType type, string text)
        {
            var notice = new VwMsgNotice(type, text);
            FmMain.Instance.ShowMessageOverlay(notice);
        }

        public static void ShowSafty()
        {
            var view = new VwMsgSafty();
            FmMain.Instance.ShowMessageOverlay(view);
        }

        public static void ShowWait()
        {
            var view = new VwMsgWait();
            FmMain.Instance.ShowMessageOverlay(view);
        }

        public static void ShowLogin()
        {
            var view = new VwMsgLogin();
            FmMain.Instance.ShowMessageOverlay(view);
        }

        /// <summary>
        /// 에러 메시지창 출력
        /// </summary>
        public static void ShowError()
        {
            var error = new VwMsgError();
            FmMain.Instance.ShowErrorOverlay(error);
        }

        public static void ShowWarm()
        {
            var view = new VwMsgWarm();
            FmMain.Instance.ShowMessageOverlay(view);
        }

        public static void ShowGreen()
        {
            var view = new VwMsgGreen();
            FmMain.Instance.ShowMessageOverlay(view);
        }

        /// <summary>
        /// 값을 입력받는 메시지창 출력
        /// </summary>
        /// <param name="title1"></param>
        /// <param name="title2"></param>
        public static Task<(bool, string, string)> ShowInputAsync(TInputMessage parm)
        {
            var input = new VwMsgInput(parm);
            var tcs = new TaskCompletionSource<(bool, string, string)>();

            input.OkRequested += (val1, val2) =>
            {
                tcs.TrySetResult((true, val1, val2));
                FmMain.Instance.HideMessageOverlay();
            };

            input.CancelRequested += () =>
            {
                tcs.TrySetResult((false, null, null));
                FmMain.Instance.HideMessageOverlay();
            };

            FmMain.Instance.ShowMessageOverlay(input);
            return tcs.Task;
        }

        /// <summary>
        /// 입력 오버레이를 동기적으로 호출 (백그라운드에서 안전하게 호출 가능)
        /// </summary>
        public static (bool ok, string v1, string v2) ShowInputBlocking(TInputMessage parm)
        {
            // 1) UI 스레드에서 Task 생성 (오버레이 띄우기)
            var task = _InvokeOnUI(() => ShowInputAsync(parm));

            // 2) 백그라운드 스레드는 결과가 셋될 때까지 대기 (UI는 자유롭게 이벤트 처리)
            return task.GetAwaiter().GetResult();
        }

        public static Task<bool> ShowDialogAsync(string text)
        {
            var dialog = new VwMsgDialog(text);
            var tcs = new TaskCompletionSource<bool>();

            dialog.YesRequested += () =>
            {
                tcs.TrySetResult(true);
                FmMain.Instance.HideMessageOverlay();
            };

            dialog.NoRequested += () =>
            {
                tcs.TrySetResult(false);
                FmMain.Instance.HideMessageOverlay();
            };

            FmMain.Instance.ShowMessageOverlay(dialog);
            return tcs.Task;
        }

        /// <summary>
        /// 예/아니오 다이얼로그를 동기적으로 호출 
        /// </summary>
        public static bool ShowDialogBlocking(string text)
        {
            var task = _InvokeOnUI(() => ShowDialogAsync(text));
            return task.GetAwaiter().GetResult();
        }

        /// <summary>
        /// 드레싱 시작시 선택화면
        /// </summary>
        /// <returns>0:취소  1:Init  2:Peri</returns>
        public static Task<int> ShowDialogDrsAsync()
        {
            var dialog = new VwMsgDrs();
            var tcs = new TaskCompletionSource<int>();

            dialog.InitRequested += () =>
            {
                tcs.TrySetResult(1);
                FmMain.Instance.HideMessageOverlay();
            };

            dialog.PeriRequested += () =>
            {
                tcs.TrySetResult(2);
                FmMain.Instance.HideMessageOverlay();
            };

            dialog.NoRequested += () =>
            {
                tcs.TrySetResult(0);
                FmMain.Instance.HideMessageOverlay();
            };

            FmMain.Instance.ShowMessageOverlay(dialog);
            return tcs.Task;
        }


        /// <summary>
        /// UI 스레드에서 수행할 동작을 보장하는 Invoke 헬퍼
        /// </summary>
        private static T _InvokeOnUI<T>(Func<T> func)
        {
            if (FmMain.Instance.InvokeRequired)
                return (T)FmMain.Instance.Invoke(func);
            return func();
        }

    }
}
