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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public Log Log;
        public FormJob FormJob1;
        public FormJob FormJob2;
        public FormJob FormJob3;
        public FormJob FormJob4;
        public FormJob FormJob5;
        public FormJob FormJob6;
        public FormJob FormJob7;
        public FormJob FormJob8;
        public FormJob FormJob9;
        public FormStatus FormStatus;
        public FormSetting FormSetting;
        public FormWeb FormWeb;
        public FormState FormState;
        public FormTemplate FormTemplate;

        private void Form1_Load(object sender, EventArgs e)
        {
            Log = new Log();
            FormJob1 = new FormJob(this);
            FormJob2 = new FormJob(this);
            FormJob3 = new FormJob(this);
            FormJob4 = new FormJob(this);
            FormJob5 = new FormJob(this);
            FormJob6 = new FormJob(this);
            FormJob7 = new FormJob(this);
            FormJob8 = new FormJob(this);
            FormJob9 = new FormJob(this);
            FormStatus = new FormStatus(this);
            FormSetting = new FormSetting(this);
            FormWeb = new FormWeb();
            FormState = new FormState(this);
            FormTemplate = new FormTemplate(this);

            ShowFormLogInPanel();
            ShowFormJobInPanel_IP1();
            //ShowFormJobInPanel_IP2();
            //ShowFormJobInPanel_IP3();
            //ShowFormJobInPanel_IP4();
            //ShowFormJobInPanel_IP5();
            //ShowFormJobInPanel_IP6();
            //ShowFormJobInPanel_IP7();
            //ShowFormJobInPanel_IP8();
            //ShowFormJobInPanel_IP9();
            ShowFormStatusInPanel();
            ShowFormSettingInPanel();
            ShowFormWebInPanel();
            //ShowFormStateInPanel();
            ShowFormState2InPanel();
            ShowFormTemplateInPanel_IP2();

            FormSetting.LoadConfig();
        }

        private void ShowFormLogInPanel()
        {
            Log.TopLevel = false;
            Log.FormBorderStyle = FormBorderStyle.None;
            Log.Dock = DockStyle.Fill;

            pn_log.Controls.Clear();
            pn_log.Controls.Add(Log);
            Log.Show();
        }
        private void ShowFormJobInPanel_IP1()
        {
            FormJob1.TopLevel = false;
            FormJob1.FormBorderStyle = FormBorderStyle.None;
            FormJob1.Dock = DockStyle.Fill;

            pn_ip1.Controls.Clear();
            pn_ip1.Controls.Add(FormJob1);
            FormJob1.Show();
        }
        private void ShowFormJobInPanel_IP2()
        {
            FormJob2.TopLevel = false;
            FormJob2.FormBorderStyle = FormBorderStyle.None;
            FormJob2.Dock = DockStyle.Fill;

            pn_ip2.Controls.Clear();
            pn_ip2.Controls.Add(FormJob2);
            FormJob2.Show();
        }
        private void ShowFormJobInPanel_IP3()
        {
            FormJob3.TopLevel = false;
            FormJob3.FormBorderStyle = FormBorderStyle.None;
            FormJob3.Dock = DockStyle.Fill;

            pn_ip3.Controls.Clear();
            pn_ip3.Controls.Add(FormJob3);
            FormJob3.Show();
        }
        private void ShowFormJobInPanel_IP4()
        {
            FormJob4.TopLevel = false;
            FormJob4.FormBorderStyle = FormBorderStyle.None;
            FormJob4.Dock = DockStyle.Fill;

            pn_ip4.Controls.Clear();
            pn_ip4.Controls.Add(FormJob4);
            FormJob4.Show();
        }
        private void ShowFormJobInPanel_IP5()
        {
            FormJob5.TopLevel = false;
            FormJob5.FormBorderStyle = FormBorderStyle.None;
            FormJob5.Dock = DockStyle.Fill;

            pn_ip5.Controls.Clear();
            pn_ip5.Controls.Add(FormJob5);
            FormJob5.Show();
        }
        private void ShowFormJobInPanel_IP6()
        {
            FormJob6.TopLevel = false;
            FormJob6.FormBorderStyle = FormBorderStyle.None;
            FormJob6.Dock = DockStyle.Fill;

            pn_ip6.Controls.Clear();
            pn_ip6.Controls.Add(FormJob6);
            FormJob6.Show();
        }
        private void ShowFormJobInPanel_IP7()
        {
            FormJob7.TopLevel = false;
            FormJob7.FormBorderStyle = FormBorderStyle.None;
            FormJob7.Dock = DockStyle.Fill;

            pn_ip7.Controls.Clear();
            pn_ip7.Controls.Add(FormJob7);
            FormJob7.Show();
        }
        private void ShowFormJobInPanel_IP8()
        {
            FormJob8.TopLevel = false;
            FormJob8.FormBorderStyle = FormBorderStyle.None;
            FormJob8.Dock = DockStyle.Fill;

            pn_ip8.Controls.Clear();
            pn_ip8.Controls.Add(FormJob8);
            FormJob8.Show();
        }
        private void ShowFormJobInPanel_IP9()
        {
            FormJob9.TopLevel = false;
            FormJob9.FormBorderStyle = FormBorderStyle.None;
            FormJob9.Dock = DockStyle.Fill;

            pn_ip9.Controls.Clear();
            pn_ip9.Controls.Add(FormJob9);
            FormJob9.Show();
        }
        private void ShowFormStatusInPanel()
        {
            FormStatus.TopLevel = false;
            FormStatus.FormBorderStyle = FormBorderStyle.None;
            FormStatus.Dock = DockStyle.Fill;

            pn_status.Controls.Clear();
            pn_status.Controls.Add(FormStatus);
            FormStatus.Show();
        }
        private void ShowFormSettingInPanel()
        {
            FormSetting.TopLevel = false;
            FormSetting.FormBorderStyle = FormBorderStyle.None;
            FormSetting.Dock = DockStyle.Fill;

            pn_setting.Controls.Clear();
            pn_setting.Controls.Add(FormSetting);
            FormSetting.Show();
        }
        private void ShowFormWebInPanel()
        {
            FormWeb.TopLevel = false;
            FormWeb.FormBorderStyle = FormBorderStyle.None;
            FormWeb.Dock = DockStyle.Fill;

            pn_web.Controls.Clear();
            pn_web.Controls.Add(FormWeb);
            FormWeb.Show();
        }
        private void ShowFormStateInPanel()
        {
            FormStatus.TopLevel = false;
            FormStatus.FormBorderStyle = FormBorderStyle.None;
            FormStatus.Dock = DockStyle.Fill;

            pn_state.Controls.Clear();
            pn_state.Controls.Add(FormStatus);
            FormStatus.Show();
        }
        private void ShowFormState2InPanel()
        {
            FormState.TopLevel = false;
            FormState.FormBorderStyle = FormBorderStyle.None;
            FormState.Dock = DockStyle.Fill;

            pn_state2.Controls.Clear();
            pn_state2.Controls.Add(FormState);
            FormState.Show();
        }
        private void ShowFormTemplateInPanel_IP2()
        {
            FormTemplate.TopLevel = false;
            FormTemplate.FormBorderStyle = FormBorderStyle.None;
            FormTemplate.Dock = DockStyle.Fill;

            pn_ip2.Controls.Clear();
            pn_ip2.Controls.Add(FormTemplate);
            FormTemplate.Show();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedIndex = tabControl1.SelectedIndex;
            if (selectedIndex == 0)
            {
                ShowFormStatusInPanel();
            }
            if (selectedIndex == 1)
            {
                ShowFormStateInPanel();
            }
        }
        public static Control FindControlRecursive(Control parent, string name)
        {
            foreach (Control c in parent.Controls)
            {
                if (c.Name == name)
                    return c;

                Control child = FindControlRecursive(c, name);
                if (child != null)
                    return child;
            }
            return null;
        }
    }
}
