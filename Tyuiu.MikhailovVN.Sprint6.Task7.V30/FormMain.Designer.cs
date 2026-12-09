namespace Tyuiu.MikhailovVN.Sprint6.Task7.V30
{
    partial class FormMain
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

            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            buttonOpenFile_MVN = new Button();
            buttonDone_MVN = new Button();
            buttonSaveFile_MVN = new Button();
            buttonHelp_MVN = new Button();
            groupBoxTask_MVN = new GroupBox();
            labelTask_MVN = new Label();
            groupBoxIn_MVN = new GroupBox();
            dataGridViewIn_MVN = new DataGridView();
            groupBoxOut_MVN = new GroupBox();
            dataGridViewOut_MVN = new DataGridView();
            openFileDialogTask_MVN = new OpenFileDialog();
            saveFileDialogMatrix_MVN = new SaveFileDialog();
            toolTip_MVN = new ToolTip(components);
            groupBoxTask_MVN.SuspendLayout();
            groupBoxIn_MVN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_MVN).BeginInit();
            groupBoxOut_MVN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_MVN).BeginInit();
            SuspendLayout();
            // 
            // buttonOpenFile_MVN
            // 
            buttonOpenFile_MVN.BackColor = Color.RoyalBlue;
            buttonOpenFile_MVN.ForeColor = Color.White;
            buttonOpenFile_MVN.Image = (Image)resources.GetObject("buttonOpenFile_MVN.Image");
            buttonOpenFile_MVN.Location = new Point(12, 12);
            buttonOpenFile_MVN.Name = "buttonOpenFile_MVN";
            buttonOpenFile_MVN.Size = new Size(67, 58);
            buttonOpenFile_MVN.TabIndex = 0;
            toolTip_MVN.SetToolTip(buttonOpenFile_MVN, "Открыть файл");
            buttonOpenFile_MVN.UseVisualStyleBackColor = false;
            buttonOpenFile_MVN.Click += buttonOpenFile_MVN_Click;
            // 
            // buttonDone_MVN
            // 
            buttonDone_MVN.BackColor = Color.ForestGreen;
            buttonDone_MVN.Enabled = false;
            buttonDone_MVN.ForeColor = Color.White;
            buttonDone_MVN.Image = (Image)resources.GetObject("buttonDone_MVN.Image");
            buttonDone_MVN.Location = new Point(85, 12);
            buttonDone_MVN.Name = "buttonDone_MVN";
            buttonDone_MVN.Size = new Size(82, 58);
            buttonDone_MVN.TabIndex = 1;
            toolTip_MVN.SetToolTip(buttonDone_MVN, "Выполнить");
            buttonDone_MVN.UseVisualStyleBackColor = false;
            buttonDone_MVN.Click += buttonDone_MVN_Click;
            // 
            // buttonSaveFile_MVN
            // 
            buttonSaveFile_MVN.BackColor = Color.DarkGreen;
            buttonSaveFile_MVN.Enabled = false;
            buttonSaveFile_MVN.ForeColor = Color.White;
            buttonSaveFile_MVN.Image = (Image)resources.GetObject("buttonSaveFile_MVN.Image");
            buttonSaveFile_MVN.Location = new Point(173, 12);
            buttonSaveFile_MVN.Name = "buttonSaveFile_MVN";
            buttonSaveFile_MVN.Size = new Size(120, 58);
            buttonSaveFile_MVN.TabIndex = 2;
            toolTip_MVN.SetToolTip(buttonSaveFile_MVN, "Сохранить в файл");
            buttonSaveFile_MVN.UseVisualStyleBackColor = false;
            buttonSaveFile_MVN.Click += buttonSaveFile_MVN_Click;
            // 
            // buttonHelp_MVN
            // 
            buttonHelp_MVN.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp_MVN.BackColor = Color.DodgerBlue;
            buttonHelp_MVN.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            buttonHelp_MVN.ForeColor = Color.White;
            buttonHelp_MVN.Location = new Point(875, 12);
            buttonHelp_MVN.Name = "buttonHelp_MVN";
            buttonHelp_MVN.Size = new Size(37, 35);
            buttonHelp_MVN.TabIndex = 3;
            buttonHelp_MVN.Text = "?";
            toolTip_MVN.SetToolTip(buttonHelp_MVN, "Справка");
            buttonHelp_MVN.UseVisualStyleBackColor = false;
            buttonHelp_MVN.Click += buttonHelp_MVN_Click;
            // 
            // groupBoxTask_MVN
            // 
            groupBoxTask_MVN.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxTask_MVN.Controls.Add(labelTask_MVN);
            groupBoxTask_MVN.Location = new Point(12, 76);
            groupBoxTask_MVN.Name = "groupBoxTask_MVN";
            groupBoxTask_MVN.Size = new Size(900, 75);
            groupBoxTask_MVN.TabIndex = 4;
            groupBoxTask_MVN.TabStop = false;
            groupBoxTask_MVN.Text = "Условие:";
            // 
            // labelTask_MVN
            // 
            labelTask_MVN.Dock = DockStyle.Fill;
            labelTask_MVN.Location = new Point(3, 19);
            labelTask_MVN.Name = "labelTask_MVN";
            labelTask_MVN.Size = new Size(894, 53);
            labelTask_MVN.TabIndex = 0;
            labelTask_MVN.Text = resources.GetString("labelTask_MVN.Text");
            // 
            // groupBoxIn_MVN
            // 
            groupBoxIn_MVN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBoxIn_MVN.Controls.Add(dataGridViewIn_MVN);
            groupBoxIn_MVN.Location = new Point(12, 157);
            groupBoxIn_MVN.Name = "groupBoxIn_MVN";
            groupBoxIn_MVN.Size = new Size(441, 350);
            groupBoxIn_MVN.TabIndex = 5;
            groupBoxIn_MVN.TabStop = false;
            groupBoxIn_MVN.Text = "Ввод:";
            // 
            // dataGridViewIn_MVN
            // 
            dataGridViewIn_MVN.AllowUserToAddRows = false;
            dataGridViewIn_MVN.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn_MVN.ColumnHeadersVisible = false;
            dataGridViewIn_MVN.Dock = DockStyle.Fill;
            dataGridViewIn_MVN.Location = new Point(3, 19);
            dataGridViewIn_MVN.Name = "dataGridViewIn_MVN";
            dataGridViewIn_MVN.ReadOnly = true;
            dataGridViewIn_MVN.RowHeadersVisible = false;
            dataGridViewIn_MVN.Size = new Size(435, 328);
            dataGridViewIn_MVN.TabIndex = 0;
            // 
            // groupBoxOut_MVN
            // 
            groupBoxOut_MVN.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxOut_MVN.Controls.Add(dataGridViewOut_MVN);
            groupBoxOut_MVN.Location = new Point(470, 157);
            groupBoxOut_MVN.Name = "groupBoxOut_MVN";
            groupBoxOut_MVN.Size = new Size(442, 350);
            groupBoxOut_MVN.TabIndex = 6;
            groupBoxOut_MVN.TabStop = false;
            groupBoxOut_MVN.Text = "Вывод:";
            // 
            // dataGridViewOut_MVN
            // 
            dataGridViewOut_MVN.AllowUserToAddRows = false;
            dataGridViewOut_MVN.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dataGridViewOut_MVN.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut_MVN.ColumnHeadersVisible = false;
            dataGridViewOut_MVN.Location = new Point(3, 19);
            dataGridViewOut_MVN.Name = "dataGridViewOut_MVN";
            dataGridViewOut_MVN.ReadOnly = true;
            dataGridViewOut_MVN.RowHeadersVisible = false;
            dataGridViewOut_MVN.Size = new Size(436, 331);
            dataGridViewOut_MVN.TabIndex = 0;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(922, 517);
            Controls.Add(groupBoxOut_MVN);
            Controls.Add(groupBoxIn_MVN);
            Controls.Add(groupBoxTask_MVN);
            Controls.Add(buttonHelp_MVN);
            Controls.Add(buttonSaveFile_MVN);
            Controls.Add(buttonDone_MVN);
            Controls.Add(buttonOpenFile_MVN);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 7 | Вариант 30 | Михайлов В. Н.";
            groupBoxTask_MVN.ResumeLayout(false);
            groupBoxIn_MVN.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_MVN).EndInit();
            groupBoxOut_MVN.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_MVN).EndInit();
            buttonHelp_MVN.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            groupBoxTask_MVN.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            groupBoxIn_MVN.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            groupBoxOut_MVN.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            ResumeLayout(false);
        }
        #endregion
        private System.Windows.Forms.Button buttonOpenFile_MVN;
        private System.Windows.Forms.Button buttonDone_MVN;
        private System.Windows.Forms.Button buttonSaveFile_MVN;
        private System.Windows.Forms.Button buttonHelp_MVN;
        private System.Windows.Forms.GroupBox groupBoxTask_MVN;
        private System.Windows.Forms.Label labelTask_MVN;
        private System.Windows.Forms.GroupBox groupBoxIn_MVN;
        private System.Windows.Forms.DataGridView dataGridViewIn_MVN;
        private System.Windows.Forms.GroupBox groupBoxOut_MVN;
        private System.Windows.Forms.DataGridView dataGridViewOut_MVN;
        private System.Windows.Forms.OpenFileDialog openFileDialogTask_MVN;
        private System.Windows.Forms.SaveFileDialog saveFileDialogMatrix_MVN;
        private System.Windows.Forms.ToolTip toolTip_MVN;
    }
}