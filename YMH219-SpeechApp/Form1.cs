using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace YMH219_SpeechApp
{
    public partial class Form1 : Form
    {
        private readonly TtsService _ttsService = new TtsService();
        private readonly SttService _sttService = new SttService();

        public Form1()
        {
            InitializeComponent();
            InitializeServices();
            LoadVoices();
            UpdateStatus("Hazýr");
            UpdateButtonStates();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void InitializeServices()
        {
            _ttsService.StatusChanged += status => SafeUi(() =>
            {
                UpdateStatus(status);
                UpdateButtonStates();
            });

            _ttsService.ErrorOccurred += msg => SafeUi(() =>
            {
                UpdateStatus("Hata");
                UpdateButtonStates();
                MessageBox.Show(this, msg, "Metin Okuma Hatasý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            });

            _sttService.TextRecognized += text => SafeUi(() =>
            {
                string timestamp = DateTime.Now.ToString("HH:mm:ss");
                if (txtRecognized != null)
                {
                    txtRecognized.AppendText((txtRecognized.Text.Length > 0 ? Environment.NewLine : "") + $"[{timestamp}] {text}");
                }
                if (lstHistory != null)
                {
                    lstHistory.Items.Add($"[{timestamp}] {text}");
                }
            });

            _sttService.StatusChanged += status => SafeUi(() =>
            {
                UpdateStatus(status);
                UpdateButtonStates();
            });

            _sttService.ErrorOccurred += msg => SafeUi(() =>
            {
                UpdateStatus("Hata");
                UpdateButtonStates();
                MessageBox.Show(this, msg, "Konuþma Tanýma Hatasý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            });
        }

        private void LoadVoices()
        {
            if (cmbVoices == null) return;

            cmbVoices.Items.Clear();
            foreach (var voice in _ttsService.GetInstalledVoices())
            {
                cmbVoices.Items.Add(voice);
            }

            if (cmbVoices.Items.Count > 0)
            {
                cmbVoices.SelectedIndex = 0;
            }
        }

        private void btnSpeak_Click(object sender, EventArgs e)
        {
            int rate = trkRate != null ? trkRate.Value : 0;
            string voice = cmbVoices?.SelectedItem?.ToString();
            _ttsService.Speak(txtInput.Text, rate, voice);
            UpdateButtonStates();
        }

        private void btnPauseResume_Click(object sender, EventArgs e)
        {
            _ttsService.PauseOrResume();
            UpdateButtonStates();
        }

        private void btnStopTts_Click(object sender, EventArgs e)
        {
            _ttsService.Stop();
            UpdateButtonStates();
        }

        private void btnClearTts_Click(object sender, EventArgs e)
        {
            _ttsService.Stop();
            txtInput.Clear();
            UpdateStatus("Hazýr");
            UpdateButtonStates();
        }

        private void btnStartStt_Click(object sender, EventArgs e)
        {
            _sttService.StartListening();
            UpdateButtonStates();
        }

        private void btnStopStt_Click(object sender, EventArgs e)
        {
            _sttService.StopListening();
            UpdateButtonStates();
        }

        private void btnSaveTxt_Click(object sender, EventArgs e)
        {
            string content = txtRecognized?.Text;
            if (string.IsNullOrWhiteSpace(content))
            {
                MessageBox.Show(this, "Kaydedilecek tanýnmýþ metin bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin Dosyasý (*.txt)|*.txt";
                dialog.FileName = $"konusma-kaydi-{DateTime.Now:yyyyMMdd-HHmm}.txt";

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    File.WriteAllText(dialog.FileName, content, Encoding.UTF8);
                    MessageBox.Show(this, "Metin baþarýyla kaydedildi.", "Tamamlandý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void UpdateStatus(string status)
        {
            if (lblStatus != null)
            {
                lblStatus.Text = $"Aktif Ýþlem: {status}";
            }
        }

        private void UpdateButtonStates()
        {
            bool isListening = _sttService.IsListening;
            if (btnStartStt != null) btnStartStt.Enabled = !isListening;
            if (btnStopStt != null) btnStopStt.Enabled = isListening;
        }

        private void SafeUi(Action action)
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                BeginInvoke(action);
            }
            else
            {
                action();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _sttService.Dispose();
            _ttsService.Dispose();
            base.OnFormClosing(e);
        }
    }
}