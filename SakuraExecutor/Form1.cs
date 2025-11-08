using Microsoft.Web.WebView2.WinForms;
using Newtonsoft.Json;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QuorumAPI;
using Timer = System.Windows.Forms.Timer;

namespace SakuraExecutor
{
    public partial class Sakura : Form
    {
        private QuorumModule quorum;

        private Timer timerFadeIn;
        private Timer timerFadeOut;
        private bool isClosing = false;
        private bool isMinimizing = false;

        private Rectangle _normalBounds;

        public Sakura()
        {
            InitializeComponent();
            InitializeAsync();
            quorum = new QuorumModule();
            quorum.StartCommunication();

            _normalBounds = new Rectangle(this.Location, this.Size);

            this.Opacity = 0.0;
            this.timerFadeIn = new Timer();
            this.timerFadeIn.Interval = 20;
            this.timerFadeIn.Tick += new EventHandler(timerFadeIn_Tick);
            this.timerFadeIn.Start();

            this.FormClosing += new FormClosingEventHandler(this.Form1_FormClosing);
            this.ResizeEnd += new EventHandler(this.Form1_ResizeEnd);
        }

        private void Form1_ResizeEnd(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                _normalBounds = new Rectangle(this.Location, this.Size);
            }
        }

        private void timerFadeIn_Tick(object sender, EventArgs e)
        {
            this.Opacity += 0.05;

            if (this.Opacity >= 1.0)
            {
                timerFadeIn.Stop();
                this.Opacity = 1.0;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isClosing || isMinimizing) return;

            e.Cancel = true;
            isClosing = true;

            this.timerFadeOut = new Timer();
            this.timerFadeOut.Interval = 20;
            this.timerFadeOut.Tick += new EventHandler(timerFadeOut_Tick);
            this.timerFadeOut.Start();
        }

        private void timerFadeOut_Tick(object sender, EventArgs e)
        {
            this.Opacity -= 0.10;

            if (this.Opacity <= 0.0)
            {
                timerFadeOut.Stop();
                this.Opacity = 0.0;

                if (isMinimizing)
                {
                    this.WindowState = FormWindowState.Minimized;
                    this.Opacity = 1.0;
                    isMinimizing = false;
                    isClosing = false;
                }
                else
                {
                    Application.Exit();
                }
            }
        }

        private void webView21_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private async void InitializeAsync()
        {
            try
            {
                await Editor.EnsureCoreWebView2Async(null);
                Editor.CoreWebView2.Navigate(new Uri($"file:///{Directory.GetCurrentDirectory()}/MonacoSakura/index.html").ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing WebView2: {ex.Message}", "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Execute the JavaScript function to get the editor content.
                // This returns a JSON string, e.g., "\"the actual code text\""
                string textToExecuteJson = await Editor.ExecuteScriptAsync("GetText();");

                // Deserialize the JSON string to get the raw C# string content.
                string rawScriptText = JsonConvert.DeserializeObject<string>(textToExecuteJson);

                // Pass the clean script text to the Quorum API.
                quorum.ExecuteScript(rawScriptText);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error executing script: {ex.Message}", "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void Clear_Click(object sender, EventArgs e)
        {
            await Editor.ExecuteScriptAsync($"SetText(``);");
        }

        private async void Save_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog1 = new SaveFileDialog
                {
                    Filter = "Lua Files (*.lua)|*.lua",
                    DefaultExt = "lua",
                    Title = "Save Lua"
                };

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    string textToSave = await Editor.ExecuteScriptAsync("GetText();");
                    string rawText = JsonConvert.DeserializeObject<string>(textToSave);
                    File.WriteAllText(saveFileDialog1.FileName, rawText);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private async void Open_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Lua Files (*.lua)|*.lua|All Files (*.*)|*.*";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string script = File.ReadAllText(dialog.FileName);
                string escapedScript = script.Replace("\\", "\\\\").Replace("`", "\\`");
                await Editor.CoreWebView2.ExecuteScriptAsync($"editor.setValue(`{escapedScript}`)");
            }
        }

        private async void Attach_Click(object sender, EventArgs e)
        {
            await quorum.AttachAPI();
        }

        private void Close_Click(object sender, EventArgs e)
        {
            this.Close();
            quorum.StopCommunication();
        }

        private void Fullscreen_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            else
            {
                _normalBounds = new Rectangle(this.Location, this.Size);
                this.WindowState = FormWindowState.Maximized;
            }
        }

        private void Minimize_Click(object sender, EventArgs e)
        {
            if (isMinimizing || isClosing) return;

            isMinimizing = true;

            this.timerFadeOut = new Timer();
            this.timerFadeOut.Interval = 10;
            this.timerFadeOut.Tick += new EventHandler(timerFadeOut_Tick);
            this.timerFadeOut.Start();
        }

        public void StartFadeIn()
        {
            this.Opacity = 0.0;
            this.Show();
            timerFadeIn = new Timer();
            timerFadeIn.Interval = 25;
            timerFadeIn.Tick += timerFadeIn_Tick;
            timerFadeIn.Start();
        }

        private void Icon_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

        }

        private void Coding_Click(object sender, EventArgs e)
        {
            Executor.BringToFront();
        }

        private void Executor_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ScriptsHub_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Settings_Click(object sender, EventArgs e)
        {
            Settings.BringToFront();
        }

        private void Settings_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TopMost_CheckedChanged(object sender, EventArgs e)
        {
            base.TopMost = TopMost.Checked;
        }

        private void AutoInject_CheckedChanged(object sender, EventArgs e)
        {
            if (AutoInject.Checked)
            {
                quorum.SetAutoAttach(true);
            }
            else
            {
                quorum.SetAutoAttach(false);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void KillRobloxButton_Click(object sender, EventArgs e)
        {
            QuorumAPI.QuorumModule.KillRoblox();
        }
    }
}