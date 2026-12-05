namespace Tyuiu.MikhailovVN.Sprint6.Task2.V28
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
            groupBoxTask_MVN = new GroupBox();
            textBoxTask_MVN = new TextBox();
            groupBoxInput_MVN = new GroupBox();
            buttonHelp_MVN = new Button();
            buttonDone_MVN = new Button();
            textBoxStopStep_MVN = new TextBox();
            textBoxStartStep_MVN = new TextBox();
            labelStopStep_MVN = new Label();
            labelStartStep_MVN = new Label();
            groupBoxOutput_MVN = new GroupBox();
            dataGridViewFunction_MVN = new DataGridView();
            ColumnX = new DataGridViewTextBoxColumn();
            ColumnY = new DataGridViewTextBoxColumn();
            groupBoxTask_MVN.SuspendLayout();
            groupBoxInput_MVN.SuspendLayout();
            groupBoxOutput_MVN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_MVN).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTask_MVN
            // 
            groupBoxTask_MVN.Controls.Add(textBoxTask_MVN);
            groupBoxTask_MVN.Location = new Point(12, 12);
            groupBoxTask_MVN.Name = "groupBoxTask_MVN";
            groupBoxTask_MVN.Size = new Size(776, 110);
            groupBoxTask_MVN.TabIndex = 0;
            groupBoxTask_MVN.TabStop = false;
            groupBoxTask_MVN.Text = "Условие задачи";
            // 
            // textBoxTask_MVN
            // 
            textBoxTask_MVN.Location = new Point(6, 22);
            textBoxTask_MVN.Multiline = true;
            textBoxTask_MVN.Name = "textBoxTask_MVN";
            textBoxTask_MVN.ReadOnly = true;
            textBoxTask_MVN.Size = new Size(764, 82);
            textBoxTask_MVN.TabIndex = 0;
            textBoxTask_MVN.Text = resources.GetString("textBoxTask_MVN.Text");
            // 
            // groupBoxInput_MVN
            // 
            groupBoxInput_MVN.Controls.Add(buttonHelp_MVN);
            groupBoxInput_MVN.Controls.Add(buttonDone_MVN);
            groupBoxInput_MVN.Controls.Add(textBoxStopStep_MVN);
            groupBoxInput_MVN.Controls.Add(textBoxStartStep_MVN);
            groupBoxInput_MVN.Controls.Add(labelStopStep_MVN);
            groupBoxInput_MVN.Controls.Add(labelStartStep_MVN);
            groupBoxInput_MVN.Location = new Point(12, 128);
            groupBoxInput_MVN.Name = "groupBoxInput_MVN";
            groupBoxInput_MVN.Size = new Size(776, 85);
            groupBoxInput_MVN.TabIndex = 1;
            groupBoxInput_MVN.TabStop = false;
            groupBoxInput_MVN.Text = "Входные данные";
            // 
            // buttonHelp_MVN
            // 
            buttonHelp_MVN.Location = new Point(665, 35);
            buttonHelp_MVN.Name = "buttonHelp_MVN";
            buttonHelp_MVN.Size = new Size(95, 35);
            buttonHelp_MVN.TabIndex = 5;
            buttonHelp_MVN.Text = "Справка";
            buttonHelp_MVN.UseVisualStyleBackColor = true;
            buttonHelp_MVN.Click += buttonHelp_MVN_Click;
            // 
            // buttonDone_MVN
            // 
            buttonDone_MVN.Location = new Point(550, 35);
            buttonDone_MVN.Name = "buttonDone_MVN";
            buttonDone_MVN.Size = new Size(105, 35);
            buttonDone_MVN.TabIndex = 4;
            buttonDone_MVN.Text = "Выполнить";
            buttonDone_MVN.UseVisualStyleBackColor = true;
            buttonDone_MVN.Click += buttonDone_MVN_Click;
            // 
            // textBoxStopStep_MVN
            // 
            textBoxStopStep_MVN.Location = new Point(165, 45);
            textBoxStopStep_MVN.Name = "textBoxStopStep_MVN";
            textBoxStopStep_MVN.Size = new Size(110, 23);
            textBoxStopStep_MVN.TabIndex = 3;
            textBoxStopStep_MVN.Text = "5";
            // 
            // textBoxStartStep_MVN
            // 
            textBoxStartStep_MVN.Location = new Point(15, 45);
            textBoxStartStep_MVN.Name = "textBoxStartStep_MVN";
            textBoxStartStep_MVN.Size = new Size(110, 23);
            textBoxStartStep_MVN.TabIndex = 2;
            textBoxStartStep_MVN.Text = "-5";
            // 
            // labelStopStep_MVN
            // 
            labelStopStep_MVN.AutoSize = true;
            labelStopStep_MVN.Location = new Point(165, 25);
            labelStopStep_MVN.Name = "labelStopStep_MVN";
            labelStopStep_MVN.Size = new Size(92, 15);
            labelStopStep_MVN.TabIndex = 1;
            labelStopStep_MVN.Text = "Конечный шаг:";
            // 
            // labelStartStep_MVN
            // 
            labelStartStep_MVN.AutoSize = true;
            labelStartStep_MVN.Location = new Point(15, 25);
            labelStartStep_MVN.Name = "labelStartStep_MVN";
            labelStartStep_MVN.Size = new Size(99, 15);
            labelStartStep_MVN.TabIndex = 0;
            labelStartStep_MVN.Text = "Начальный шаг:";
            // 
            // groupBoxOutput_MVN
            // 
            groupBoxOutput_MVN.Controls.Add(dataGridViewFunction_MVN);
            groupBoxOutput_MVN.Location = new Point(12, 219);
            groupBoxOutput_MVN.Name = "groupBoxOutput_MVN";
            groupBoxOutput_MVN.Size = new Size(776, 219);
            groupBoxOutput_MVN.TabIndex = 2;
            groupBoxOutput_MVN.TabStop = false;
            groupBoxOutput_MVN.Text = "Вывод данных";
            // 
            // dataGridViewFunction_MVN
            // 
            dataGridViewFunction_MVN.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction_MVN.Columns.AddRange(new DataGridViewColumn[] { ColumnX, ColumnY });
            dataGridViewFunction_MVN.Location = new Point(6, 22);
            dataGridViewFunction_MVN.Name = "dataGridViewFunction_MVN";
            dataGridViewFunction_MVN.Size = new Size(260, 190);
            dataGridViewFunction_MVN.TabIndex = 0;
            // 
            // ColumnX
            // 
            ColumnX.HeaderText = "X";
            ColumnX.Name = "ColumnX";
            // 
            // ColumnY
            // 
            ColumnY.HeaderText = "F(x)";
            ColumnY.Name = "ColumnY";
            ColumnY.Width = 110;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBoxOutput_MVN);
            Controls.Add(groupBoxInput_MVN);
            Controls.Add(groupBoxTask_MVN);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 2 | Вариант 28 | Михайлов В. Н.";
            groupBoxTask_MVN.ResumeLayout(false);
            groupBoxTask_MVN.PerformLayout();
            groupBoxInput_MVN.ResumeLayout(false);
            groupBoxInput_MVN.PerformLayout();
            groupBoxOutput_MVN.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_MVN).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxTask_MVN;
        private System.Windows.Forms.TextBox textBoxTask_MVN;
        private System.Windows.Forms.GroupBox groupBoxInput_MVN;
        private System.Windows.Forms.Button buttonHelp_MVN;
        private System.Windows.Forms.Button buttonDone_MVN;
        private System.Windows.Forms.TextBox textBoxStopStep_MVN;
        private System.Windows.Forms.TextBox textBoxStartStep_MVN;
        private System.Windows.Forms.Label labelStopStep_MVN;
        private System.Windows.Forms.Label labelStartStep_MVN;
        private System.Windows.Forms.GroupBox groupBoxOutput_MVN;
        private System.Windows.Forms.DataGridView dataGridViewFunction_MVN;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnX;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnY;
    }
}
