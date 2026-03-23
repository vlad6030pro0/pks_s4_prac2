using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prac2.Models
{
    public class URLInfo
    {
        public string FullURL { get; set; }
        public string Schema { get; set; }
        public string Host { get; set; }
        public string Port { get; set; }
        public string Path { get; set; }
        public string Params { get; set; }
        public string Fragment { get; set; }
    }
}
