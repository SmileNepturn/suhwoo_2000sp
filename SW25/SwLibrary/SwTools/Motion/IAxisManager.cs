namespace SwTools.Motion
{
    public interface IAxisManager
    {
        /// <summary>
        /// 축 제어 클래스 조회
        /// </summary>
        /// <param name="axisNo">축의 소프트웨어 아이디</param>
        /// <returns></returns>
        IAxis GetAxis(int axisNo);
        /// <summary>
        /// 축의 셋팅 정보를 조회
        /// </summary>
        /// <param name="axisNo">축의 소프트웨어 아이디</param>
        /// <returns></returns>
        AxisRuntimeSetting GetRunSetting(int axisNo);
        /// <summary>
        /// 축 이름 정보를 조회
        /// </summary>
        /// <param name="axisNo"></param>
        /// <returns></returns>
        AxisInitSetting GetInitSetting(int axisNo);
        /// <summary>
        /// 축의 셋팅 정보 저장
        /// </summary>
        void Save();
        /// <summary>
        /// 축의 셋팅 정보 불러오기
        /// </summary>
        void Load();
        /// <summary>
        /// 제어기의 축관련 디바이스 생성 및 오픈
        /// </summary>
        /// <returns></returns>
        string Open();
        /// <summary>
        /// 제어기의 축관련 디바이스 종료 및 스레드 정지
        /// </summary>
        /// <returns></returns>
        string Close();

        void NCG_Start(int index, int axis, double startPos, double endPos, int byteAddr, int bitAddr, bool isForward);

        void NCG_End(int index);
    }
}
