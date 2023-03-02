using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Threading;
using Thrift.Protocol;
using ZLaser;

namespace Projectors
{
    public class ZClient
    {
        private static Process _ZClientService;
        public ZlpClient client;
        public string ConfigFile;
        public string Service;
        public string zlpServiceIp;
        public int zlpServicePort;

        private Dictionary<string, Dictionary<string, PointSearchResult>> projectorResults= new Dictionary<string, Dictionary<string, PointSearchResult>>();

        public void ConnectToService()
        {
            client = new ZlpClient();
            try
            {
                client.Connect(zlpServiceIp, zlpServicePort);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<string> ScanProjectors()
        {
            var projectors = client.GetProjectors(false, "");
            if (projectors.Count > 0)
            {
                Console.WriteLine("Available projectors:");
                foreach (var serialNumber in projectors)
                    Console.WriteLine(serialNumber);
            }
            return projectors;
        }

        public void StartProjection()
        {
            client.updateProjection();
        }

        public void StopProjection()
        {
            client.stopProjection();
        }

        public void LoadConfig()
        {
            LoadConfig(ConfigFile);
        }

        public void LoadConfig(string ConfigFile)
        {
            if (!File.Exists(ConfigFile)) throw new Exception("Config file does not exists: " + ConfigFile);

            // Check if the file is right format
            if (Path.GetExtension(ConfigFile) != ".info") throw new Exception("Config file is invalid: " + ConfigFile);

            client.ReadConfig(ConfigFile);
        }

        public void Close()
        {
            client.Disconnect();
        }

        public void LaunchService()
        {
            // Launch Z-Laser Service
            _ZClientService = new Process();
            // Use ProcessStartInfo class
            _ZClientService.StartInfo.UseShellExecute = false;
            _ZClientService.StartInfo.FileName = Service;
            _ZClientService.StartInfo.RedirectStandardOutput = false;
            _ZClientService.StartInfo.CreateNoWindow = false;
            _ZClientService.StartInfo.Arguments = "-c " + ConfigFile;
            // Closes all zServices that have been running in backgroud, to avoid error from closing the client wrongly
            foreach (var p in Process.GetProcessesByName("zService"))
            {
                Console.WriteLine("zService has been running in the backgroud, closing it");
                p.Kill();
                Thread.Sleep(200);
            }

            // Try to start the zService
            try
            {
                Console.WriteLine("Starting zService");
                _ZClientService.Start();
            }
            catch
            {
                throw new Exception("Faild to start the ZClient Service, ensure this is the path to the service : " +
                                    _ZClientService.StartInfo.FileName);
            }
        }

        public void KillService()
        {
            // Uncomment the following lines if you want to press a key before exiting.
            Console.WriteLine("Press return to exit");
            Console.ReadLine();
            // _ZClientService.CloseMainWindow();
            // _ZClientService.Close();
            foreach (var p in Process.GetProcessesByName("zService"))
            {
                Console.WriteLine("Shutting down zService");
                p.Kill();
                Thread.Sleep(200);
            }

            Thread.Sleep(1000);
            Environment.Exit(0);
            // Free resources associated with process zService.
        }

        public void ProjectTargets()
        {
            foreach (var projectorResult in projectorResults)
            {
                var projectorId = projectorResult.Key;
                List<Vector2D> positions = new List<Vector2D>();
                List<MarkerType> markers = new List<MarkerType>();
                List<int> sizes = new List<int>();
                foreach (var pointResult in projectorResult.Value)
                {
                    positions.Add(pointResult.Value.Position);
                    markers.Add(pointResult.Value.Found ? MarkerType.diagonalCross : MarkerType.square);
                    sizes.Add(80);
                }
                client.projectMarkers(projectorId, positions, markers, sizes);
            }
        }

        public void AutoCalibration(string[] projectorIds, string CoordinateSystemName)
        {
            CoordinateSystem cs;

            //Start by pulling the coordinate system if it already exists
            if (!client.GeoTreeElemExist(CoordinateSystemName))
            {
                //Fetch any existing references object
                var ro_elements = client.GetGeoTreeIds("", GeoTreeElemTypes.REFOBJECT);

                //Get the refObjects for this coordinate system and projector id. There should only be 1 per projector
                var refObjectElements = ro_elements.Where(x => client.GetReferenceobject(x.Name).CoordinateSystem == CoordinateSystemName && projectorIds.Contains(client.GetReferenceobject(x.Name).ProjectorID));
                if (refObjectElements.Count() == 0)
                {
                    throw new Exception("Coordinate system " + CoordinateSystemName + " is not available");
                }
                if (refObjectElements.Count() != projectorIds.Count())
                {
                    throw new Exception("ZLP configuration not valid. There is a mistmatch between the number of projectors and reference objects");
                }
                cs = null;
                foreach(var refObjctElmnt in refObjectElements)
                {
                    if (cs == null)
                    {
                        cs = CoordSysFromRefObject(client.GetReferenceobject(refObjctElmnt.Name), CoordinateSystemName);
                    }
                    else
                    {
                        cs = CoordSysFromRefObject(client.GetReferenceobject(refObjctElmnt.Name), cs);
                    }
                }
                client.setCoordinateSystem(cs); //Set coordinate system to service
                //Now that we have a coordinate system, we can remove the referenceObject
                foreach (var refObject in refObjectElements)
                {
                    client.RemoveGeoTreeElem(refObject.Name);
                }
            }
            else
            {
                cs = client.getCoordinateSystem(CoordinateSystemName);
            }

            //Scan points
            foreach (var projector in projectorIds)
            {
                var pointSearchResults = ScanPoints(projector, cs.ProjectorSetups[projector].TracePoints, new PointSearchParameters());
                if (pointSearchResults.Count(x => x.Value.Found) >= cs.ProjectorSetups[projector].MinNumPoints)
                {
                    client.calculateProjectorSetup(cs.Name, projector, getResultPositions(pointSearchResults));
                }
                projectorResults.Remove(projector); //Remove previous results (if any)
                projectorResults.Add(projector, pointSearchResults);
            }

            return;
        }

        public Dictionary<string, double> getCalibrationErrors(string projector, string CoordinateSystemName)
        {
            var dict = new Dictionary<string, double>();
            var cs = client.getCoordinateSystem(CoordinateSystemName);
            foreach(var T in projectorResults[projector])
            {
                dict.Add(T.Key, T.Value.Found? cs.ProjectorSetups[projector].TracePoints[T.Key].ProjectionError : double.NaN);
            }
            return dict;
        }

        private Dictionary<string,Vector2D> getResultPositions(Dictionary<string, PointSearchResult> results, bool forProjectorSetup = true)
        {
            var resultPosition = new Dictionary<string,Vector2D>();
            foreach(var result in results)
            {
                if (forProjectorSetup && !result.Value.Found) continue; //skip if point not found if used for projector setup
                resultPosition.Add(result.Key, result.Value.Position);
            }
            return resultPosition;
        }

        private CoordinateSystem CoordSysFromRefObject(Referenceobject referenceObject, string CoordinateSystemName)
        {
            CoordinateSystem cs =  new CoordinateSystem();
            cs.Name = CoordinateSystemName;
            cs.ProjectorSetups = new Dictionary<string, ProjectorSetup>();
            cs.ReferencePoints = new Dictionary<string, Vector3D>();
            return CoordSysFromRefObject(referenceObject, cs);
        }

        private CoordinateSystem CoordSysFromRefObject(Referenceobject referenceObject, CoordinateSystem cs)
        {
            //We will need to populate this dictionaries from either the ref object
            var tracePoints = new Dictionary<string, TracePoint>();
            var referencePoints_aux = new Dictionary<string, Vector3D>();

            //Extract reference points from reference object and add them to coordinate system
            foreach (var refPoint in referenceObject.RefPointList)
            {
                string name = refPoint.Name;
                bool duplicate = false;
                //if a ref point with that name already exists check if it is a duplicate or needs to be renamed
                if (cs.ReferencePoints.ContainsKey(name))
                {
                    if (!(cs.ReferencePoints[name] == refPoint.RefPoint)) //Only name is duplicated => rename
                    {
                        name = refPoint.Name + "_" + referenceObject.ProjectorID;
                    }
                    else //Full duplicate => only add TracePoint
                    {
                        duplicate = true;
                    }
                }
                //Add ref point to system and trace point to tracepoint dict
                if (!duplicate) cs.ReferencePoints.Add(name, refPoint.RefPoint);
                tracePoints.Add(name, new TracePoint() { Position = refPoint.TracePoint });
            }

            var setup = new ProjectorSetup() {TracePoints = tracePoints, MinNumPoints = 4}; //Add points to projector setup
            cs.ProjectorSetups.Add(referenceObject.ProjectorID, setup); //Add projector setup

            return cs;
        }

        private Dictionary<string, PointSearchResult> ScanPoints(string projectorId, Dictionary<string, TracePoint> tracePoints, PointSearchParameters searchParameters)
        {
            var results = new Dictionary<string, PointSearchResult>();
            foreach(var tracePoint in tracePoints)
            {
                results.Add(tracePoint.Key, ScanPoint(projectorId, tracePoint.Value, searchParameters));
            }
            return results;
        }

        private PointSearchResult ScanPoint(string projectorId, TracePoint tracePoint, PointSearchParameters searchParameters)
        {
            client.startPointSearch(projectorId, tracePoint.Position, searchParameters);
            while (true)
            {
                Thread.Sleep(20);
                var result = client.getPointSearchResult(projectorId);
                if (!result.StillSearching)
                {
                    if (!result.Found)//if the point is not found, keep the previous tracepoint
                    {
                        result.Position = tracePoint.Position;
                    }
                    return result;
                }
            }
        }

    }
}