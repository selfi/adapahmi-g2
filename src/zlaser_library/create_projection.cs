using System;
using System.Threading;
using System.Collections.Generic;
using ZLaser;

public static class CreateProjection {

    public static Polyline createPolyline() {
        Polyline polyline = ZlpClient.allocator.Polyline();
        polyline.Activated = true;

        Vector3D point;
        List<Vector3D> lineStringA = new List<Vector3D>();
        List<Vector3D> lineStringB = new List<Vector3D>();
        List<List<Vector3D>> multiLineString = new List<List<Vector3D>>();

        point = ZlpClient.allocator.Vector3D();
        point.X = 100;
        point.Y = 100;
        point.Z = 0;
        lineStringA.Add(point);

        point = ZlpClient.allocator.Vector3D();
        point.X = 100;
        point.Y = -100;
        point.Z = 0;
        lineStringA.Add(point);

        point = ZlpClient.allocator.Vector3D();
        point.X = -100;
        point.Y = -100;
        point.Z = 0;
        lineStringB.Add(point);

        point = ZlpClient.allocator.Vector3D();
        point.X = -100;
        point.Y = 100;
        point.Z = 0;
        lineStringB.Add(point);

        multiLineString.Add(lineStringA);
        multiLineString.Add(lineStringB);

        polyline.PolylineList = multiLineString;

        return polyline;
    }

    public static CircleSegment createCircle() {
        CircleSegment circle = ZlpClient.allocator.CircleSegment();
        Vector3D center = ZlpClient.allocator.Vector3D();
        center.X = 200;
        center.Y = 200;
        center.Z = 0;
        circle.Center = center;

        circle.Radius = 250;

        Vector3D normal = ZlpClient.allocator.Vector3D();
        double tilt = 60d / 100d * Math.PI;
        normal.X = Math.Sin(tilt);
        normal.Y = 0;
        normal.Z = Math.Cos(tilt);
        circle.Normal = normal;

        circle.Activated = true;

        return circle;
    }

    public static CircleSegment createArc() {
        CircleSegment arc = ZlpClient.allocator.CircleSegment();
        Vector3D center = ZlpClient.allocator.Vector3D();
        center.X = -200;
        center.Y = 400;
        center.Z = 0;
        arc.Center = center;

        arc.Radius = 200;        
        arc.StartAngle = 90;
        arc.EndAngle = 100;
        arc.Activated = true;

        return arc;
    }

    public static TextElement createText() {
        TextElement text = ZlpClient.allocator.TextElement();
        Vector3D position = ZlpClient.allocator.Vector3D();
        position.X = 100;
        position.Y = 0;
        position.Z = 0;

        text.Text = "Z-Laser";
        text.CharSpacing = 100;
        text.Height = 100;
        text.Angle = 25;
        text.Activated = true;

        return text;
    }

    public static void run(string host, int ip) {
        Console.WriteLine("Example: Create projection.");

        ZlpClient client = new ZlpClient();

        try {
            client.Connect(host, ip);
        } catch (Exception) {
            throw new Exception("Faild to connect to ZLP-Service (" + host + ":" + ip.ToString() + ")");
        }

        List<string> projectors = client.ScanProjectors();

        if (projectors.Count > 0) {
            Console.WriteLine("Available projectors:");

            foreach (string serialNumber in projectors)
                Console.WriteLine(serialNumber);

            string projector = projectors[0];
            client.ActivateProjector(projector);

            // create projection elements

            Polyline polyline = createPolyline();
            CircleSegment circle = createCircle();
            CircleSegment arc = createArc();
            TextElement text = createText();

            // create group

            string projectionGroup = "my_group";
            polyline.Name = projectionGroup + "/my_polyline";
            circle.Name = projectionGroup + "/my_circle";
            arc.Name = projectionGroup + "/my_arc";
            text.Name = projectionGroup + "/my_text";

            // set coordinate systems to project into

            List<string> availableSystems = client.GetCoordinatesystemList();

            List<string> selectedCoordinateSystems = new List<string>();
            selectedCoordinateSystems.Add(projector + "_FCW");   // default coordinate system of projector (factory calibration wall)
            selectedCoordinateSystems.Add("MyCoordinateSystem"); // you can also add a custom coordinate system

            polyline.CoordinateSystemList = selectedCoordinateSystems;
            circle.CoordinateSystemList = selectedCoordinateSystems;
            arc.CoordinateSystemList = selectedCoordinateSystems;
            text.CoordinateSystemList = selectedCoordinateSystems;

            // transfer and project elements

            client.SetPolyLine(polyline);
            client.SetCircleSegment(circle);
            client.SetCircleSegment(circle);
            client.SetTextElement(text);

            client.updateProjection();
            Thread.Sleep(5000);

            // turn off polyline

            polyline.Activated = false;
            client.SetPolyLine(polyline);

            client.updateProjection();
            Thread.Sleep(5000);

            // clean-up

            client.stopProjection();
            client.RemoveGeoTreeElem(projectionGroup);
            client.DeactivateProjector(projector);
            client.Disconnect();
        } else {
            Console.WriteLine("No projector found.");
        }
    }
}
