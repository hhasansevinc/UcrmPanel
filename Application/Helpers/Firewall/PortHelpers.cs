using System.Net.Sockets;
using System.Net;
using NetFwTypeLib;

namespace Application.Helpers.Firewall
{
    public static class PortHelpers
    {
        public static bool IsPortAvailable(int port)
        {
            try
            {
                TcpListener listener = new TcpListener(IPAddress.Loopback, port);
                listener.Start();
                listener.Stop();
                return true; // Başarılı -> Port boşta
            }
            catch (SocketException)
            {
                return false; // Dinleme başarısız -> Port dolu
            }
        }

        public static bool AddFirewallRule(int port, string ruleName)
        {
            try
            {
                INetFwRule rule = (INetFwRule)Activator.CreateInstance(
               Type.GetTypeFromProgID("HNetCfg.FwRule"));

                rule.Name = ruleName;
                rule.Description = $"Açılan port: {port}";
                rule.Protocol = (int)NET_FW_IP_PROTOCOL_.NET_FW_IP_PROTOCOL_TCP;
                rule.LocalPorts = port.ToString();
                rule.Direction = NET_FW_RULE_DIRECTION_.NET_FW_RULE_DIR_IN;
                rule.Action = NET_FW_ACTION_.NET_FW_ACTION_ALLOW;
                rule.Enabled = true;

                INetFwPolicy2 policy = (INetFwPolicy2)Activator.CreateInstance(
                    Type.GetTypeFromProgID("HNetCfg.FwPolicy2"));

                policy.Rules.Add(rule);
                return true;
            }
            catch (Exception)
            {
                return false;   
            }
        }

    }
}
