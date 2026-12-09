namespace Tyuiu.MikhailovVN.Sprint6.Task3.V19
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.labelCondition_MVN = new System.Windows.Forms.Label();
            this.labelConditionText_MVN = new System.Windows.Forms.Label();
            this.dataGridViewMatrix_MVN = new System.Windows.Forms.DataGridView();
            this.labelOutput_MVN = new System.Windows.Forms.Label();
            this.labelResult_MVN = new System.Windows.Forms.Label();
            this.textBoxResult_MVN = new System.Windows.Forms.TextBox();
            this.buttonHelp_MVN = new System.Windows.Forms.Button();
            this.buttonDone_MVN = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrix_MVN)).BeginInit();
            this.SuspendLayout();
            // 
            // labelCondition_MVN
            // 
            this.labelCondition_MVN.AutoSize = true;
            this.labelCondition_MVN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelCondition_MVN.Location = new System.Drawing.Point(15, 15);
            this.labelCondition_MVN.Name = "labelCondition_MVN";
            this.labelCondition_MVN.Size = new System.Drawing.Size(65, 15);
            this.labelCondition_MVN.TabIndex = 0;
            this.labelCondition_MVN.Text = "Условие";
            // 
            // labelConditionText_MVN
            // 
            this.labelConditionText_MVN.AutoSize = true;
            this.labelConditionText_MVN.Location = new System.Drawing.Point(15, 38);
            this.labelConditionText_MVN.Name = "labelConditionText_MVN";
            this.labelConditionText_MVN.Size = new System.Drawing.Size(215, 130);
            this.labelConditionText_MVN.TabIndex = 1;
            this.labelConditionText_MVN.Text = "Дан массив 5 на 5 элементов.\r\nВыполнить сортировку по\r\nвозрастанию в пятом столбце.\r\n\r\n  4   32  -20   27   21\r\n 17   15   -1   -2   -1\r\n -3   18   12   10   29\r\n  7  -15    2   -8   12\r\n-10   25    5   27   21";
            // 
            // dataGridViewMatrix_MVN
            // 
            this.dataGridViewMatrix_MVN.AllowUserToAddRows = false;
            this.dataGridViewMatrix_MVN.AllowUserToDeleteRows = false;
            this.dataGridViewMatrix_MVN.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewMatrix_MVN.ColumnHeadersVisible = false;
            this.dataGridViewMatrix_MVN.Location = new System.Drawing.Point(245, 15);
            this.dataGridViewMatrix_MVN.Name = "dataGridViewMatrix_MVN";
            this.dataGridViewMatrix_MVN.ReadOnly = true;
            this.dataGridViewMatrix_MVN.RowHeadersVisible = false;
            this.dataGridViewMatrix_MVN.Size = new System.Drawing.Size(215, 180);
            this.dataGridViewMatrix_MVN.TabIndex = 2;
            // 
            // labelOutput_MVN
            // 
            this.labelOutput_MVN.AutoSize = true;
            this.labelOutput_MVN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelOutput_MVN.Location = new System.Drawing.Point(480, 15);
            this.labelOutput_MVN.Name = "labelOutput_MVN";
            this.labelOutput_MVN.Size = new System.Drawing.Size(107, 15);
            this.labelOutput_MVN.TabIndex = 3;
            this.labelOutput_MVN.Text = "Вывод данных";
            // 
            // labelResult_MVN
            // 
            this.labelResult_MVN.AutoSize = true;
            this.labelResult_MVN.Location = new System.Drawing.Point(480, 38);
            this.labelResult_MVN.Name = "labelResult_MVN";
            this.labelResult_MVN.Size = new System.Drawing.Size(62, 13);
            this.labelResult_MVN.TabIndex = 4;
            this.labelResult_MVN.Text = "Результат:";
            // 
            // textBoxResult_MVN
            // 
            this.textBoxResult_MVN.Location = new System.Drawing.Point(483, 55);
            this.textBoxResult_MVN.Name = "textBoxResult_MVN";
            this.textBoxResult_MVN.ReadOnly = true;
            this.textBoxResult_MVN.Size = new System.Drawing.Size(145, 20);
            this.textBoxResult_MVN.TabIndex = 5;
            // 
            // buttonHelp_MVN
            // 
            this.buttonHelp_MVN.Location = new System.Drawing.Point(483, 172);
            this.buttonHelp_MVN.Name = "buttonHelp_MVN";
            this.buttonHelp_MVN.Size = new System.Drawing.Size(30, 23);
            this.buttonHelp_MVN.TabIndex = 6;
            this.buttonHelp_MVN.Text = "?";
            this.buttonHelp_MVN.UseVisualStyleBackColor = true;
            this.buttonHelp_MVN.Click += new System.EventHandler(this.buttonHelp_MVN_Click);
            // 
            // buttonDone_MVN
            // 
            this.buttonDone_MVN.Location = new System.Drawing.Point(525, 172);
            this.buttonDone_MVN.Name = "buttonDone_MVN";
            this.buttonDone_MVN.Size = new System.Drawing.Size(103, 23);
            this.buttonDone_MVN.TabIndex = 7;
            this.buttonDone_MVN.Text = "Выполнить";
            this.buttonDone_MVN.UseVisualStyleBackColor = true;
            this.buttonDone_MVN.Click += new System.EventHandler(this.buttonDone_MVN_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(645, 215);
            this.Controls.Add(this.buttonDone_MVN);
            this.Controls.Add(this.buttonHelp_MVN);
            this.Controls.Add(this.textBoxResult_MVN);
            this.Controls.Add(this.labelResult_MVN);
            this.Controls.Add(this.labelOutput_MVN);
            this.Controls.Add(this.dataGridViewMatrix_MVN);
            this.Controls.Add(this.labelConditionText_MVN);
            this.Controls.Add(this.labelCondition_MVN);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Таск 3 | Вариант 19 | Михайлов В. Н.";
            this.Load += new System.EventHandler(this.FormMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrix_MVN)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelCondition_MVN;
        private System.Windows.Forms.Label labelConditionText_MVN;
        private System.Windows.Forms.DataGridView dataGridViewMatrix_MVN;
        private System.Windows.Forms.Label labelOutput_MVN;
        private System.Windows.Forms.Label labelResult_MVN;
        private System.Windows.Forms.TextBox textBoxResult_MVN;
        private System.Windows.Forms.Button buttonHelp_MVN;
        private System.Windows.Forms.Button buttonDone_MVN;
    }
}
