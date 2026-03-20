using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace TeltonikaTask
{
    public partial class Form1 : Form
    {
        private Panel configPanel;
        private List<AccountPanel> accountPanels;
        const int PADDING = 10;
        const int START_Y = 80;
        private Config loadedConfig;
        string lastPath = "";

        public Form1()
        {
            MinimumSize = new Size(300, 200);

            configPanel = new Panel();
            configPanel.AutoScroll = true;
            configPanel.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(configPanel);
            accountPanels = new List<AccountPanel>();

            InitializeComponent();
        }


        // Load File
        private void buttonLoadConfig_Click(object sender, EventArgs e)
        {
            LoadConfig();
            ShowConfig();
        }

        private void buttonDefaultConfig_Click(object sender, EventArgs e)
        {
            LoadDefaultConfig();
            ShowConfig();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            loadedConfig.accounts.Clear();

            foreach(var panel in accountPanels)
            {
                var acc = new Account();
                panel.UpdateData(acc);
                loadedConfig.accounts.Add(acc);
            }

            XmlSerializer xsSubmit = new XmlSerializer(typeof(Config), "");
            
            var xml = "";

            using (var ms = new MemoryStream())
            using (var sw = new StreamWriter(ms, new UTF8Encoding(false)))
            {
                var settings = new XmlWriterSettings { 
                    Indent = true,
                    Encoding = new UTF8Encoding(false),
                    //OmitXmlDeclaration = false
                    
                };
                using (XmlWriter writer = XmlWriter.Create(sw, settings))
                {
                    xsSubmit.Serialize(writer, loadedConfig);
                }
                xml = Encoding.UTF8.GetString(ms.ToArray());
            }

            if (lastPath == "")
                return;

            using(var outputFile = new StreamWriter(lastPath))
            {
                outputFile.Write(xml);
            }
        }

        private void LoadDefaultConfig()
        {
            try
            {
                XDocument xdoc = XDocument.Load("..\\..\\..\\config.xml");
                loadedConfig = new Config();
                if(loadedConfig.ParseXML(xdoc))
                {
                    lastPath = "..\\..\\..\\config.xml";
                }
                else
                {
                    MessageBox.Show($"Error.\n Failed reading config file.\n\n");
                    DisposeConfig();
                }
            }
            catch (SecurityException ex)
            {
                MessageBox.Show($"Security error.\n\nError message: {ex.Message}\n\n" +
                $"Details:\n\n{ex.StackTrace}");
                DisposeConfig();
            }
        }

        private void LoadConfig()
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.InitialDirectory = Application.ExecutablePath;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    XDocument xdoc = XDocument.Load(openFileDialog1.FileName);
                    loadedConfig = new Config();
                    if(loadedConfig.ParseXML(xdoc))
                    {
                        lastPath = openFileDialog1.FileName;
                    }
                    else
                    {
                        MessageBox.Show($"Error.\n Failed reading config file.\n\n");
                        DisposeConfig();
                    }
                }
                catch (SecurityException ex)
                {
                    MessageBox.Show($"Security error.\n\nError message: {ex.Message}\n\n" +
                    $"Details:\n\n{ex.StackTrace}");
                    DisposeConfig();
                }
            }
        }

        private void ShowConfig()
        {
            if (loadedConfig == null)
            {
                return;
            }

            configPanel.Controls.Clear();
            accountPanels.Clear();

            labelConfigData.Text = $"Version: {loadedConfig.version.value}\n" +
                $"Uptime: {loadedConfig.uptime.value}";

            int offset = 0;
            foreach(var acc in loadedConfig.accounts)
            {
                var panel = new AccountPanel();
                panel.Populate(acc);
                panel.Location = new Point(0, offset);
                offset += 130;
                configPanel.Controls.Add(panel);
                accountPanels.Add(panel);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            configPanel.Location = new Point(PADDING, START_Y);
            configPanel.Size = new Size(Size.Width - PADDING * 4, Size.Height - START_Y - PADDING * 6);
        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                CallGeneratePassword();
            }
            catch (Win32Exception ex)
            {
                MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                DialogResult result;

                result = MessageBox.Show($"Error.\n\nCan't find path to \"bash.exe\" file. Add \"bash.exe\" to PATH. \n\n" +
                    $"Fallback to included \"bash.exe\"?", "Error!", buttons);
                if (result == DialogResult.Yes)
                {
                    CallGeneratePassword(true);
                }
                else
                {
                    Enabled = true;
                    return;
                }
            }
        }

        private void Process_Exited(object sender, EventArgs e)
        {
            if(!File.Exists("passwords.tmp"))
            {
                return;
            }

            using(var reader = new StreamReader("passwords.tmp"))
            {
                while(!reader.EndOfStream)
                {
                    var username = reader.ReadLine();
                    var password = reader.ReadLine();

                    foreach(var acc in accountPanels)
                    {
                        if(acc.username.Text.Equals(username))
                        {
                            if (acc.password.InvokeRequired)
                            {
                                acc.password.Invoke(new MethodInvoker(
                                    delegate { acc.password.Text = password; }));
                            }
                        }
                    }
                }
            }

            if (File.Exists("passwords.tmp"))
            {
                File.Delete("passwords.tmp");
            }

            if (InvokeRequired)
            {
                Invoke(new MethodInvoker(delegate { 
                    Enabled = true;
                    Activate();
                }));
            }
        }

        private void CallGeneratePassword(bool useLocal = false)
        {
            var scriptPath = "..\\..\\..\\generatePasswords.sh";
            if (File.Exists("passwords.tmp"))
            {
                File.Delete("passwords.tmp");
            }

            var args = $"-c \"{scriptPath.Replace("\\", "/")} ";
            bool any = false;
            foreach (var acc in accountPanels)
            {
                if (!acc.selected.Checked)
                    continue;

                any = true;
                args += $"\'{acc.username.Text}\' ";
            }

            if (!any)
            {
                MessageBox.Show($"Warning.\n\nNo Accounts selected.\n\n");
                return;
            }

            args += "\"";
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = useLocal ? "../../../bash.exe" : "bash.exe",
                    Arguments = args,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                }
            };

            process.Exited -= Process_Exited;
            process.Exited += Process_Exited;
            process.EnableRaisingEvents = true;

            Enabled = false;
            process.Start();

            string output = process.StandardOutput.ReadToEnd();
            string errors = process.StandardError.ReadToEnd();

            process.WaitForExit();
        }

        private void DisposeConfig()
        {
            loadedConfig = null;
            lastPath = "";
        }
    }
}
