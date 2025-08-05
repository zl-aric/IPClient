using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IPClient
{
    public class OutRule
    {
        public OutRule(string tag, IpItem ip)
        {
            this.tag = tag;
            this.settings = new OutSetting(ip);
        }

        public string tag { get; set; }

        public string protocol { get; set; } = "socks";

        public OutSetting settings { get; set; }
    }

    public class OutSetting
    {
        public OutSetting(IpItem ip)
        {
            this.servers = [new OutServer(ip)];
        }


        public List<OutServer> servers { get; set; }
    }

    public class OutServer
    {
        public OutServer(IpItem ip)
        {
            this.address = ip.Address;
            this.port = ip.Port;
            this.users = [new OutServerUser(ip)];
        }

        public string address { get; set; }

        public int port { get; set; }

        public List<OutServerUser> users { get; set; }
    }

    public class OutServerUser
    {
        public OutServerUser(IpItem ip)
        {
            this.user = ip.UserName;
            this.pass = ip.Password;
        }

        public string user { get; set; }

        public string pass { get; set; }
    }
}
