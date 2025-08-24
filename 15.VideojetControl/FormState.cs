using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _15.VideojetControl
{
    public partial class FormState : Form
    {
        public FormState(Form1 form1)
        {
            InitializeComponent();
            this.form1 = form1;
        }

        private Form1 form1;

        private void FormState_Load(object sender, EventArgs e)
        {

        }

        private async void bt_set_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Button clicked: " + (sender as Button).Name);
            int state = 0;
            int numberButton = 0;
            string nameBtn = (sender as Button).Name;

            if (nameBtn.Contains("bt_shutDown"))
            {
                state = 0;
                numberButton = Convert.ToInt32(nameBtn.Replace("bt_shutDown", ""));
            }
            if (nameBtn.Contains("bt_startUp"))
            {
                state = 1;
                numberButton = Convert.ToInt32(nameBtn.Replace("bt_startUp", ""));
            }
            if (nameBtn.Contains("bt_shuttingDown"))
            {
                state = 2;
                numberButton = Convert.ToInt32(nameBtn.Replace("bt_shuttingDown", ""));
            }
            if (nameBtn.Contains("bt_running"))
            {
                state = 3;
                numberButton = Convert.ToInt32(nameBtn.Replace("bt_running", ""));
            }
            if (nameBtn.Contains("bt_offline"))
            {
                state = 4;
                numberButton = Convert.ToInt32(nameBtn.Replace("bt_offline", ""));
            }

            if (!form1.FormStatus.Connected[numberButton - 1])
            {
                Console.WriteLine($"VideoJet device {numberButton} is not connected.");
                lb_result.Text = $"VideoJet device {numberButton} is not connected.\n";
                return;
            }

            string ip = form1.FormSetting.settingIPs[numberButton - 1].IP;
            int port = Convert.ToInt32(form1.FormSetting.settingIPs[numberButton - 1].Port);

            using (var client = new VideoJetClient(ip, port, form1))
            {
                Control bt_connect = Form1.FindControlRecursive(form1.FormStatus, $"bt_connect{numberButton}");
                if (await client.ConnectAsync(2000))
                {
                    Console.WriteLine($"Connected to VideoJet device at {ip}:{port}");
                    bt_connect.BackColor = Color.Green;
                    form1.FormStatus.Connected[numberButton - 1] = true;

                    Console.WriteLine($"Setting state {state} for VideoJet device {numberButton} at {ip}:{port}");
                    if (await client.SetStateAsync(state))
                    {
                        Console.WriteLine($"State {state} set successfully for VideoJet device {numberButton}");
                        lb_result.Text = $"State {state} set successfully for VideoJet device {numberButton}\n";
                        lb_result.ForeColor = Color.Green;
                    }
                    else
                    {
                        Console.WriteLine($"Failed to set state {state} for VideoJet device {numberButton}");
                        lb_result.Text = $"Failed to set state {state} for VideoJet device {numberButton}\n";
                        lb_result.ForeColor = Color.Red;
                    }
                }
                else
                {
                    Console.WriteLine($"Failed to connect to VideoJet device at {ip}:{port}");
                    bt_connect.BackColor = Color.Red;
                    form1.FormStatus.Connected[numberButton - 1] = false;
                }
            }
        }

    }
}
