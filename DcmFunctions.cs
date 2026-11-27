using EvilDICOM.Core.Helpers;
using EvilDICOM.Network;
using EvilDICOM.Network.Enums;
using EvilDICOM.Network.DIMSE.IOD;
using EvilDICOM.Network.DIMSE;
using EvilDICOM.Network.SCUOps;
using System.IO;
using System.Linq;
using System;
using EvilDICOM.Core;
using System.Security.Cryptography;

namespace FetchToAlignRT
{
    internal class DcmFunctions
    {
        private Entity daemon;
        private Entity alignRT;
        private DICOMSCU client;
        private CFinder finder;
        private int _dcmCounter;

        public DcmFunctions()
        {
            Initialize();
            _dcmCounter = 0;
        }
        private void Initialize()
        {
            //Store the details of the client (Ae Title, port) -> IP address is determined by CreateLocal() method
            var local = Entity.CreateLocal("AnonyDicomScript", 104);

            //Store the details of the Varian DICOM daemon (Ae Title, IP, port)
            daemon = new Entity("DB_Service", "10.30.53.209", 55404);
            //Store the details of the alignRT entity (Ae Title, IP, port)
            alignRT = new Entity("AlignRT", "10.100.2.11", 105);
            //Set up a client (DICOM SCU = Service Class User)
            client = new DICOMSCU(local);

            //Set up a receiver to catch the files as they come in

            client.ConnectionTimeout = 600_000; // in ms
            client.IdleTimeout = 600_000; // in ms

            //Build a finder class to help with C-FIND operations
            finder = client.GetCFinder(daemon);
            
        }
        public void QueryAndRetrieveDcms(string PatientID, string SOPUID)
        {
            var studies = finder.FindStudies(PatientID);
            var series = finder.FindSeries(studies);

            var dcm = series.SelectMany(ser => finder.FindImages(ser)).FirstOrDefault(s => s.SOPInstanceUID.Equals(SOPUID)); //selects the DICOM based on SOP UID

            Logger.Info($"{dcm.SOPInstanceUID}");
            SendingDICOM(dcm);
        }
        private void SendingDICOM(CFindInstanceIOD DICOM) //Sends 1 DICOM file at a time
        {
            _dcmCounter++;
            var mover = client.GetCMover(daemon); //Creates a CMOVER with the daemon

            Logger.Info($"Trying to send DICOM fil: {_dcmCounter}, ID: {DICOM.SOPInstanceUID} from {alignRT.AeTitle}, {alignRT.IpAddress} : {alignRT.Port}");

            ushort msgId = 1;
            CMoveResponse response = mover.SendCMove(DICOM, alignRT.AeTitle, ref msgId); //Sends request to daemon to send DICOM files to alignRT

            Logger.Info(((Status)response.Status).ToString()); //status of sent request
        }
    }
}
