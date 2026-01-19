using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Scorer
{
    public partial class frmScorer : Form
    {
        public frmScorer()
        {
            InitializeComponent();
        }

        private void btnVerify_Click(object sender, EventArgs e)
        {

            Orion.LocationResult locationResult = new Orion.LocationResult();
            Orion.LocationInferenceServiceV21Client client = new Orion.LocationInferenceServiceV21Client();
            Orion.RequestHeader rh = new Orion.RequestHeader();
            Orion.TileParameters tp = new Orion.TileParameters();
            Orion.BeaconFingerprint bf = new Orion.BeaconFingerprint();
            bf.Detections = new Orion.Detection[1];

       


            Orion.WifiDetection wifiDetector = new Orion.WifiDetection();

            Orion.wifi7 wifi7 = new Orion.wifi7();
           
            Orion.WifiIdentifier wifiID = new Orion.WifiIdentifier();
            wifiID.BssId = "00-0B-86-60-A7-80";
            wifiID.ssid = "00-0B-86-60-A7-80";
            wifiDetector.WifiIdentifier = wifiID;
            bf.Detections[0] = wifiDetector;

            Orion.Result result = client.GetLocationUsingFingerprint(rh, tp, bf);
            result.LocationResult.RadialUncertainty.ToString();

            
        }
    }
}
