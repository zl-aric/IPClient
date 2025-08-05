using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IPClient
{
    public class RouteRule
    {
        public RouteRule(string user, string inboundTag)
        {
            this.user = [user];
            this.inboundTag = [inboundTag];
            this.outboundTag = user;
        }

        public string type { get; set; } = "field";

        public List<string> user { get; set; }

        public List<string> inboundTag { get; set; }

        public string outboundTag { get; set; }
    }
}
