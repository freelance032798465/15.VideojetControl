using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TestVideoJetClient
{
    public class VideoJetClient : IDisposable
    {
        private readonly string _ip;
        private readonly int _port;
        private TcpClient _tcpClient;
        private NetworkStream _stream;

        public bool IsConnected => _tcpClient?.Connected ?? false;

        public VideoJetClient(string ip, int port)
        {
            _ip = ip;
            _port = port;
        }

        public async Task<bool> ConnectAsync()
        {
            try
            {
                _tcpClient = new TcpClient();
                await _tcpClient.ConnectAsync(_ip, _port);
                _stream = _tcpClient.GetStream();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public async Task<bool> ConnectAsync(int timeoutMs = 5000)
        {
            try
            {
                _tcpClient = new TcpClient();
                var connectTask = _tcpClient.ConnectAsync(_ip, _port);
                if (await Task.WhenAny(connectTask, Task.Delay(timeoutMs)) == connectTask)
                {
                    _stream = _tcpClient.GetStream();
                    return true;
                }
                else
                {
                    _tcpClient.Close();
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }


        public void Disconnect()
        {
            _stream?.Close();
            _tcpClient?.Close();
        }

        private async Task<string> SendCommandAsync(string command)
        {
            Console.WriteLine($"Sending command to {_ip}:{_port}");
            Console.WriteLine($">>{command}<CR>");

            if (!IsConnected)
            {
                Console.WriteLine("Not connected to VideoJet server.");
                throw new InvalidOperationException("Not connected");
            }

            byte[] buffer = Encoding.ASCII.GetBytes(command + "\r");
            await _stream.WriteAsync(buffer, 0, buffer.Length);

            var readBuffer = new byte[4096];
            int bytesRead = await _stream.ReadAsync(readBuffer, 0, readBuffer.Length);

            string response = Encoding.ASCII.GetString(readBuffer, 0, bytesRead).Trim();
            Console.WriteLine($"<<{response}<CR>");
            return response;
        }

        // -----------------------------
        // High-Level Commands
        // -----------------------------

        // Select Job (SEL / SLA / SLI)
        public async Task<string> SelectJobAsync(string jobName, params string[] data)
        {
            string cmd = $"SEL|{jobName}";
            if (data != null && data.Length > 0)
                cmd += "|" + string.Join("|", data);

            return await SendCommandAsync(cmd);
        }

        public async Task<string> SelectJobAssignAsync(string jobName, Dictionary<string, string> fields)
        {
            string cmd = $"SLA|{jobName}";
            if (fields != null)
            {
                foreach (var kv in fields)
                    cmd += $"|{kv.Key}={kv.Value}";
            }
            return await SendCommandAsync(cmd);
        }

        public async Task<string> SelectJobWithAllocationAsync(string jobName, int allocation, Dictionary<string, string> fields = null)
        {
            string cmd = $"SLI|{jobName}|{allocation}";
            if (fields != null)
            {
                foreach (var kv in fields)
                    cmd += $"|{kv.Key}={kv.Value}";
            }
            return await SendCommandAsync(cmd);
        }

        // Print once
        public async Task<string> PrintAsync()
        {
            return await SendCommandAsync("PRN");
        }

        // Get State (GST)
        public async Task<(int state, int error, string job, int batch, int total)> GetStateAsync()
        {
            string resp = await SendCommandAsync("GST");
            // Example: STS|3|0|DefaultJob|4345|8253
            if (resp.StartsWith("STS|"))
            {
                var parts = resp.Split('|');
                return (
                    int.Parse(parts[1]),
                    int.Parse(parts[2]),
                    parts[3],
                    int.Parse(parts[4]),
                    int.Parse(parts[5])
                );
            }
            Console.WriteLine("Invalid GST response: " + resp);
            throw new Exception("Invalid GST response: " + resp);
        }

        // Set State (SST)
        public async Task<string> SetStateAsync(int desiredState)
        {
            return await SendCommandAsync($"SST|{desiredState}");
        }

        //Get Faults (GFT)
        public async Task<string> GetFaultsAsync()
        {
            return await SendCommandAsync("GFT");
        }

        // Get Warnings (GWN)
        public async Task<string> GetWarningsAsync()
        {
            return await SendCommandAsync("GWN");
        }

        // Get Job List (GJL)
        public async Task<List<string>> GetJobListAsync()
        {
            string resp = await SendCommandAsync("GJL");
            // Example: JBL|3|ApplesJob|OrangesJob|BananasJob
            var parts = resp.Split('|');
            var jobs = new List<string>();
            if (parts.Length > 2)
            {
                for (int i = 2; i < parts.Length; i++)
                    jobs.Add(parts[i]);
            }
            return jobs;
        }

        // Get Job Fields (GJF)
        public async Task<List<string>> GetJobFieldsAsync(string jobName)
        {
            string resp = await SendCommandAsync($"GJF|{jobName}");
            // Example: JFL|2|Field00|PriceField01
            var parts = resp.Split('|');
            var fields = new List<string>();
            if (parts.Length > 2)
            {
                for (int i = 2; i < parts.Length; i++)
                    fields.Add(parts[i]);
            }
            return fields;
        }

        // Get Current Job Data (GJD)
        public async Task<Dictionary<string, string>> GetCurrentJobDataAsync()
        {
            string resp = await SendCommandAsync("GJD");
            // Example: JDL|2|Field00=Apples|PriceField01=$2.00
            var parts = resp.Split('|');
            var dict = new Dictionary<string, string>();
            if (parts.Length > 2)
            {
                for (int i = 2; i < parts.Length; i++)
                {
                    if (parts[i].Contains("="))
                    {
                        var kv = parts[i].Split('=');
                        dict[kv[0]] = kv[1];
                    }
                }
            }
            return dict;
        }

        // Get Time and Date (GTD)
        public async Task<DateTime?> GetTimeDateAsync()
        {
            string resp = await SendCommandAsync("GTD");
            // Example: TAD|09/05/2011 10:00:00
            if (resp.StartsWith("TAD|"))
            {
                string dt = resp.Substring(4);
                if (DateTime.TryParse(dt, out DateTime parsed))
                    return parsed;
            }
            return null;
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}
