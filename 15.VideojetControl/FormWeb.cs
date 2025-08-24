using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _15.VideojetControl
{
    public partial class FormWeb : Form
    {
        public FormWeb()
        {
            InitializeComponent();
        }

        private ConfigManager cfgPath = new ConfigManager("config_path.txt");

        private void FormWeb_Load(object sender, EventArgs e)
        {
            LoadConfig();
        }

        private void bt_open_Click(object sender, EventArgs e)
        {
            string nameBtn = (sender as Button).Name;
            string numberPath = nameBtn.Replace("bt_open", "");
            Control tb_path = Form1.FindControlRecursive(this, $"tb_path{numberPath}");

            if (File.Exists(tb_path.Text))
            {
                Process.Start(tb_path.Text);
            }
            else
            {
                MessageBox.Show("The selected path file was not found.");
            }
        }

        private void bt_path_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "All files|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string nameBtn = (sender as Button).Name;
                    string numberPath = nameBtn.Replace("bt_path", "");
                    Control tb_path = Form1.FindControlRecursive(this, $"tb_path{numberPath}");
                    tb_path.Text = ofd.FileName;
                }
            }

            // Save the path to config file
            List<string> Path = new List<string>();
            for (int i = 1; i <= 9; i++)
            {
                Control tb_path = Form1.FindControlRecursive(this, $"tb_path{i}");
                if (tb_path != null)
                {
                    Path.Add($"{i}>{tb_path.Text}");
                }
            }
            cfgPath.SaveConfig(Path);
        }

        private void LoadConfig()
        {
            var paths = cfgPath.LoadConfig();
            Console.WriteLine("Current Config Path:");
            foreach (var p in paths)
            {
                Console.WriteLine(p);
                Control tb_path = Form1.FindControlRecursive(this, $"tb_path{p.Split('>')[0]}");
                if (tb_path != null)
                {
                    tb_path.Text = p.Split('>')[1];
                }
            }
        }
    }
}
