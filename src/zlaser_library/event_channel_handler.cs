namespace ZLaser
{
    public class EventChannelHandler : ClientEventChannel.ISync
    {
        public void FunctionModuleStateChanged(string functionModuleId, FunctionModuleStates oldState, FunctionModuleStates newState)
        {
            if (FunctionModuleChangedCallback != null)
                FunctionModuleChangedCallback(functionModuleId, oldState, newState);
        }

        public void GeoTreeChanged(int changedFlags, GeoTreeElemId element)
        {
            if (GeoTreeChangedCallback != null)
                GeoTreeChangedCallback(changedFlags, element);
        }

        public void PropertyChanged(string name, string value)
        {
            if (PropertyChangedCallback != null)
                PropertyChangedCallback(name, value);
        }

        public void RemoteControlFrameReceived(short adr, RcCommandCodes cmd, bool toggle, short projector, int timestamp)
        {
            if (RemoteControlFrameReceivedCallback != null)
                RemoteControlFrameReceivedCallback(adr, cmd, toggle, projector, timestamp);
        }

        public void onReflectionStateChanged(string elementName, bool state)
        {
            if (onReflectionStateChangedCallback != null)
                onReflectionStateChangedCallback(elementName, state);
        }

        public delegate void FunctionModuleStateChangedDelegate(string functionModuleId, FunctionModuleStates oldState, FunctionModuleStates newState);
        public delegate void GeoTreeChangedDelegate(int changedFlag, GeoTreeElemId element);
        public delegate void PropertyChangedDelegate(string name, string value);
        public delegate void RemoteControlFrameReceivedDelegate(short adr, RcCommandCodes cmd, bool toggle, short projector, int timestamp);
        public delegate void OnReflectionStateChangedDelegate(string elementName, bool state);

        public FunctionModuleStateChangedDelegate FunctionModuleChangedCallback;
        public GeoTreeChangedDelegate GeoTreeChangedCallback;
        public PropertyChangedDelegate PropertyChangedCallback;
        public RemoteControlFrameReceivedDelegate RemoteControlFrameReceivedCallback;
        public OnReflectionStateChangedDelegate onReflectionStateChangedCallback;
    }
}