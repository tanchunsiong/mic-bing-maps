using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            WebApplication1.Orion.LocationResult locationResult = new WebApplication1.Orion.LocationResult();
            WebApplication1.Orion.LocationInferenceServiceV21Client client = new WebApplication1.Orion.LocationInferenceServiceV21Client();
            Orion.RequestHeader rh = new Orion.RequestHeader();
            Orion.TileParameters tp = new Orion.TileParameters();
            Orion.BeaconFingerprint bf = new Orion.BeaconFingerprint();
            bf.Detections = new Orion.Detection[1];
          
          
          

            Orion.WifiDetection wifiDetector = new WebApplication1.Orion.WifiDetection();
          
            Orion.wifi7 wifi7 = new WebApplication1.Orion.wifi7();
          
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
