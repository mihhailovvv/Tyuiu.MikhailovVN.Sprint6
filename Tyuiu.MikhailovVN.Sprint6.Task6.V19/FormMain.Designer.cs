namespace Tyuiu.MikhailovVN.Sprint6.Task6.V19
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
            buttonOpenFile_MVN = new System.Windows.Forms.Button();
            buttonDone_MVN = new System.Windows.Forms.Button();
            buttonHelp_MVN = new System.Windows.Forms.Button();
            groupBoxTask_MVN = new System.Windows.Forms.GroupBox();
            labelTask_MVN = new System.Windows.Forms.Label();
            groupBoxIn_MVN = new System.Windows.Forms.GroupBox();
            textBoxIn_MVN = new System.Windows.Forms.TextBox();
            groupBoxOut_MVN = new System.Windows.Forms.GroupBox();
            textBoxOut_MVN = new System.Windows.Forms.TextBox();
            openFileDialogTask_MVN = new System.Windows.Forms.OpenFileDialog();
            toolTip_MVN = new System.Windows.Forms.ToolTip(components);
            groupBoxTask_MVN.SuspendLayout();
            groupBoxIn_MVN.SuspendLayout();
            groupBoxOut_MVN.SuspendLayout();
            SuspendLayout();
            // 
            // buttonOpenFile_MVN
            // 
            buttonOpenFile_MVN.BackColor = System.Drawing.Color.RoyalBlue;
            buttonOpenFile_MVN.ForeColor = System.Drawing.Color.White;
            buttonOpenFile_MVN.Location = new System.Drawing.Point(12, 12);
            buttonOpenFile_MVN.Name = "buttonOpenFile_MVN";
            buttonOpenFile_MVN.Size = new System.Drawing.Size(95, 35);
            buttonOpenFile_MVN.TabIndex = 0;
            buttonOpenFile_MVN.Text = "Открыть файл";
            toolTip_MVN.SetToolTip(buttonOpenFile_MVN, "Открыть файл");
            buttonOpenFile_MVN.UseVisualStyleBackColor = false;
            buttonOpenFile_MVN.Click += buttonOpenFile_MVN_Click;
            // 
            // buttonDone_MVN
            // 
            buttonDone_MVN.BackColor = System.Drawing.Color.ForestGreen;
            buttonDone_MVN.Enabled = false;
            buttonDone_MVN.ForeColor = System.Drawing.Color.White;
            buttonDone_MVN.Location = new System.Drawing.Point(113, 12);
            buttonDone_MVN.Name = "buttonDone_MVN";
            buttonDone_MVN.Size = new System.Drawing.Size(95, 35);
            buttonDone_MVN.TabIndex = 1;
            buttonDone_MVN.Text = "Выполнить";
            toolTip_MVN.SetToolTip(buttonDone_MVN, "Выполнить");
            buttonDone_MVN.UseVisualStyleBackColor = false;
            buttonDone_MVN.Click += buttonDone_MVN_Click;
            // 
            // buttonHelp_MVN
            // 
            buttonHelp_MVN.BackColor = System.Drawing.Color.DodgerBlue;
            buttonHelp_MVN.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            buttonHelp_MVN.ForeColor = System.Drawing.Color.White;
            buttonHelp_MVN.Location = new System.Drawing.Point(835, 12);
            buttonHelp_MVN.Name = "buttonHelp_MVN";
            buttonHelp_MVN.Size = new System.Drawing.Size(37, 35);
            buttonHelp_MVN.TabIndex = 2;
            buttonHelp_MVN.Text = "?";
            toolTip_MVN.SetToolTip(buttonHelp_MVN, "Справка");
            buttonHelp_MVN.UseVisualStyleBackColor = false;
            buttonHelp_MVN.Click += buttonHelp_MVN_Click;
            // 
            // groupBoxTask_MVN
            // 
            groupBoxTask_MVN.Controls.Add(labelTask_MVN);
            groupBoxTask_MVN.Location = new System.Drawing.Point(12, 55);
            groupBoxTask_MVN.Name = "groupBoxTask_MVN";
            groupBoxTask_MVN.Size = new System.Drawing.Size(860, 80);
            groupBoxTask_MVN.TabIndex = 3;
            groupBoxTask_MVN.TabStop = false;
            groupBoxTask_MVN.Text = "Условие:";
            // 
            // labelTask_MVN
            // 
            labelTask_MVN.Dock = System.Windows.Forms.DockStyle.Fill;
            labelTask_MVN.Location = new System.Drawing.Point(3, 19);
            labelTask_MVN.Name = "labelTask_MVN";
            labelTask_MVN.Size = new System.Drawing.Size(854, 58);
            labelTask_MVN.TabIndex = 0;
            labelTask_MVN.Text = "Дан файл InPutFileTask6V19.txt который может находиться в любом месте на диске. Загрузить файл в textBoxIn через openFileDialog. Вывести слова, в которых встречается l в результирующую строку и вывести ее в textBoxOut.";
            // 
            // groupBoxIn_MVN
            // 
            groupBoxIn_MVN.Controls.Add(textBoxIn_MVN);
            groupBoxIn_MVN.Location = new System.Drawing.Point(12, 145);
            groupBoxIn_MVN.Name = "groupBoxIn_MVN";
            groupBoxIn_MVN.Size = new System.Drawing.Size(425, 340);
            groupBoxIn_MVN.TabIndex = 4;
            groupBoxIn_MVN.TabStop = false;
            groupBoxIn_MVN.Text = "Ввод";
            // 
            // textBoxIn_MVN
            // 
            textBoxIn_MVN.Dock = System.Windows.Forms.DockStyle.Fill;
            textBoxIn_MVN.Location = new System.Drawing.Point(3, 19);
            textBoxIn_MVN.Multiline = true;
            textBoxIn_MVN.Name = "textBoxIn_MVN";
            textBoxIn_MVN.ReadOnly = true;
            textBoxIn_MVN.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            textBoxIn_MVN.Size = new System.Drawing.Size(419, 318);
            textBoxIn_MVN.TabIndex = 0;
            // 
            // groupBoxOut_MVN
            // 
            groupBoxOut_MVN.Controls.Add(textBoxOut_MVN);
            groupBoxOut_MVN.Location = new System.Drawing.Point(447, 145);
            groupBoxOut_MVN.Name = "groupBoxOut_MVN";
            groupBoxOut_MVN.Size = new System.Drawing.Size(425, 340);
            groupBoxOut_MVN.TabIndex = 5;
            groupBoxOut_MVN.TabStop = false;
            groupBoxOut_MVN.Text = "Вывод";
            // 
            // textBoxOut_MVN
            // 
            textBoxOut_MVN.Dock = System.Windows.Forms.DockStyle.Fill;
            textBoxOut_MVN.Location = new System.Drawing.Point(3, 19);
            textBoxOut_MVN.Multiline = true;
            textBoxOut_MVN.Name = "textBoxOut_MVN";
            textBoxOut_MVN.ReadOnly = true;
            textBoxOut_MVN.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            textBoxOut_MVN.Size = new System.Drawing.Size(419, 318);
            textBoxOut_MVN.TabIndex = 0;
            // 
            // openFileDialogTask_MVN
            // 
            openFileDialogTask_MVN.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(884, 500);
            Controls.Add(groupBoxOut_MVN);
            Controls.Add(groupBoxIn_MVN);
            Controls.Add(groupBoxTask_MVN);
            Controls.Add(buttonHelp_MVN);
            Controls.Add(buttonDone_MVN);
            Controls.Add(buttonOpenFile_MVN);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 6 | Вариант 19 | Михайлов В. Н.";
            groupBoxTask_MVN.ResumeLayout(false);
            groupBoxIn_MVN.ResumeLayout(false);
            groupBoxIn_MVN.PerformLayout();
            groupBoxOut_MVN.ResumeLayout(false);
            groupBoxOut_MVN.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button buttonOpenFile_MVN;
        private System.Windows.Forms.Button buttonDone_MVN;
        private System.Windows.Forms.Button buttonHelp_MVN;
        private System.Windows.Forms.GroupBox groupBoxTask_MVN;
        private System.Windows.Forms.Label labelTask_MVN;
        private System.Windows.Forms.GroupBox groupBoxIn_MVN;
        private System.Windows.Forms.TextBox textBoxIn_MVN;
        private System.Windows.Forms.GroupBox groupBoxOut_MVN;
        private System.Windows.Forms.TextBox textBoxOut_MVN;
        private System.Windows.Forms.OpenFileDialog openFileDialogTask_MVN;
        private System.Windows.Forms.ToolTip toolTip_MVN;
    }
}
