using System;
using System.Collections.Generic;
using System.Threading;
using Thrift.Protocol;
using Thrift.Transport;


namespace ZLaser
{
    public class ZlpClient : ServiceInterface.Client
    {
        EventChannelServer eventChannel = null;
        public ZlpClient() : base(null)
        {

        }
        public void Connect(string host, int port, bool useEventChannel = true)
        {
            try
            {
                TSocket sock = new TSocket(host, port);
                TBufferedTransport transport = new TBufferedTransport(sock);
                TBinaryProtocol protocol = new TBinaryProtocol(transport);

                if (useEventChannel)
                {
                    eventChannelHandler = new EventChannelHandler();
                    eventChannel = new EventChannelServer(eventChannelHandler);
                    eventChannel.Start();
                    Thread.Sleep(500);
                }
                sock.Timeout = 500;

                this.iprot_ = protocol;
                this.oprot_ = protocol;
                this.sock = sock;
                this.transport = transport;

                transport.Open();

                if (eventChannel != null)
                {
                    ConnectClientEventChannel(eventChannel.Port);
                }

                sock.Timeout = 50000; // timeout for longterm running functions
            }
            catch (Exception e)
            {
                Disconnect();
                throw new Exception("Could not establish a connection: " + Environment.NewLine + e.ToString());
            }

        }

        public void Disconnect()
        {
            if (eventChannel != null)
            {
                DisconnectClientEventChannel();
                eventChannel.Stop();
            }
            transport.Close();
        }

        public List<string> ScanProjectors(string addresses = "")
        {
            return GetProjectors(true, addresses);
        }

        public List<string> ScanProjectorRange(string addressMin, string addressMax)
        {
            string rangeAddress = addressMin + "," + addressMax;
            return GetProjectors(true, rangeAddress, true);
        }

