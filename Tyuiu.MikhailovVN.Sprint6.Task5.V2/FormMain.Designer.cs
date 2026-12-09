namespace Tyuiu.MikhailovVN.Sprint6.Task5.V2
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBoxTask_MVN = new System.Windows.Forms.GroupBox();
            labelTask_MVN = new System.Windows.Forms.Label();
            buttonDone_MVN = new System.Windows.Forms.Button();
            buttonOpenFile_MVN = new System.Windows.Forms.Button();
            buttonHelp_MVN = new System.Windows.Forms.Button();
            groupBoxOutPut_MVN = new System.Windows.Forms.GroupBox();
            chartDiag_MVN = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dataGridViewNums_MVN = new System.Windows.Forms.DataGridView();
            groupBoxTask_MVN.SuspendLayout();
            groupBoxOutPut_MVN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartDiag_MVN).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_MVN).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTask_MVN
            // 
            groupBoxTask_MVN.Controls.Add(labelTask_MVN);
            groupBoxTask_MVN.Location = new System.Drawing.Point(12, 12);
            groupBoxTask_MVN.Name = "groupBoxTask_MVN";
            groupBoxTask_MVN.Size = new System.Drawing.Size(480, 95);
            groupBoxTask_MVN.TabIndex = 0;
            groupBoxTask_MVN.TabStop = false;
            groupBoxTask_MVN.Text = "Условие:";
            // 
            // labelTask_MVN
            // 
            labelTask_MVN.Dock = System.Windows.Forms.DockStyle.Fill;
            labelTask_MVN.Location = new System.Drawing.Point(3, 19);
            labelTask_MVN.Name = "labelTask_MVN";
            labelTask_MVN.Size = new System.Drawing.Size(474, 73);
            labelTask_MVN.TabIndex = 0;
            labelTask_MVN.Text = "Прочитать данные из файла InPutFileTask5V2.txt. Вывести в dataGridView. Вывести все отрицательные числа. Построить диаграмму по этим значениям. У вещественных значений округлить до трёх знаков после запятой.";
            // 
            // buttonDone_MVN
            // 
            buttonDone_MVN.BackColor = System.Drawing.Color.ForestGreen;
            buttonDone_MVN.ForeColor = System.Drawing.Color.White;
            buttonDone_MVN.Location = new System.Drawing.Point(510, 22);
            buttonDone_MVN.Name = "buttonDone_MVN";
            buttonDone_MVN.Size = new System.Drawing.Size(85, 75);
            buttonDone_MVN.TabIndex = 1;
            buttonDone_MVN.Text = "Выполнить";
            buttonDone_MVN.UseVisualStyleBackColor = false;
            buttonDone_MVN.Click += buttonDone_MVN_Click;
            // 
            // buttonOpenFile_MVN
            // 
            buttonOpenFile_MVN.BackColor = System.Drawing.Color.RoyalBlue;
            buttonOpenFile_MVN.ForeColor = System.Drawing.Color.White;
            buttonOpenFile_MVN.Location = new System.Drawing.Point(605, 22);
            buttonOpenFile_MVN.Name = "buttonOpenFile_MVN";
            buttonOpenFile_MVN.Size = new System.Drawing.Size(85, 75);
            buttonOpenFile_MVN.TabIndex = 2;
            buttonOpenFile_MVN.Text = "Открыть файл";
            buttonOpenFile_MVN.UseVisualStyleBackColor = false;
            buttonOpenFile_MVN.Click += buttonOpenFile_MVN_Click;
            // 
            // buttonHelp_MVN
            // 
            buttonHelp_MVN.BackColor = System.Drawing.Color.DodgerBlue;
            buttonHelp_MVN.ForeColor = System.Drawing.Color.White;
            buttonHelp_MVN.Location = new System.Drawing.Point(700, 22);
            buttonHelp_MVN.Name = "buttonHelp_MVN";
            buttonHelp_MVN.Size = new System.Drawing.Size(85, 75);
            buttonHelp_MVN.TabIndex = 3;
            buttonHelp_MVN.Text = "Справка";
            buttonHelp_MVN.UseVisualStyleBackColor = false;
            buttonHelp_MVN.Click += buttonHelp_MVN_Click;
            // 
            // groupBoxOutPut_MVN
            // 
            groupBoxOutPut_MVN.Controls.Add(chartDiag_MVN);
            groupBoxOutPut_MVN.Controls.Add(dataGridViewNums_MVN);
            groupBoxOutPut_MVN.Location = new System.Drawing.Point(12, 115);
            groupBoxOutPut_MVN.Name = "groupBoxOutPut_MVN";
            groupBoxOutPut_MVN.Size = new System.Drawing.Size(773, 360);
            groupBoxOutPut_MVN.TabIndex = 4;
            groupBoxOutPut_MVN.TabStop = false;
            groupBoxOutPut_MVN.Text = "Вывод данных:";
            // 
            // chartDiag_MVN
            // 
            chartArea1.Name = "ChartArea1";
            chartDiag_MVN.ChartAreas.Add(chartArea1);
            chartDiag_MVN.Location = new System.Drawing.Point(175, 22);
            chartDiag_MVN.Name = "chartDiag_MVN";
            series1.ChartArea = "ChartArea1";
            series1.Color = System.Drawing.Color.ForestGreen;
            series1.Name = "Series1";
            chartDiag_MVN.Series.Add(series1);
            chartDiag_MVN.Size = new System.Drawing.Size(585, 325);
            chartDiag_MVN.TabIndex = 1;
            chartDiag_MVN.Text = "chartDiag_MVN";
            // 
            // dataGridViewNums_MVN
            // 
            dataGridViewNums_MVN.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNums_MVN.Location = new System.Drawing.Point(12, 22);
            dataGridViewNums_MVN.Name = "dataGridViewNums_MVN";
            dataGridViewNums_MVN.RowHeadersWidth = 40;
            dataGridViewNums_MVN.Size = new System.Drawing.Size(150, 325);
            dataGridViewNums_MVN.TabIndex = 0;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(797, 487);
            Controls.Add(groupBoxOutPut_MVN);
            Controls.Add(buttonHelp_MVN);
            Controls.Add(buttonOpenFile_MVN);
            Controls.Add(buttonDone_MVN);
            Controls.Add(groupBoxTask_MVN);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 5 | Вариант 2 | Михайлов В. Н.";
            groupBoxTask_MVN.ResumeLayout(false);
            groupBoxOutPut_MVN.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartDiag_MVN).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_MVN).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxTask_MVN;
        private System.Windows.Forms.Label labelTask_MVN;
        private System.Windows.Forms.Button buttonDone_MVN;
        private System.Windows.Forms.Button buttonOpenFile_MVN;
        private System.Windows.Forms.Button buttonHelp_MVN;
        private System.Windows.Forms.GroupBox groupBoxOutPut_MVN;
        private System.Windows.Forms.DataGridView dataGridViewNums_MVN;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDiag_MVN;
    }
}
