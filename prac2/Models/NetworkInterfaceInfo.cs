using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prac2.Models
{
    public class NetworkInterfaceInfo
    {
        public string Name { get; set; }
        public string IPAddress { get; set; }
        public string Mask { get; set; }
        public string MacAddress { get; set; }
        public string ConnectionState { get; set; }
        public string ConnectionSpeed { get; set; }
        public string InterfaceType { get; set; }
    }
}
