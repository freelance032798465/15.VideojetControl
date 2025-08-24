using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace _15.VideojetControl
{
    public partial class FormJob : Form
    {
        public FormJob(Form1 form1)
        {
            InitializeComponent();
            this.form1 = form1;
        }

        private Form1 form1;
        private bool[] selectSend = new bool[9];
        private Dictionary<string, string> FieldList = new Dictionary<string, string>();

        private void FormJob_Load(object sender, EventArgs e)
        {

        }

        private async void bt_getJob_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbb_ip.Text))
            {
                Console.WriteLine("Please select an IP address first.");
                lb_result.Text = "Please select an IP address first.";
                lb_result.ForeColor = Color.Red;
                return;
            }

            int indexDevice = Convert.ToInt32(cbb_ip.Text.Split(':')[0]) - 1;
            string ip = form1.FormSetting.settingIPs[indexDevice].IP;
            int port = Convert.ToInt32(form1.FormSetting.settingIPs[indexDevice].Port);

            using (var client = new VideoJetClient(ip, port, form1))
            {
                Control bt_connect = Form1.FindControlRecursive(form1.FormStatus, $"bt_connect{indexDevice + 1}");
                if (await client.ConnectAsync(2000))
                {
                    Console.WriteLine($"Connected to VideoJet device at {ip}:{port}");
                    bt_connect.BackColor = Color.Green;
                    form1.FormStatus.Connected[indexDevice] = true;

                    Console.WriteLine($"Fetching job list from VideoJet device at {ip}:{port}");
                    List<string> jobList = await client.GetJobListAsync();

                    cbb_job.Items.Clear();
                    foreach (var job in jobList)
                    {
                        cbb_job.Items.Add(job);
                        Console.WriteLine($"Job: {job}");
                    }

                    if (cbb_job.Items.Count != 0)
                    {
                        Console.WriteLine("Job list fetched successfully.");
                        lb_result.Text = "Job list fetched successfully.";
                        lb_result.ForeColor = Color.Green;
                    }
                    else
                    {
                        Console.WriteLine("No jobs found on the VideoJet device.");
                        lb_result.Text = "No jobs found on the VideoJet device.";
                        lb_result.ForeColor = Color.Red;
                    }
                }
                else
                {
                    Console.WriteLine($"Failed to connect to VideoJet device at {ip}:{port}");
                    bt_connect.BackColor = Color.Red;
                    form1.FormStatus.Connected[indexDevice] = false;
                }
            }
        }

        private async void cbb_job_SelectedIndexChanged(object sender, EventArgs e)
        {
            Console.WriteLine("Job selection changed.");
            if (string.IsNullOrEmpty(cbb_ip.Text))
            {
                Console.WriteLine("Please select an IP address first.");
                lb_result.Text = "Please select an IP address first.";
                lb_result.ForeColor = Color.Red;
                return;
            }

            int indexDevice = Convert.ToInt32(cbb_ip.Text.Split(':')[0]) - 1;
            string ip = form1.FormSetting.settingIPs[indexDevice].IP;
            int port = Convert.ToInt32(form1.FormSetting.settingIPs[indexDevice].Port);

            using (var client = new VideoJetClient(ip, port, form1))
            {
                Control bt_connect = Form1.FindControlRecursive(form1.FormStatus, $"bt_connect{indexDevice + 1}");
                if (await client.ConnectAsync(2000))
                {
                    Console.WriteLine($"Connected to VideoJet device at {ip}:{port}");
                    bt_connect.BackColor = Color.Green;
                    form1.FormStatus.Connected[indexDevice] = true;

                    Console.WriteLine($"Selecting job {cbb_job.Text} on VideoJet device at {ip}:{port}");
                    if (await client.SelectJobAsync(cbb_job.Text))
                    {
                        Console.WriteLine($"Job {cbb_job.Text} selected successfully.");
                        var fieldData = await client.GetCurrentJobDataAsync();
                        if (fieldData != null)
                        {
                            Console.WriteLine("Job data fetched successfully.");
                            lb_result.Text = "Job data fetched successfully.";
                            lb_result.ForeColor = Color.Green;

                            if (fieldData.Count > 8)
                            {
                                Console.WriteLine("Too many fields in job data. Maximum is 8.");
                                lb_result.Text = "Too many fields in job data. Maximum is 8.";
                                lb_result.ForeColor = Color.Red;
                                return;
                            }

                            // Clear previous field data
                            FieldList.Clear();
                            for (int loop = 1; loop <= fieldData.Count; loop++)
                            {
                                Control tb_field = Form1.FindControlRecursive(this, $"tb_field{loop}");
                                Control tb_data = Form1.FindControlRecursive(this, $"tb_data{loop}");

                                tb_field.Text = fieldData.Keys.ElementAt(loop - 1);
                                tb_data.Text = fieldData.Values.ElementAt(loop - 1);

                                FieldList.Add(tb_field.Text, tb_data.Text);
                            }
                        }
                        else
                        {
                            Console.WriteLine("Failed to fetch job data.");
                            lb_result.Text = "Failed to fetch job data.";
                            lb_result.ForeColor = Color.Red;
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"Failed to connect to VideoJet device at {ip}:{port}");
                    bt_connect.BackColor = Color.Red;
                    form1.FormStatus.Connected[indexDevice] = false;
                }
            }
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
                        if (await client.SelectJobAssignAsync(cbb_job.Text, FieldList))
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
    }
}
