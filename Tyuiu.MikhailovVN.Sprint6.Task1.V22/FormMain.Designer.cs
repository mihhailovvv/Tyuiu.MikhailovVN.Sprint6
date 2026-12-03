namespace Tyuiu.MikhailovVN.Sprint6.Task1.V22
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            textBoxStart_MVN = new TextBox();
            groupBoxTask_MVN = new GroupBox();
            labelTaskName_MVN = new Label();
            groupBoxInput_MVN = new GroupBox();
            labelStop_MVN = new Label();
            labelStart_MVN = new Label();
            textBoxStop_MVN = new TextBox();
            groupBoxResult_MVN = new GroupBox();
            labelResult_MVN = new Label();
            buttonDone_MVN = new Button();
            buttonHelp_MVN = new Button();
            textBoxResult_MVN = new TextBox();
            groupBoxTask_MVN.SuspendLayout();
            groupBoxInput_MVN.SuspendLayout();
            groupBoxResult_MVN.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxStart_MVN
            // 
            textBoxStart_MVN.Location = new Point(6, 71);
            textBoxStart_MVN.Name = "textBoxStart_MVN";
            textBoxStart_MVN.Size = new Size(126, 23);
            textBoxStart_MVN.TabIndex = 0;
            // 
            // groupBoxTask_MVN
            // 
            groupBoxTask_MVN.Controls.Add(labelTaskName_MVN);
            groupBoxTask_MVN.Location = new Point(12, 12);
            groupBoxTask_MVN.Name = "groupBoxTask_MVN";
            groupBoxTask_MVN.Size = new Size(570, 311);
            groupBoxTask_MVN.TabIndex = 1;
            groupBoxTask_MVN.TabStop = false;
            groupBoxTask_MVN.Text = "Условие";
            // 
            // labelTaskName_MVN
            // 
            labelTaskName_MVN.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelTaskName_MVN.Location = new Point(6, 37);
            labelTaskName_MVN.Name = "labelTaskName_MVN";
            labelTaskName_MVN.Size = new Size(564, 271);
            labelTaskName_MVN.TabIndex = 0;
            labelTaskName_MVN.Text = resources.GetString("labelTaskName_MVN.Text");
            // 
            // groupBoxInput_MVN
            // 
            groupBoxInput_MVN.Controls.Add(labelStop_MVN);
            groupBoxInput_MVN.Controls.Add(labelStart_MVN);
            groupBoxInput_MVN.Controls.Add(textBoxStop_MVN);
            groupBoxInput_MVN.Controls.Add(textBoxStart_MVN);
            groupBoxInput_MVN.Location = new Point(12, 338);
            groupBoxInput_MVN.Name = "groupBoxInput_MVN";
            groupBoxInput_MVN.Size = new Size(279, 100);
            groupBoxInput_MVN.TabIndex = 2;
            groupBoxInput_MVN.TabStop = false;
            groupBoxInput_MVN.Text = "Ввод данных";
            // 
            // labelStop_MVN
            // 
            labelStop_MVN.AutoSize = true;
            labelStop_MVN.Location = new Point(138, 53);
            labelStop_MVN.Name = "labelStop_MVN";
            labelStop_MVN.Size = new Size(75, 15);
            labelStop_MVN.TabIndex = 3;
            labelStop_MVN.Text = "Конец шага:";
            // 
            // labelStart_MVN
            // 
            labelStart_MVN.AutoSize = true;
            labelStart_MVN.Location = new Point(6, 53);
            labelStart_MVN.Name = "labelStart_MVN";
            labelStart_MVN.Size = new Size(72, 15);
            labelStart_MVN.TabIndex = 2;
            labelStart_MVN.Text = "Старт шага:";
            // 
            // textBoxStop_MVN
            // 
            textBoxStop_MVN.Location = new Point(138, 71);
            textBoxStop_MVN.Name = "textBoxStop_MVN";
            textBoxStop_MVN.Size = new Size(135, 23);
            textBoxStop_MVN.TabIndex = 1;
            textBoxStop_MVN.TextChanged += textBox2_TextChanged;
            // 
            // groupBoxResult_MVN
            // 
            groupBoxResult_MVN.Controls.Add(labelResult_MVN);
            groupBoxResult_MVN.Location = new Point(588, 12);
            groupBoxResult_MVN.Name = "groupBoxResult_MVN";
            groupBoxResult_MVN.Size = new Size(200, 34);
            groupBoxResult_MVN.TabIndex = 3;
            groupBoxResult_MVN.TabStop = false;
            groupBoxResult_MVN.Text = "Вывод данных";
            // 
            // labelResult_MVN
            // 
            labelResult_MVN.AutoSize = true;
            labelResult_MVN.Location = new Point(6, 19);
            labelResult_MVN.Name = "labelResult_MVN";
            labelResult_MVN.Size = new Size(63, 15);
            labelResult_MVN.TabIndex = 0;
            labelResult_MVN.Text = "Результат:";
            // 
            // buttonDone_MVN
            // 
            buttonDone_MVN.Location = new Point(496, 408);
            buttonDone_MVN.Name = "buttonDone_MVN";
            buttonDone_MVN.Size = new Size(86, 23);
            buttonDone_MVN.TabIndex = 4;
            buttonDone_MVN.Text = "Выполнить";
            buttonDone_MVN.UseVisualStyleBackColor = true;
            buttonDone_MVN.Click += buttonDone_MVN_Click;
            // 
            // buttonHelp_MVN
            // 
            buttonHelp_MVN.FlatStyle = FlatStyle.Flat;
            buttonHelp_MVN.Location = new Point(415, 408);
            buttonHelp_MVN.Name = "buttonHelp_MVN";
            buttonHelp_MVN.Size = new Size(75, 23);
            buttonHelp_MVN.TabIndex = 5;
            buttonHelp_MVN.Text = "Справка";
            buttonHelp_MVN.UseVisualStyleBackColor = true;
            buttonHelp_MVN.Click += buttonQuestion_MVN_Click;
            // 
            // textBoxResult_MVN
            // 
            textBoxResult_MVN.Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxResult_MVN.Location = new Point(588, 49);
            textBoxResult_MVN.Multiline = true;
            textBoxResult_MVN.Name = "textBoxResult_MVN";
            textBoxResult_MVN.ScrollBars = ScrollBars.Vertical;
            textBoxResult_MVN.Size = new Size(200, 383);
            textBoxResult_MVN.TabIndex = 6;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBoxResult_MVN);
            Controls.Add(buttonHelp_MVN);
            Controls.Add(buttonDone_MVN);
            Controls.Add(groupBoxResult_MVN);
            Controls.Add(groupBoxInput_MVN);
            Controls.Add(groupBoxTask_MVN);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 1 | Вариант 22 | Михайлов В. Н.";
            groupBoxTask_MVN.ResumeLayout(false);
            groupBoxInput_MVN.ResumeLayout(false);
            groupBoxInput_MVN.PerformLayout();
            groupBoxResult_MVN.ResumeLayout(false);
            groupBoxResult_MVN.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxStart_MVN;
        private GroupBox groupBoxTask_MVN;
        private GroupBox groupBoxInput_MVN;
        private TextBox textBoxStop_MVN;
        private Label labelStop_MVN;
        private Label labelStart_MVN;
        private GroupBox groupBoxResult_MVN;
        private Label labelResult_MVN;
        private Button buttonDone_MVN;
        private Button buttonHelp_MVN;
        private TextBox textBoxResult_MVN;
        private Label labelTaskName_MVN;
    }
}
