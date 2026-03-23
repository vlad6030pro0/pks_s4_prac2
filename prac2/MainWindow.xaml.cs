using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using prac2.Models;

namespace prac2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<NetworkInterfaceInfo> networkInterfaces;
        private List<URLInfo> urlInfos;
        public MainWindow()
        {
            InitializeComponent();

            networkInterfaces = new List<NetworkInterfaceInfo>();
            urlInfos = new List<URLInfo>();

            InterfacesListBox.ItemsSource = networkInterfaces;
            URLAnalyzeHistory.ItemsSource = urlInfos;

            UpdateNetworkInterfacesList();

        }

        private void UpdateNetworkInterfacesList()
        {
            networkInterfaces.Clear();

            foreach(var nI in NetworkInterface.GetAllNetworkInterfaces())
            {
                var ipAddressInfo = nI.GetIPProperties().UnicastAddresses.FirstOrDefault();
                var nII = new NetworkInterfaceInfo()
                {
                    Name = nI.Name,
                    MacAddress = (nI.GetPhysicalAddress()).ToString(),
                    ConnectionState = nI.OperationalStatus.ToString(),
                    ConnectionSpeed = nI.Speed.ToString(),
                    InterfaceType = nI.NetworkInterfaceType.ToString(),
                    IPAddress = ipAddressInfo.Address.ToString(),
                    Mask = ipAddressInfo.IPv4Mask.ToString()
                };

                networkInterfaces.Add(nII);
            }
        }

        private void InterfacesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = (NetworkInterfaceInfo)InterfacesListBox.SelectedItem;

            IpAddressText.Text = selected.IPAddress;
            MacAddressText.Text = selected.MacAddress;
            MaskText.Text = selected.Mask;
            ConnectionStateText.Text = selected.ConnectionState; 
            ConnectionSpeedText.Text = selected.ConnectionSpeed;
            InterfaceTypeText.Text = selected.InterfaceType;
        }

        private void AnalyzeButton_Click(object sender, RoutedEventArgs e)
        {
            string inputUrl = URLInput.Text;
            if (inputUrl == "" || inputUrl == null) return;

            try
            {
                Uri uri = new Uri(inputUrl);

                URLInfo urlInfo = new URLInfo()
                {
                    FullURL = inputUrl,
                    Schema = uri.Scheme,
                    Host = uri.Host,
                    Port = uri.Port.ToString(),
                    Path = uri.AbsolutePath,
                    Params = uri.Query,
                    Fragment = uri.Fragment
                };

                SchemeText.Text = urlInfo.Schema;
                HostText.Text = urlInfo.Host;
                PortText.Text = urlInfo.Port.ToString();
                PathText.Text = urlInfo.Path;
                ParamsText.Text = urlInfo.Params;
                FragmentText.Text = urlInfo.Fragment;

                urlInfos.Add(urlInfo);
            }catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private async void HostAvailability_Click(object sender, RoutedEventArgs e)
        {
            if(Host.Text != "" || Host.Text != null)
            {
                bool response = false;
                long pingNum = 0;
                Ping ping = new Ping();
                try
                {
                    PingReply reply = await ping.SendPingAsync(Host.Text, 5);
                    if (reply.Status == IPStatus.Success)
                    {
                        response = true;
                        pingNum = reply.RoundtripTime;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

                if (response == true)
                {

                    HostAvailabilityText.Text = $"Доступен!({pingNum}мс)";
                }
                else
                {
                    HostAvailabilityText.Text = "Недоступен!";
                }
            }
        }

        private void DNSInfo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                IPHostEntry dnsInfo = Dns.GetHostEntry(DNSInfoHost.Text);
                string response = dnsInfo.HostName + "\n";
                foreach (var address in dnsInfo.AddressList)
                {
                    response += address.ToString() + "\n";
                }
                DNSINFOText.Text = response;
            } catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                DNSINFOText.Text = "Упсс... Что-то пошло не так!";
            }
        }

        private void IPAddressType_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                IPAddress ip;
                IPAddress.TryParse(IPAddressText.Text, out ip);

                if (ip == null)
                {
                    IPAddressType.Text = "Неизвестно";
                    return;
                }

                if (IPAddress.IsLoopback(ip))
                {
                    IPAddressType.Text = "Loopback";
                }
                else
                {
                    byte[] bytes = ip.GetAddressBytes();

                    if (bytes[0] == 10 || bytes[0] == 172 || bytes[0] == 192 || bytes[0] == 169)
                    {
                        IPAddressType.Text = "Локальный";
                    }
                    else
                    {
                        IPAddressType.Text = "Публичный";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}