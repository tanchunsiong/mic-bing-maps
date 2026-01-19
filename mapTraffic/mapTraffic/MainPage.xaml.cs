using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using Microsoft.VirtualEarth.MapControl;
using System.Windows.Media.Imaging;

namespace mapTraffic
{
    public partial class MainPage : UserControl
    {
        public MainPage()
        {
            InitializeComponent();
            // Create MapLayer 
            MapLayer myLayer = new MapLayer();

            // Create Image 
            Image image = new Image();
            // Set the Image Source 
            image.Source = new BitmapImage(new Uri("http://www2.kumc.edu/security/pci/pushpin.jpg", UriKind.Absolute));

            // Set Image Display Properties 
            image.Opacity = 0.8;
            image.Stretch = Stretch.Fill;
            image.Width = 30;
            image.Height = 30;
            // Create a Location object that defines where the "Shape" will be plotted 
            Location location = new Location() { Latitude = 1.3, Longitude = 103.383 };

            // Center the image around the location specified 
            PositionMethod position = PositionMethod.BottomCenter;
            
            // Add Image to the Layer 
            myLayer.AddChild(image, location, position);
       
            // Add Layer to the Map 
            VirtualEarthControl.AddChild(myLayer);
            
        }
    }
}
