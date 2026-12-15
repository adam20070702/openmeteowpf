using System;
using System.Collections.Generic;
using System.Text;

namespace openmeteowpf.Model
{
    public class Vizhozam
    {
        public VizhozamNapi daily { get; set; }
    }
    public class VizhozamNapi
    {
        public List<string> time { get; set; }
        public List<double?> river_discharge { get; set; }
    }
}
