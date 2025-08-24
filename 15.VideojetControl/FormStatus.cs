using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _15.VideojetControl
{
    public partial class FormStatus : Form
    {
        public FormStatus(Form1 form1)
        {
            InitializeComponent();
            this.form1 = form1;
        }

        private Form1 form1;
        public bool[] Connected = new bool[9];
        public int[] Status = new int[9];

        private void FormStatus_Load(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            string dateStr = now.ToString("dddd dd/MM/yyyy", new CultureInfo("en-US"));
            lb_Day.Text = dateStr;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            string currentTime = DateTime.Now.ToString("HH:mm:ss");
            lb_time.Text = currentTime;
        }

        private async void bt_reconnect_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Reconnecting to VideoJet devices...");

            for (int loop = 0; loop < form1.FormSetting.settingIPs.Count; loop++)
            {
                string ip = form1.FormSetting.settingIPs[loop].IP;

                if (string.IsNullOrEmpty(ip))
                {
                    continue;
                }

                int port = Convert.ToInt32(form1.FormSetting.settingIPs[loop].Port);

                using (var client = new VideoJetClient(ip, port, form1))
                {
                    Control bt_connect = Form1.FindControlRecursive(this, $"bt_connect{loop + 1}");
                    if (await client.ConnectAsync(2000))
                    {
                        Console.WriteLine($"Connected to VideoJet device at {ip}:{port}");
                        bt_connect.BackColor = Color.Green;
                        Connected[loop] = true;
                    }
                    else
                    {
                        Console.WriteLine($"Failed to connect to VideoJet device at {ip}:{port}");
                        bt_connect.BackColor = Color.Red;
                        Connected[loop] = false;
                    }
                }
            }

            int index = Array.FindIndex(Connected, x => x);
            if (index >= 0)
            {
                Console.WriteLine("Reconnection process completed.");
                bt_getStatus.Enabled = true;
                form1.tabControlJob.Enabled = true;
                form1.pn_state2.Enabled = true;
            }
            else
            {
                Console.WriteLine("No devices connected after reconnection attempt.");
                bt_getStatus.Enabled = false;
                form1.tabControlJob.Enabled = false;
                form1.pn_state2.Enabled = false;
            }
        }

        private async void bt_getStatus_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Getting status from VideoJet devices...");

            for (int loop = 0; loop < form1.FormSetting.settingIPs.Count; loop++)
            {
                if (!Connected[loop])
                {
                    continue;
                }

                string ip = form1.FormSetting.settingIPs[loop].IP;
                int port = Convert.ToInt32(form1.FormSetting.settingIPs[loop].Port);

                using (var client = new VideoJetClient(ip, port, form1))
                {
                    Control bt_connect = Form1.FindControlRecursive(this, $"bt_connect{loop + 1}");
                    Control bt_status = Form1.FindControlRecursive(this, $"bt_status{loop + 1}");
                    if (await client.ConnectAsync(2000))
                    {
                        Console.WriteLine($"Connected to VideoJet device at {ip}:{port}");
                        bt_connect.BackColor = Color.Green;
                        Connected[loop] = true;

                        var state = await client.GetStateAsync();
                        Console.WriteLine($"State={state.state}, Error={state.error}, Job={state.job}");

                        Status[loop] = state.state;
                        switch (state.state)
                        {
                            case 0:
                                bt_status.BackColor = Color.Red;
                                break;
                            case 1:
                                bt_status.BackColor = Color.Aqua;
                                break;
                            case 2:
                                bt_status.BackColor = Color.Yellow;
                                break;
                            case 3:
                                bt_status.BackColor = Color.Green;
                                break;
                            case 4:
                                bt_status.BackColor = Color.Gray;
                                break;
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Failed to connect to VideoJet device at {ip}:{port}");
                        bt_connect.BackColor = Color.Red;
                        Connected[loop] = false;
                    }
                }
            }
        }
    }
}
