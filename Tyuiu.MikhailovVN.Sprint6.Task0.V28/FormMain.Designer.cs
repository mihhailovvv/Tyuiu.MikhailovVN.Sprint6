namespace Tyuiu.MikhailovVN.Sprint6.Task0.V28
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
            groupBox1 = new GroupBox();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            groupBox2 = new GroupBox();
            labelResult = new Label();
            textBoxResult_MVN = new TextBox();
            textBoxVarXName_MVN = new Label();
            textBoxVarX_MVN = new TextBox();
            button1 = new Button();
            buttonHelp_MVN = new Button();
            groupBox3 = new GroupBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(776, 250);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(472, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(298, 50);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 19);
            label2.Name = "label2";
            label2.Size = new Size(240, 15);
            label2.TabIndex = 0;
            label2.Text = "Вычислить значение выражения при х = 3";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(labelResult);
            groupBox2.Controls.Add(textBoxResult_MVN);
            groupBox2.Location = new Point(588, 274);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(200, 127);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод данных:";
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(16, 58);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(63, 15);
            labelResult.TabIndex = 8;
            labelResult.Text = "Результат:";
            // 
            // textBoxResult_MVN
            // 
            textBoxResult_MVN.Location = new Point(16, 78);
            textBoxResult_MVN.Name = "textBoxResult_MVN";
            textBoxResult_MVN.ReadOnly = true;
            textBoxResult_MVN.Size = new Size(100, 23);
            textBoxResult_MVN.TabIndex = 7;
            // 
            // textBoxVarXName_MVN
            // 
            textBoxVarXName_MVN.AutoSize = true;
            textBoxVarXName_MVN.Location = new Point(16, 58);
            textBoxVarXName_MVN.Name = "textBoxVarXName_MVN";
            textBoxVarXName_MVN.Size = new Size(89, 15);
            textBoxVarXName_MVN.TabIndex = 2;
            textBoxVarXName_MVN.Text = "Переменная Х:";
            // 
            // textBoxVarX_MVN
            // 
            textBoxVarX_MVN.Location = new Point(16, 78);
            textBoxVarX_MVN.Name = "textBoxVarX_MVN";
            textBoxVarX_MVN.Size = new Size(100, 23);
            textBoxVarX_MVN.TabIndex = 6;
            textBoxVarX_MVN.KeyPress += textBoxVarX_MVN_KeyPress;
            // 
            // button1
            // 
            button1.Location = new Point(677, 407);
            button1.Name = "button1";
            button1.Size = new Size(111, 31);
            button1.TabIndex = 0;
            button1.Text = "Выполнить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // buttonHelp_MVN
            // 
            buttonHelp_MVN.FlatStyle = FlatStyle.Flat;
            buttonHelp_MVN.Font = new Font("Segoe UI", 11F);
            buttonHelp_MVN.Location = new Point(621, 407);
            buttonHelp_MVN.Name = "buttonHelp_MVN";
            buttonHelp_MVN.Size = new Size(46, 31);
            buttonHelp_MVN.TabIndex = 0;
            buttonHelp_MVN.Text = "?";
            buttonHelp_MVN.UseVisualStyleBackColor = true;
            buttonHelp_MVN.Click += button2_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(textBoxVarXName_MVN);
            groupBox3.Controls.Add(textBoxVarX_MVN);
            groupBox3.Location = new Point(12, 274);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(337, 127);
            groupBox3.TabIndex = 8;
            groupBox3.TabStop = false;
            groupBox3.Text = "Ввод данных:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox3);
            Controls.Add(buttonHelp_MVN);
            Controls.Add(button1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            HelpButton = true;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0 | Вариант 28 | Михайлов В. Н.";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label textBoxVarXName_MVN;

        private TextBox textBoxVarX_MVN;
        private Button button1;
        private Button buttonHelp_MVN;
        private TextBox textBoxResult_MVN;
        private Label label2;
        private Label labelResult;
        private GroupBox groupBox3;
        private PictureBox pictureBox1;
    }
}
