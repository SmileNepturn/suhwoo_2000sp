using System;
using System.Threading;
using WMX3ApiCLR;
using WMX3ApiCLR.EcApiCLR;

namespace SwTools.Motion.WMX3
{
    public class Wmx3Factory : Wmx3Controller, IDisposable
    {
        private Thread _thread;
        private bool _isLoop = true;
        
        private CoreMotionStatus _status = new CoreMotionStatus();
        public CoreMotionStatus Status => _status;
        public CoreMotion Core => _coreMotion;
        public WMX3Api WmxApi => _wmx3Lib;
        public Ecat EcLib => _ecLib;

        private EventControl _evtCtrl = new EventControl();
        private CoreMotionEventInput[] _evtStartMotion = new CoreMotionEventInput[2];
        private CoreMotionEventInput[] _evtEndMotion = new CoreMotionEventInput[2];
        private IoEventOutput[] _evtStartIO = new IoEventOutput[2];
        private IoEventOutput[] _evtEndIO = new IoEventOutput[2];

        public Wmx3Factory()
        {
            _thread = new Thread(new ThreadStart(_Loop));
            _thread.Start();
        }

        private void _Loop()
        {
            while (_isLoop)
            {
                if (!IsOpen) { continue; }

                _coreMotion.GetStatus(ref _status);
                Thread.Sleep(1);
            }
        }

        public void Dispose()
        {
            _isLoop = false;
            if (_thread != null && _thread.IsAlive)
            {
                _thread.Abort(); // 또는 플래그 사용해 루프 종료 유도
            }

            _thread = null;
        }       

        public void SetPara()
        {
            _coreMotion.Config.SetAxisParam(AxisParm);
            _coreMotion.Config.SetParam(SysParm);
        }

        public void NCG_EventSet(int index, int axis, double startPos, double endPos, int byteAddr, int bitAddr, bool isForward)
        {
            CoreMotionEventInput.CoreMotionEventInputType type = isForward ?
                                                            CoreMotionEventInput.CoreMotionEventInputType.GreaterPos :
                                                            CoreMotionEventInput.CoreMotionEventInputType.LessPos;

            _evtStartMotion[index] = new CoreMotionEventInput();
            _evtStartMotion[index].InputFunction = type;
            _evtStartMotion[index].Input_LessPos.Axis = (uint)axis;
            _evtStartMotion[index].Input_LessPos.Pos = startPos;
            _evtStartMotion[index].Input_LessPos.UseFeedback = 1;
            _evtStartMotion[index].Input_GreaterPos.Axis = (uint)axis;
            _evtStartMotion[index].Input_GreaterPos.Pos = startPos;
            _evtStartMotion[index].Input_GreaterPos.UseFeedback = 1;

            _evtStartIO[index] = new IoEventOutput();
            _evtStartIO[index].OutputFunction = IoEventOutput.IoEventOutputType.SetIOOutBit;
            _evtStartIO[index].Output_SetIOOutBit.ByteAddress = (uint)byteAddr;
            _evtStartIO[index].Output_SetIOOutBit.BitAddress = (byte)bitAddr;
            _evtStartIO[index].Output_SetIOOutBit.Invert = 0;
            int startID = index == 0 ? 0 : 2;
            _evtCtrl.RemoveEvent(startID);
            _evtCtrl.SetEvent(ref startID, _evtStartMotion[index], _evtStartIO[index], startID);
            _evtCtrl.EnableEvent(startID, 1);

            _evtEndMotion[index] = new CoreMotionEventInput();
            _evtEndMotion[index].InputFunction = type;
            _evtEndMotion[index].Input_LessPos.Axis = (uint)axis;
            _evtEndMotion[index].Input_LessPos.Pos = endPos;
            _evtEndMotion[index].Input_LessPos.UseFeedback = 1;
            _evtEndMotion[index].Input_GreaterPos.Axis = (uint)axis;
            _evtEndMotion[index].Input_GreaterPos.Pos = endPos;
            _evtEndMotion[index].Input_GreaterPos.UseFeedback = 1;

            _evtEndIO[index] = new IoEventOutput();
            _evtEndIO[index].OutputFunction = IoEventOutput.IoEventOutputType.SetIOOutBit;
            _evtEndIO[index].Output_SetIOOutBit.ByteAddress = (uint)byteAddr;
            _evtEndIO[index].Output_SetIOOutBit.BitAddress = (byte)bitAddr;
            _evtEndIO[index].Output_SetIOOutBit.Invert = 1;
            int EndID = index == 0 ? 1 : 3;
            _evtCtrl.RemoveEvent(EndID);
            _evtCtrl.SetEvent(ref EndID, _evtEndMotion[index], _evtEndIO[index], EndID);
            _evtCtrl.EnableEvent(EndID, 1);
        }

        public void NCG_EvnetEnd(int index)
        {
            int id = index == 0 ? 0 : 2;
            _evtCtrl.EnableEvent(id, 0);
            _evtCtrl.EnableEvent(id + 1, 0);
        }
    }
}
