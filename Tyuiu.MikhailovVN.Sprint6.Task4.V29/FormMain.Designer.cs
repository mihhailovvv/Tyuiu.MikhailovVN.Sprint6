namespace Tyuiu.MikhailovVN.Sprint6.Task4.V29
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBoxCondition_MVN = new GroupBox();
            labelCondition_MVN = new Label();
            groupBoxInput_MVN = new GroupBox();
            textBoxStopStep_MVN = new TextBox();
            textBoxStartStep_MVN = new TextBox();
            labelStopStep_MVN = new Label();
            labelStartStep_MVN = new Label();
            groupBoxOutput_MVN = new GroupBox();
            textBoxResult_MVN = new TextBox();
            groupBoxChart_MVN = new GroupBox();
            chartFunction_MVN = new System.Windows.Forms.DataVisualization.Charting.Chart();
            buttonDone_MVN = new Button();
            buttonSave_MVN = new Button();
            buttonHelp_MVN = new Button();
            groupBoxCondition_MVN.SuspendLayout();
            groupBoxInput_MVN.SuspendLayout();
            groupBoxOutput_MVN.SuspendLayout();
            groupBoxChart_MVN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_MVN).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition_MVN
            // 
            groupBoxCondition_MVN.Controls.Add(labelCondition_MVN);
            groupBoxCondition_MVN.Location = new Point(14, 14);
            groupBoxCondition_MVN.Margin = new Padding(4, 3, 4, 3);
            groupBoxCondition_MVN.Name = "groupBoxCondition_MVN";
            groupBoxCondition_MVN.Padding = new Padding(4, 3, 4, 3);
            groupBoxCondition_MVN.Size = new Size(315, 167);
            groupBoxCondition_MVN.TabIndex = 0;
            groupBoxCondition_MVN.TabStop = false;
            groupBoxCondition_MVN.Text = "Условие";
            // 
            // labelCondition_MVN
            // 
            labelCondition_MVN.AutoSize = true;
            labelCondition_MVN.Location = new Point(12, 25);
            labelCondition_MVN.Margin = new Padding(4, 0, 4, 0);
            labelCondition_MVN.Name = "labelCondition_MVN";
            labelCondition_MVN.Size = new Size(232, 105);
            labelCondition_MVN.TabIndex = 0;
            labelCondition_MVN.Text = resources.GetString("labelCondition_MVN.Text");
            // 
            // groupBoxInput_MVN
            // 
            groupBoxInput_MVN.Controls.Add(textBoxStopStep_MVN);
            groupBoxInput_MVN.Controls.Add(textBoxStartStep_MVN);
            groupBoxInput_MVN.Controls.Add(labelStopStep_MVN);
            groupBoxInput_MVN.Controls.Add(labelStartStep_MVN);
            groupBoxInput_MVN.Location = new Point(336, 14);
            groupBoxInput_MVN.Margin = new Padding(4, 3, 4, 3);
            groupBoxInput_MVN.Name = "groupBoxInput_MVN";
            groupBoxInput_MVN.Padding = new Padding(4, 3, 4, 3);
            groupBoxInput_MVN.Size = new Size(204, 167);
            groupBoxInput_MVN.TabIndex = 1;
            groupBoxInput_MVN.TabStop = false;
            groupBoxInput_MVN.Text = "Ввод данных";
            // 
            // textBoxStopStep_MVN
            // 
            textBoxStopStep_MVN.Location = new Point(18, 110);
            textBoxStopStep_MVN.Margin = new Padding(4, 3, 4, 3);
            textBoxStopStep_MVN.Name = "textBoxStopStep_MVN";
            textBoxStopStep_MVN.Size = new Size(163, 23);
            textBoxStopStep_MVN.TabIndex = 3;
            textBoxStopStep_MVN.Text = "5";
            // 
            // textBoxStartStep_MVN
            // 
            textBoxStartStep_MVN.Location = new Point(18, 52);
            textBoxStartStep_MVN.Margin = new Padding(4, 3, 4, 3);
            textBoxStartStep_MVN.Name = "textBoxStartStep_MVN";
            textBoxStartStep_MVN.Size = new Size(163, 23);
            textBoxStartStep_MVN.TabIndex = 2;
            textBoxStartStep_MVN.Text = "-5";
            // 
            // labelStopStep_MVN
            // 
            labelStopStep_MVN.AutoSize = true;
            labelStopStep_MVN.Location = new Point(18, 88);
            labelStopStep_MVN.Margin = new Padding(4, 0, 4, 0);
            labelStopStep_MVN.Name = "labelStopStep_MVN";
            labelStopStep_MVN.Size = new Size(104, 15);
            labelStopStep_MVN.TabIndex = 1;
            labelStopStep_MVN.Text = "Конец диапазона:";
            // 
            // labelStartStep_MVN
            // 
            labelStartStep_MVN.AutoSize = true;
            labelStartStep_MVN.Location = new Point(18, 30);
            labelStartStep_MVN.Margin = new Padding(4, 0, 4, 0);
            labelStartStep_MVN.Name = "labelStartStep_MVN";
            labelStartStep_MVN.Size = new Size(112, 15);
            labelStartStep_MVN.TabIndex = 0;
            labelStartStep_MVN.Text = "Начало диапазона:";
            // 
            // groupBoxOutput_MVN
            // 
            groupBoxOutput_MVN.Controls.Add(textBoxResult_MVN);
            groupBoxOutput_MVN.Location = new Point(14, 188);
            groupBoxOutput_MVN.Margin = new Padding(4, 3, 4, 3);
            groupBoxOutput_MVN.Name = "groupBoxOutput_MVN";
            groupBoxOutput_MVN.Padding = new Padding(4, 3, 4, 3);
            groupBoxOutput_MVN.Size = new Size(315, 288);
            groupBoxOutput_MVN.TabIndex = 2;
            groupBoxOutput_MVN.TabStop = false;
            groupBoxOutput_MVN.Text = "Вывод данных";
            // 
            // textBoxResult_MVN
            // 
            textBoxResult_MVN.Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxResult_MVN.Location = new Point(12, 25);
            textBoxResult_MVN.Margin = new Padding(4, 3, 4, 3);
            textBoxResult_MVN.Multiline = true;
            textBoxResult_MVN.Name = "textBoxResult_MVN";
            textBoxResult_MVN.ReadOnly = true;
            textBoxResult_MVN.ScrollBars = ScrollBars.Vertical;
            textBoxResult_MVN.Size = new Size(291, 251);
            textBoxResult_MVN.TabIndex = 0;
            // 
            // groupBoxChart_MVN
            // 
            groupBoxChart_MVN.Controls.Add(chartFunction_MVN);
            groupBoxChart_MVN.Location = new Point(336, 188);
            groupBoxChart_MVN.Margin = new Padding(4, 3, 4, 3);
            groupBoxChart_MVN.Name = "groupBoxChart_MVN";
            groupBoxChart_MVN.Padding = new Padding(4, 3, 4, 3);
            groupBoxChart_MVN.Size = new Size(397, 288);
            groupBoxChart_MVN.TabIndex = 3;
            groupBoxChart_MVN.TabStop = false;
            groupBoxChart_MVN.Text = "График функции";
            // 
            // chartFunction_MVN
            // 
            chartArea1.Name = "ChartArea1";
            chartFunction_MVN.ChartAreas.Add(chartArea1);
            legend1.Enabled = false;
            legend1.Name = "Legend1";
            chartFunction_MVN.Legends.Add(legend1);
            chartFunction_MVN.Location = new Point(12, 25);
            chartFunction_MVN.Margin = new Padding(4, 3, 4, 3);
            chartFunction_MVN.Name = "chartFunction_MVN";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction_MVN.Series.Add(series1);
            chartFunction_MVN.Size = new Size(373, 252);
            chartFunction_MVN.TabIndex = 0;
            chartFunction_MVN.Text = "chart1";
            // 
            // buttonDone_MVN
            // 
            buttonDone_MVN.BackColor = Color.LightGreen;
            buttonDone_MVN.Location = new Point(554, 23);
            buttonDone_MVN.Margin = new Padding(4, 3, 4, 3);
            buttonDone_MVN.Name = "buttonDone_MVN";
            buttonDone_MVN.Size = new Size(175, 46);
            buttonDone_MVN.TabIndex = 4;
            buttonDone_MVN.Text = "Выполнить";
            buttonDone_MVN.UseVisualStyleBackColor = false;
            buttonDone_MVN.Click += buttonDone_MVN_Click;
            // 
            // buttonSave_MVN
            // 
            buttonSave_MVN.BackColor = Color.LightSkyBlue;
            buttonSave_MVN.Location = new Point(554, 78);
            buttonSave_MVN.Margin = new Padding(4, 3, 4, 3);
            buttonSave_MVN.Name = "buttonSave_MVN";
            buttonSave_MVN.Size = new Size(175, 46);
            buttonSave_MVN.TabIndex = 5;
            buttonSave_MVN.Text = "Сохранить";
            buttonSave_MVN.UseVisualStyleBackColor = false;
            buttonSave_MVN.Click += buttonSave_MVN_Click;
            // 
            // buttonHelp_MVN
            // 
            buttonHelp_MVN.Location = new Point(554, 134);
            buttonHelp_MVN.Margin = new Padding(4, 3, 4, 3);
            buttonHelp_MVN.Name = "buttonHelp_MVN";
            buttonHelp_MVN.Size = new Size(175, 46);
            buttonHelp_MVN.TabIndex = 6;
            buttonHelp_MVN.Text = "Справка";
            buttonHelp_MVN.UseVisualStyleBackColor = true;
            buttonHelp_MVN.Click += buttonHelp_MVN_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(747, 490);
            Controls.Add(buttonHelp_MVN);
            Controls.Add(buttonSave_MVN);
            Controls.Add(buttonDone_MVN);
            Controls.Add(groupBoxChart_MVN);
            Controls.Add(groupBoxOutput_MVN);
            Controls.Add(groupBoxInput_MVN);
            Controls.Add(groupBoxCondition_MVN);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 4 | Вариант 29 | Михайлов В. Н.";
            groupBoxCondition_MVN.ResumeLayout(false);
            groupBoxCondition_MVN.PerformLayout();
            groupBoxInput_MVN.ResumeLayout(false);
            groupBoxInput_MVN.PerformLayout();
            groupBoxOutput_MVN.ResumeLayout(false);
            groupBoxOutput_MVN.PerformLayout();
            groupBoxChart_MVN.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartFunction_MVN).EndInit();
            ResumeLayout(false);
        }
        #endregion
        private System.Windows.Forms.GroupBox groupBoxCondition_MVN;
        private System.Windows.Forms.Label labelCondition_MVN;
        private System.Windows.Forms.GroupBox groupBoxInput_MVN;
        private System.Windows.Forms.TextBox textBoxStopStep_MVN;
        private System.Windows.Forms.TextBox textBoxStartStep_MVN;
        private System.Windows.Forms.Label labelStopStep_MVN;
        private System.Windows.Forms.Label labelStartStep_MVN;
        private System.Windows.Forms.GroupBox groupBoxOutput_MVN;
        private System.Windows.Forms.TextBox textBoxResult_MVN;
        private System.Windows.Forms.GroupBox groupBoxChart_MVN;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_MVN;
        private System.Windows.Forms.Button buttonDone_MVN;
        private System.Windows.Forms.Button buttonSave_MVN;
        private System.Windows.Forms.Button buttonHelp_MVN;
    }
}