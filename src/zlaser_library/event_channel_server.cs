using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Thrift;
using Thrift.Server;
using Thrift.Transport;

namespace ZLaser
{
    class EventChannelServer
    {
        public enum ProcessState { UNDEFINED, INIT, RUNNING, STOPPED, ERROR };

        public EventChannelServer(ClientEventChannel.ISync eventChannelHandler)
        {
            state = ProcessState.UNDEFINED;
            interfaceHandler = eventChannelHandler;
        }

        public void Start()
        {
            if (state != ProcessState.RUNNING)
            {
                TProcessor processor = new ClientEventChannel.Processor(interfaceHandler);
                listener = new TcpListener(System.Net.IPAddress.Any, 0);  // "0" select available port automatically
                socket = new TServerSocket(listener);
                thriftServer = new TSimpleServer(processor, socket);
                serverThread = new Thread(new ParameterizedThreadStart(this.serverThredFunction));
                serverThread.Start();
            }
        }

        public void Stop()
        {
            if (serverThread != null)
            {
                thriftServer.Stop();
                serverThread.Join();
                serverThread = null;
            }
            state = ProcessState.STOPPED;
        }
        private void serverThredFunction(Object param)
        {
            try
            {
                state = ProcessState.RUNNING;
                thriftServer.Serve();
                state = ProcessState.STOPPED;
            }
            catch (TException)
            {
                state = ProcessState.ERROR;
            }
        }

        private ProcessState state;
        public ProcessState State
        {
            get { return state; }
        }

        public int Port
        {
            get { return ((IPEndPoint)listener.LocalEndpoint).Port; }
        }

        private TcpListener listener;
        private Thread serverThread;
        private TSimpleServer thriftServer;
        private TServerSocket socket;
        private ClientEventChannel.ISync interfaceHandler;
    }

}