        public List<string> GetProjectors(bool scan = false, string scanAddresses = "", bool isRange = false)
        {
            if (scan)
            {
                SetProperty("config.projectorManager.cmdGetProjectors.scan", "1");
                SetProperty("config.projectorManager.cmdGetProjectors.isRanges", isRange ? "true" : "false");
                SetProperty("config.projectorManager.cmdGetProjectors.scanAddresses", scanAddresses);

                SetProperty("config.projectorManager.cmdGetProjectors", "1");
            }
            string projectors = "";
            try
            {
                projectors = GetProperty("config.projectorManager.cmdGetProjectors.result.entries");
            }
            catch (Thrift.TApplicationException)
            {
                Console.WriteLine("`cmdGetProjectors` did not return any results: \".cmdGetProjectors.result.entries\" is empty.\n");
            }
            return new List<string>(projectors.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        }

        public void ActivateProjector(string projectorSerial)
        {
            SetProperty("config.projectorManager.cmdActivateProjector.serial", projectorSerial);
            SetProperty("config.projectorManager.cmdActivateProjector.active", "1");
            SetProperty("config.projectorManager.cmdActivateProjector", "1");
            GetCoordinatesystemList(); // blocks until projector is active
        }

        public void DeactivateProjector(string projectorSerial)
        {
            SetProperty("config.projectorManager.cmdActivateProjector.serial", projectorSerial);
            SetProperty("config.projectorManager.cmdActivateProjector.active", "0");
            SetProperty("config.projectorManager.cmdActivateProjector", "1");
        }

        public void SetPropertyChangedCallback(EventChannelHandler.PropertyChangedDelegate callback)
        {
            eventChannelHandler.PropertyChangedCallback = callback;
        }

        public void SetFunctionModuleStateChangedCallback(EventChannelHandler.FunctionModuleStateChangedDelegate callback)
        {
            eventChannelHandler.FunctionModuleChangedCallback = callback;
        }

        EventChannelHandler eventChannelHandler;
        TSocket sock;
        TTransport transport;
        //! Class to initialize thrift-types, because otherwise there may be null references
        public static class allocator
        {
            public static void initializeGeoTreeElement<T>(ref T geoelem)
            {
                typeof(T).GetProperty("Name").SetValue(geoelem, "");
                typeof(T).GetProperty("Activated").SetValue(geoelem, false);
            }

            public static void initializeElement3d<T>(ref T elem3d)
            {
                initializeGeoTreeElement(ref elem3d);
                typeof(T).GetProperty("UserTrans").SetValue(elem3d, Matrix4x4());
            }

            public static void initializeProjectionElement<T>(ref T projElem)
            {
                initializeElement3d(ref projElem);
                typeof(T).GetProperty("Pen").SetValue(projElem, (Int16)0);
                typeof(T).GetProperty("CoordinateSystemList").SetValue(projElem, new List<string>());
                typeof(T).GetProperty("ProjectorIDList").SetValue(projElem, new List<string>());
            }

            public static Matrix4x4 Matrix4x4()
            {
                Matrix4x4 mat = new Matrix4x4();
                mat.Data = new List<List<double>>();
                mat.Data.Add(new List<double> { 1, 0, 0, 0 });
                mat.Data.Add(new List<double> { 0, 1, 0, 0 });
                mat.Data.Add(new List<double> { 0, 0, 1, 0 });
                mat.Data.Add(new List<double> { 0, 0, 0, 1 });
                return mat;
            }

            public static GeoTreeElement GeoTreeElement(string name = "")
            {
                GeoTreeElement geoelem = new GeoTreeElement();
                initializeGeoTreeElement(ref geoelem);
                geoelem.Name = name;
                return geoelem;
            }

            public static Element3d Element3d(string name = "")
            {
                Element3d elem3d = new Element3d();
                initializeElement3d(ref elem3d);
                elem3d.Name = name;
                return elem3d;
            }

            public static ProjectionElement ProjectionElement(string name = "")
            {
                ProjectionElement projElem = new ProjectionElement();
                initializeProjectionElement(ref projElem);
                projElem.Name = name;
                return projElem;
            }

            public static Polyline Polyline(string name = "")
            {
                Polyline pline = new Polyline();
                initializeProjectionElement(ref pline);
                pline.Name = name;
                pline.PolylineList = new List<List<Vector3D>>();
                return pline;
            }

            public static Referencepoint Referencepoint(string name = "")
            {
                Referencepoint refPoint = new Referencepoint();
                refPoint.Name = name;
                refPoint.Activated = false;
                refPoint.RefPoint = Vector3D();
                refPoint.TracePoint = Vector2D();
                refPoint.CrossSize = Vector2D(10, 10);
                refPoint.Distance = 0.0;
                return refPoint;
            }

            public static Referenceobject Referenceobject(string name = "")
            {
                Referenceobject refObj = new Referenceobject();
                refObj.Name = name;
                refObj.Activated = false;
                refObj.FieldTransMat = Matrix4x4();
                refObj.RefPointList = new List<Referencepoint>();
                refObj.ProjectorID = "";
                refObj.CoordinateSystem = "";
                return refObj;
            }

            public static CircleSegment CircleSegment(string name = "", double x = 0, double y = 0, double r = 1)
            {
                CircleSegment circleSeg = new CircleSegment();
                initializeProjectionElement(ref circleSeg);
                circleSeg.Name = name;
                circleSeg.Center = Vector3D(x, y);
                circleSeg.Radius = r;
                return circleSeg;
            }

            public static OvalSegment OvalSegment(string name = "", double x = 0, double y = 0, double w = 1, double h = 1)
            {
                OvalSegment ovalseg = new OvalSegment();
                initializeProjectionElement(ref ovalseg);
                ovalseg.Name = name;
                ovalseg.Center = new Vector3D();
                ovalseg.Width = w;
                ovalseg.Height = h;
                return ovalseg;
            }

            public static TextElement TextElement(string name = "", double x = 0, double y = 0, string text = "", double height = 1)
            {
                TextElement textelement = new TextElement();
                initializeProjectionElement(ref textelement);
                textelement.Name = name;
                textelement.Position = Vector3D(x, y);
                textelement.Text = text;
                textelement.Font = "";
                textelement.Height = height;
                return textelement;
            }

            public static Vector3D Vector3D(double x = 0, double y = 0, double z = 0)
            {
                return new Vector3D(x, y, z);
            }

            public static Vector2D Vector2D(double x = 0, double y = 0)
            {
                return new Vector2D(x, y);
            }

            public static GeoTreeGroup GeoTreeGroup(string name = "")
            {
                GeoTreeGroup grp = new GeoTreeGroup();
                grp.Name = name;
                return grp;
            }
            public static Group3d Group3d(string name = "")
            {
                Group3d grp = new Group3d();
                grp.Name = name;
                initializeElement3d(ref grp);
                return grp;
            }
            public static ClipGroup ClipGroup(string name = "")
            {
                ClipGroup grp = new ClipGroup();
                grp.Name = name;
                grp.ProjectorMap = new Dictionary<string, bool>();
                return grp;
            }
        }
    }

}
