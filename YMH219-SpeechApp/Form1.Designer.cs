namespace YMH219_SpeechApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtInput = new RichTextBox();
            btnSpeak = new Button();
            btnPauseResume = new Button();
            btnStopTts = new Button();
            btnClearTts = new Button();
            btnStartStt = new Button();
            btnStopStt = new Button();
            txtRecognized = new RichTextBox();
            cmbVoices = new ComboBox();
            trkRate = new TrackBar();
            lstHistory = new ListBox();
            btnSaveTxt = new Button();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)trkRate).BeginInit();
            SuspendLayout();
            // 
            // txtInput
            // 
            txtInput.Location = new Point(32, 45);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(343, 209);
            txtInput.TabIndex = 0;
            txtInput.Text = "";
            // 
            // btnSpeak
            // 
            btnSpeak.Location = new Point(32, 280);
            btnSpeak.Name = "btnSpeak";
            btnSpeak.Size = new Size(165, 29);
            btnSpeak.TabIndex = 1;
            btnSpeak.Text = "Seslendir";
            btnSpeak.UseVisualStyleBackColor = true;
            btnSpeak.Click += btnSpeak_Click;
            // 
            // btnPauseResume
            // 
            btnPauseResume.Location = new Point(32, 327);
            btnPauseResume.Name = "btnPauseResume";
            btnPauseResume.Size = new Size(165, 29);
            btnPauseResume.TabIndex = 2;
            btnPauseResume.Text = "Duraklat / Devam";
            btnPauseResume.UseVisualStyleBackColor = true;
            btnPauseResume.Click += btnPauseResume_Click;
            // 
            // btnStopTts
            // 
            btnStopTts.Location = new Point(225, 280);
            btnStopTts.Name = "btnStopTts";
            btnStopTts.Size = new Size(165, 29);
            btnStopTts.TabIndex = 3;
            btnStopTts.Text = "Durdur";
            btnStopTts.UseVisualStyleBackColor = true;
            btnStopTts.Click += btnStopTts_Click;
            // 
            // btnClearTts
            // 
            btnClearTts.Location = new Point(225, 327);
            btnClearTts.Name = "btnClearTts";
            btnClearTts.Size = new Size(165, 29);
            btnClearTts.TabIndex = 4;
            btnClearTts.Text = "Temizle";
            btnClearTts.UseVisualStyleBackColor = true;
            btnClearTts.Click += btnClearTts_Click;
            // 
            // btnStartStt
            // 
            btnStartStt.Location = new Point(455, 280);
            btnStartStt.Name = "btnStartStt";
            btnStartStt.Size = new Size(151, 29);
            btnStartStt.TabIndex = 5;
            btnStartStt.Text = "Dinlemeyi Başlat";
            btnStartStt.UseVisualStyleBackColor = true;
            btnStartStt.Click += btnStartStt_Click;
            // 
            // btnStopStt
            // 
            btnStopStt.Location = new Point(634, 280);
            btnStopStt.Name = "btnStopStt";
            btnStopStt.Size = new Size(159, 29);
            btnStopStt.TabIndex = 6;
            btnStopStt.Text = "Dinlemeyi Durdur";
            btnStopStt.UseVisualStyleBackColor = true;
            btnStopStt.Click += btnStopStt_Click;
            // 
            // txtRecognized
            // 
            txtRecognized.Location = new Point(440, 45);
            txtRecognized.Name = "txtRecognized";
            txtRecognized.Size = new Size(353, 209);
            txtRecognized.TabIndex = 7;
            txtRecognized.Text = "";
            // 
            // cmbVoices
            // 
            cmbVoices.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVoices.FormattingEnabled = true;
            cmbVoices.Location = new Point(32, 438);
            cmbVoices.Name = "cmbVoices";
            cmbVoices.Size = new Size(343, 28);
            cmbVoices.TabIndex = 8;
            // 
            // trkRate
            // 
            trkRate.Location = new Point(32, 376);
            trkRate.Minimum = -10;
            trkRate.Name = "trkRate";
            trkRate.Size = new Size(343, 56);
            trkRate.TabIndex = 9;
            // 
            // lstHistory
            // 
            lstHistory.FormattingEnabled = true;
            lstHistory.Location = new Point(643, 336);
            lstHistory.Name = "lstHistory";
            lstHistory.Size = new Size(150, 144);
            lstHistory.TabIndex = 10;
            // 
            // btnSaveTxt
            // 
            btnSaveTxt.Location = new Point(455, 437);
            btnSaveTxt.Name = "btnSaveTxt";
            btnSaveTxt.Size = new Size(151, 29);
            btnSaveTxt.TabIndex = 11;
            btnSaveTxt.Text = ".txt Kaydet";
            btnSaveTxt.UseVisualStyleBackColor = true;
            btnSaveTxt.Click += btnSaveTxt_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(32, 9);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(121, 20);
            lblStatus.TabIndex = 12;
            lblStatus.Text = "Aktif İşlem: Hazır";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(832, 503);
            Controls.Add(lblStatus);
            Controls.Add(btnSaveTxt);
            Controls.Add(lstHistory);
            Controls.Add(trkRate);
            Controls.Add(cmbVoices);
            Controls.Add(txtRecognized);
            Controls.Add(btnStopStt);
            Controls.Add(btnStartStt);
            Controls.Add(btnClearTts);
            Controls.Add(btnStopTts);
            Controls.Add(btnPauseResume);
            Controls.Add(btnSpeak);
            Controls.Add(txtInput);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)trkRate).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox txtInput;
        private Button btnSpeak;
        private Button btnPauseResume;
        private Button btnStopTts;
        private Button btnClearTts;
        private Button btnStartStt;
        private Button btnStopStt;
        private RichTextBox txtRecognized;
        private ComboBox cmbVoices;
        private TrackBar trkRate;
        private ListBox lstHistory;
        private Button btnSaveTxt;
        private Label lblStatus;
    }
}
