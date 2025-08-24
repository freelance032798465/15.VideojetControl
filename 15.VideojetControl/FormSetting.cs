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
    public partial class FormSetting : Form
    {
        public FormSetting(Form1 _form1)
        {
            InitializeComponent();
            form1 = _form1;

            tb_ip.Add(tb_ip1);
            tb_ip.Add(tb_ip2);
            tb_ip.Add(tb_ip3);
            tb_ip.Add(tb_ip4);
            tb_ip.Add(tb_ip5);
            tb_ip.Add(tb_ip6);
            tb_ip.Add(tb_ip7);
            tb_ip.Add(tb_ip8);
            tb_ip.Add(tb_ip9);

            tb_port.Add(tb_port1);
            tb_port.Add(tb_port2);
            tb_port.Add(tb_port3);
            tb_port.Add(tb_port4);
            tb_port.Add(tb_port5);
            tb_port.Add(tb_port6);
            tb_port.Add(tb_port7);
            tb_port.Add(tb_port8);
            tb_port.Add(tb_port9);
        }

        private Form1 form1;
        public List<SettingIP> settingIPs = new List<SettingIP>();
        private ConfigManager cfgIP = new ConfigManager("config_ip.txt");
        private List<TextBox> tb_ip = new List<TextBox>();
        private List<TextBox> tb_port = new List<TextBox>();

        private void FormSetting_Load(object sender, EventArgs e)
        {
            
        }

        public void LoadConfig()
        {
            settingIPs.Clear();

            var machines = cfgIP.LoadConfig();
            Console.WriteLine("Current Config IP:");
            foreach (var m in machines)
            {
                Console.WriteLine(m);

                SettingIP settingIP = new SettingIP();
                settingIP.Device = m.Split(':')[0];
                if (!string.IsNullOrEmpty(m.Split(':')[1]))
                {
                    settingIP.IP = m.Split(':')[1];
                }
                if (!string.IsNullOrEmpty(m.Split(':')[2]))
                {
                    settingIP.Port = m.Split(':')[2];
                }

                settingIPs.Add(settingIP);
            }

            form1.FormJob1.cbb_ip.Items.Clear();
            for (int i = 0; i < settingIPs.Count; i++)
            {
                tb_ip[i].Text = settingIPs[i].IP;
                tb_port[i].Text = settingIPs[i].Port;

                //set combobox
                if (!string.IsNullOrEmpty(settingIPs[i].IP))
                {
                    form1.FormJob1.cbb_ip.Items.Add($"{settingIPs[i].Device}:{settingIPs[i].IP}:{settingIPs[i].Port}");
                    form1.FormJob2.cbb_ip.Items.Add($"{settingIPs[i].Device}:{settingIPs[i].IP}:{settingIPs[i].Port}");
                    form1.FormJob3.cbb_ip.Items.Add($"{settingIPs[i].Device}:{settingIPs[i].IP}:{settingIPs[i].Port}");
                    form1.FormJob4.cbb_ip.Items.Add($"{settingIPs[i].Device}:{settingIPs[i].IP}:{settingIPs[i].Port}");
                    form1.FormJob5.cbb_ip.Items.Add($"{settingIPs[i].Device}:{settingIPs[i].IP}:{settingIPs[i].Port}");
                    form1.FormJob6.cbb_ip.Items.Add($"{settingIPs[i].Device}:{settingIPs[i].IP}:{settingIPs[i].Port}");
                    form1.FormJob7.cbb_ip.Items.Add($"{settingIPs[i].Device}:{settingIPs[i].IP}:{settingIPs[i].Port}");
                    form1.FormJob8.cbb_ip.Items.Add($"{settingIPs[i].Device}:{settingIPs[i].IP}:{settingIPs[i].Port}");
                    form1.FormJob9.cbb_ip.Items.Add($"{settingIPs[i].Device}:{settingIPs[i].IP}:{settingIPs[i].Port}");
                }
            }
        }

        private void bt_save_Click(object sender, EventArgs e)
        {
            List<string> list = new List<string>();

            for (int loop = 0; loop < 9; loop++)
            {
                list.Add($"{loop + 1}:{tb_ip[loop].Text.Trim()}:{tb_port[loop].Text.Trim()}");
                Console.WriteLine($"{tb_ip[loop].Text}:{tb_port[loop].Text}");
            }

            cfgIP.SaveConfig(list);
            Console.WriteLine("Config saved successfully!");

            LoadConfig();
            MessageBox.Show("Config saved successfully!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void tb_ip_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }
        private void tb_port_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
