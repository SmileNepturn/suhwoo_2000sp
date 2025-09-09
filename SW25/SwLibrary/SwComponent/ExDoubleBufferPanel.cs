using System.Windows.Forms;

namespace SwComponent
{
    public class ExDoubleBufferPanel : Panel
    {
        public ExDoubleBufferPanel()
        {
            // 더블 버퍼링 활성화
            this.DoubleBuffered = true;

            // 크기 변경 시 자동 리페인트
            this.ResizeRedraw = true;

            // 추가적인 버퍼링 관련 스타일 세팅
            this.SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer, true);

            this.UpdateStyles();
        }
    }
}
