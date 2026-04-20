namespace EpilogLaser_WorkShop
{
    partial class MainForm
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
            CutterSelectComboBox = new ComboBox();
            label1 = new Label();
            CutDatalistBox = new ListBox();
            PreviewPictureBox = new PictureBox();
            PrintButton = new Button();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)PreviewPictureBox).BeginInit();
            SuspendLayout();
            // 
            // CutterSelectComboBox
            // 
            CutterSelectComboBox.Font = new Font("源ノ角ゴシック JP", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 128);
            CutterSelectComboBox.FormattingEnabled = true;
            CutterSelectComboBox.Location = new Point(247, 12);
            CutterSelectComboBox.Name = "CutterSelectComboBox";
            CutterSelectComboBox.Size = new Size(429, 36);
            CutterSelectComboBox.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("メイリオ", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 128);
            label1.Location = new Point(24, 18);
            label1.Name = "label1";
            label1.Size = new Size(202, 28);
            label1.TabIndex = 1;
            label1.Text = "レーザーカッター選択";
            // 
            // CutDatalistBox
            // 
            CutDatalistBox.Font = new Font("メイリオ", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            CutDatalistBox.FormattingEnabled = true;
            CutDatalistBox.ItemHeight = 31;
            CutDatalistBox.Location = new Point(24, 66);
            CutDatalistBox.Name = "CutDatalistBox";
            CutDatalistBox.Size = new Size(420, 624);
            CutDatalistBox.TabIndex = 2;
            CutDatalistBox.SelectedIndexChanged += CutDatalistBox_SelectedIndexChanged;
            // 
            // PreviewPictureBox
            // 
            PreviewPictureBox.Location = new Point(469, 66);
            PreviewPictureBox.Name = "PreviewPictureBox";
            PreviewPictureBox.Size = new Size(640, 640);
            PreviewPictureBox.TabIndex = 3;
            PreviewPictureBox.TabStop = false;
            // 
            // PrintButton
            // 
            PrintButton.BackColor = Color.LimeGreen;
            PrintButton.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 128);
            PrintButton.Location = new Point(1131, 310);
            PrintButton.Name = "PrintButton";
            PrintButton.Size = new Size(108, 132);
            PrintButton.TabIndex = 4;
            PrintButton.Text = "印刷";
            PrintButton.UseVisualStyleBackColor = false;
            PrintButton.Click += PrintButton_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 128);
            label2.Location = new Point(749, 21);
            label2.Name = "label2";
            label2.Size = new Size(446, 25);
            label2.TabIndex = 5;
            label2.Text = "レーザーカッターワークショップ By 県立長野図書館 Ver.0.1";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1264, 761);
            Controls.Add(label2);
            Controls.Add(PrintButton);
            Controls.Add(PreviewPictureBox);
            Controls.Add(CutDatalistBox);
            Controls.Add(label1);
            Controls.Add(CutterSelectComboBox);
            Name = "MainForm";
            Text = "Epilog LaserCuttr Workshop by Kentosho";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)PreviewPictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox CutterSelectComboBox;
        private Label label1;
        private ListBox CutDatalistBox;
        private PictureBox PreviewPictureBox;
        private Button PrintButton;
        private Label label2;
    }
}
