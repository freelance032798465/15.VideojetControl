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
    public partial class Log : Form
    {
        public Log()
        {
            InitializeComponent();
        }

        private Color[] LogMsgTypeColor = { Color.Blue, Color.Green, Color.Black, Color.Orange, Color.Red };
        public enum LogColor { Incoming_Blue, Outgoing_Green, Normal_Black, Warning_Orange, Error_Red };
        public void Show(LogColor msgtype, string msg)
        {
            try
            {
                rtfTerminal.Invoke(new EventHandler(delegate {
                    rtfTerminal.SelectedText = string.Empty;
                    rtfTerminal.SelectionFont = new Font(rtfTerminal.SelectionFont, FontStyle.Bold);
                    rtfTerminal.SelectionColor = LogMsgTypeColor[(int)msgtype];
                    rtfTerminal.AppendText(msg);
                    rtfTerminal.ScrollToCaret();

                    if (rtfTerminal.TextLength > 50000)
                    {
                        rtfTerminal.Text = string.Empty;
                    }
                }));
            }
            catch (Exception) { }
        }
    }
}
