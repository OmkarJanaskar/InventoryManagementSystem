using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Core.Model
{
    public class WeatherResponse
    {
        public MainInfo Main { get; set; } = null!;
        public List<WeatherInfo> Weather { get; set; } = null!;
        public string Name { get; set; } = null!;
    }

    public class MainInfo
    {
        public decimal Temp { get; set; }
        public decimal Humidity { get; set; }
    }

    public class WeatherInfo
    {
        public string Description { get; set; } = null!;
    }
}
