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
    public partial class FormTemplate : Form
    {
        public FormTemplate(Form1 form1)
        {
            InitializeComponent();
            this.form1 = form1;
        }

        private Form1 form1;
        private bool[] selectSend = new bool[9];

        private void FormJob_Load(object sender, EventArgs e)
        {
            cbb_job.SelectedIndex = 0;
        }

        private void bt_selectDevice_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Device selection button clicked.");
            string nameBtn = (sender as Button).Name;
            int numberButton = Convert.ToInt32(nameBtn.Replace("bt_device", ""));

            Console.WriteLine($"Toggling device {numberButton} selection.");
            Control bt_device = Form1.FindControlRecursive(this, $"bt_device{numberButton}");
            if (bt_device.BackColor == Color.White)
            {
                if (!form1.FormStatus.Connected[numberButton - 1])
                {
                    Console.WriteLine($"VideoJet device {numberButton} is not connected.");
                    lb_result.Text = $"VideoJet device {numberButton} is not connected.";
                    lb_result.ForeColor = Color.Red;
                    return;
                }

                Console.WriteLine($"Selecting device {numberButton}.");
                lb_result.Text = $"Device {numberButton} selected.";
                lb_result.ForeColor = Color.Green;
                selectSend[numberButton - 1] = true;
                bt_device.BackColor = Color.Green;
            }
            else
            {
                Console.WriteLine($"Deselecting device {numberButton}.");
                lb_result.Text = $"Device {numberButton} deselected.";
                lb_result.ForeColor = Color.Red;
                selectSend[numberButton - 1] = false;
                bt_device.BackColor = Color.White;
            }
        }

        private async void bt_send_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Send button clicked.");
            if (!selectSend.Any(x => x))
            {
                Console.WriteLine("No devices selected for sending data.");
                MessageBox.Show("No devices selected for sending data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(cbb_job.Text))
            {
                Console.WriteLine("Please select a job first.");
                MessageBox.Show("Please select a job first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(tb_data1.Text))
            {
                MessageBox.Show("Please enter field DD", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine("Field 1 data is empty.");
                return;
            }
            if (string.IsNullOrEmpty(cbb_mon.Text))
            {
                MessageBox.Show("Please select a field MON", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine("Field MON is not selected.");
                return;
            }
            if (string.IsNullOrEmpty(tb_data3.Text))
            {
                MessageBox.Show("Please select a field YEAR", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine("Field YEAR is not selected.");
                return;
            }
            int day = Convert.ToInt32(tb_data1.Text);
            if (day < 1 || day > 30)
            {
                MessageBox.Show("Please enter a value between 01 - 30");
            }

            Dictionary<string, string> fields = new Dictionary<string, string>();
            fields.Add(tb_field1.Text, day.ToString("00"));
            fields.Add(tb_field2.Text, cbb_mon.Text);
            fields.Add(tb_field3.Text, tb_data3.Text);

            Console.WriteLine("Preparing to send data to selected VideoJet devices.");
            for (int loop = 0; loop < selectSend.Count(); loop++)
            {
                if (!selectSend[loop])
                {
                    Console.WriteLine($"Device {loop + 1} not selected for sending data.");
                    return;
                }

                string ip = form1.FormSetting.settingIPs[loop].IP;
                int port = Convert.ToInt32(form1.FormSetting.settingIPs[loop].Port);

                using (var client = new VideoJetClient(ip, port, form1))
                {
                    Control bt_connect = Form1.FindControlRecursive(form1.FormStatus, $"bt_connect{loop + 1}");
                    if (await client.ConnectAsync(2000))
                    {
                        Console.WriteLine($"Connected to VideoJet device at {ip}:{port}");
                        bt_connect.BackColor = Color.Green;
                        form1.FormStatus.Connected[loop] = true;

                        Console.WriteLine($"Sending job {cbb_job.Text} to VideoJet device at {ip}:{port}");
                        if (await client.SelectJobAssignAsync(cbb_job.Text, fields))
                        {
                            Console.WriteLine($"Job {cbb_job.Text} sent successfully to VideoJet device {loop + 1} at {ip}:{port}");
                            lb_result.Text = $"Job {cbb_job.Text} sent successfully to VideoJet device {loop + 1} at {ip}:{port}";
                            lb_result.ForeColor = Color.Green;
                        }
                        else
                        {
                            Console.WriteLine($"Failed to send job {cbb_job.Text} to VideoJet device {loop + 1} at {ip}:{port}");
                            lb_result.Text = $"Failed to send job {cbb_job.Text} to VideoJet device {loop + 1} at {ip}:{port}";
                            lb_result.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Failed to connect to VideoJet device at {ip}:{port}");
                        bt_connect.BackColor = Color.Red;
                        form1.FormStatus.Connected[loop] = false;
                    }
                }
            }
        }

        private void tb_data1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
