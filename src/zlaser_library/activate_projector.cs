using System;
using System.Collections.Generic;
using ZLaser;
public static class ActivateProjectorExample {
    public static void run(string host, int ip) {
        Console.WriteLine("Example: Search and Activate Projector.");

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

            Console.WriteLine("Activate projector " + projector);
            client.ActivateProjector(projector);

            // do something with projector...

            Console.WriteLine("Deactivate projector " + projector);
            client.DeactivateProjector(projector);
        } else {
            Console.WriteLine("No projector found.");
        }

        client.Disconnect();
    }
}