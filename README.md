# MIC Bing Maps Projects

Two related mapping and location-based projects using Microsoft mapping technologies:

1. **mapTraffic**: Silverlight application using Bing Maps (Virtual Earth) API for interactive map visualization with custom overlays
2. **Scorer**: WiFi-based indoor positioning system using Microsoft Orion LocationInferenceService

## mapTraffic - Bing Maps Traffic Visualization

### Features
- Bing Maps (Virtual Earth) Silverlight control integration
- Custom pushpin overlays on map
- Interactive map navigation (pan, zoom)
- Location-based marker positioning (Singapore coordinates)
- Image-based map annotations
- Opacity and scaling controls for overlays

### Tech Stack
- **Platform**: Silverlight 3/4
- **API**: Microsoft Virtual Earth MapControl
- **Language**: C#, XAML
- **Hosting**: ASP.NET web application

### Coordinates
Default location: Singapore (Latitude: 1.3, Longitude: 103.383)

---

## Scorer - WiFi Indoor Positioning

### Features
- WiFi BSSID-based location inference
- Microsoft Orion LocationInferenceService V2.1 integration
- Beacon fingerprinting for indoor positioning
- Radial uncertainty calculation
- SOAP web service client

### Tech Stack
- **Platform**: ASP.NET Web Forms
- **Service**: Microsoft Orion LocationInferenceService
- **Language**: C#
- **Protocol**: SOAP/WSDL

### How It Works
1. Detects WiFi access point BSSID (MAC address)
2. Sends beacon fingerprint to Orion service
3. Service triangulates location based on known WiFi AP positions
4. Returns geographic coordinates with radial uncertainty

### Example Usage
```csharp
WifiIdentifier wifiID = new WifiIdentifier();
wifiID.BssId = "00-0B-86-60-A7-80";
wifiID.ssid = "00-0B-86-60-A7-80";

Result result = client.GetLocationUsingFingerprint(rh, tp, bf);
double uncertainty = result.LocationResult.RadialUncertainty;
```

---

## Installation

### mapTraffic Setup
1. Install Silverlight SDK 3 or 4
2. Install Bing Maps Silverlight Control SDK
3. Open `mapTraffic.sln` in Visual Studio
4. Restore NuGet packages
5. Set `mapTraffic.Web` as startup project
6. Press F5 to run in browser

### Scorer Setup
1. Open `Scorer.sln` in Visual Studio
2. Add web service reference to Microsoft Orion service (if not present)
3. Build and deploy to IIS or run with Visual Studio Development Server

## API Keys

**mapTraffic**: Requires Bing Maps API key. Add to configuration:
```xml
<appSettings>
  <add key="BingMapsKey" value="YOUR_BING_MAPS_KEY" />
</appSettings>
```

**Scorer**: Microsoft Orion service may require authentication credentials.

## Technologies

### Bing Maps (Virtual Earth)
- MapControl for Silverlight
- MapLayer for custom overlays
- Location objects for coordinates
- PositionMethod for marker alignment

### Microsoft Orion
- WiFi fingerprinting database
- Indoor positioning algorithms
- Location inference from wireless signals
- SOAP-based web service

## Use Cases

**mapTraffic**:
- Traffic condition visualization
- Custom point-of-interest mapping
- Route overlay display
- Geographic data annotation

**Scorer**:
- Indoor navigation systems
- Asset tracking in buildings
- Location-based services without GPS
- Retail customer positioning

## License

MIT License

## Links

- Blog post: [Bing Maps and WiFi Indoor Positioning with Microsoft Technologies](https://www.tanchunsiong.com/2010/03/bing-maps-and-wifi-indoor-positioning-with-microsoft-technologies/)
- GitHub: [github.com/tanchunsiong](https://github.com/tanchunsiong)
- LinkedIn: [linkedin.com/in/tanchunsiong](https://linkedin.com/in/tanchunsiong)
- X: [x.com/tanchunsiong](https://x.com/tanchunsiong)

**Project Created:** 2009-2010 (Silverlight/Bing Maps era)
