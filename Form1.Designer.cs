namespace Курсова_робота_ІП_43_Байрамова_Сабіна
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
            lblSize = new Label();
            txtSize = new TextBox();
            btnGenerate = new Button();
            lblMin = new Label();
            txtMin = new TextBox();
            lblMax = new Label();
            txtMax = new TextBox();
            lblAlgorithm = new Label();
            cmbAlgorithm = new ComboBox();
            btnSort = new Button();
            txtOutput = new TextBox();
            btnShow = new Button();
            btnAnimate = new Button();
            btnSave = new Button();
            btnCompare = new Button();
            btnClear = new Button();
            btnShowFull = new Button();
            cmbGenType = new ComboBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblSize
            // 
            lblSize.AutoSize = true;
            lblSize.Location = new Point(20, 20);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(206, 20);
            lblSize.TabIndex = 0;
            lblSize.Text = "Розмір масиву (100 - 50000):";
            // 
            // txtSize
            // 
            txtSize.Location = new Point(230, 18);
            txtSize.Name = "txtSize";
            txtSize.Size = new Size(100, 27);
            txtSize.TabIndex = 1;
            txtSize.Text = "1000";
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(345, 15);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(160, 29);
            btnGenerate.TabIndex = 2;
            btnGenerate.Text = "Згенерувати масив";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // lblMin
            // 
            lblMin.AutoSize = true;
            lblMin.Location = new Point(516, 20);
            lblMin.Name = "lblMin";
            lblMin.Size = new Size(71, 20);
            lblMin.TabIndex = 13;
            lblMin.Text = "Мінімум:";
            // 
            // txtMin
            // 
            txtMin.Location = new Point(594, 18);
            txtMin.Name = "txtMin";
            txtMin.Size = new Size(70, 27);
            txtMin.TabIndex = 14;
            txtMin.Text = "-100000";
            // 
            // lblMax
            // 
            lblMax.AutoSize = true;
            lblMax.Location = new Point(678, 20);
            lblMax.Name = "lblMax";
            lblMax.Size = new Size(85, 20);
            lblMax.TabIndex = 15;
            lblMax.Text = "Максимум:";
            // 
            // txtMax
            // 
            txtMax.Location = new Point(768, 18);
            txtMax.Name = "txtMax";
            txtMax.Size = new Size(70, 27);
            txtMax.TabIndex = 16;
            txtMax.Text = "100000";
            // 
            // lblAlgorithm
            // 
            lblAlgorithm.AutoSize = true;
            lblAlgorithm.Location = new Point(20, 60);
            lblAlgorithm.Name = "lblAlgorithm";
            lblAlgorithm.Size = new Size(173, 20);
            lblAlgorithm.TabIndex = 3;
            lblAlgorithm.Text = "Алгоритми сортування:";
            // 
            // cmbAlgorithm
            // 
            cmbAlgorithm.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAlgorithm.FormattingEnabled = true;
            cmbAlgorithm.Location = new Point(199, 58);
            cmbAlgorithm.Name = "cmbAlgorithm";
            cmbAlgorithm.Size = new Size(200, 28);
            cmbAlgorithm.TabIndex = 4;
            // 
            // btnSort
            // 
            btnSort.Location = new Point(411, 56);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(120, 29);
            btnSort.TabIndex = 5;
            btnSort.Text = "Відсортувати";
            btnSort.UseVisualStyleBackColor = true;
            btnSort.Click += btnSort_Click;
            // 
            // txtOutput
            // 
            txtOutput.Font = new Font("Consolas", 10F);
            txtOutput.Location = new Point(20, 100);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.ScrollBars = ScrollBars.Vertical;
            txtOutput.Size = new Size(840, 319);
            txtOutput.TabIndex = 6;
            // 
            // btnShow
            // 
            btnShow.Location = new Point(20, 437);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(150, 29);
            btnShow.TabIndex = 7;
            btnShow.Text = "Показати  масив";
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // btnAnimate
            // 
            btnAnimate.Location = new Point(190, 437);
            btnAnimate.Name = "btnAnimate";
            btnAnimate.Size = new Size(120, 29);
            btnAnimate.TabIndex = 8;
            btnAnimate.Text = "Анімація";
            btnAnimate.UseVisualStyleBackColor = true;
            btnAnimate.Click += btnAnimate_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(329, 437);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 29);
            btnSave.TabIndex = 9;
            btnSave.Text = "Зберегти у файл";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCompare
            // 
            btnCompare.Location = new Point(500, 437);
            btnCompare.Name = "btnCompare";
            btnCompare.Size = new Size(200, 29);
            btnCompare.TabIndex = 10;
            btnCompare.Text = "Порівняти всі алгоритми";
            btnCompare.UseVisualStyleBackColor = true;
            btnCompare.Click += btnCompare_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(720, 437);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(140, 29);
            btnClear.TabIndex = 11;
            btnClear.Text = "Очистити вивід";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnShowFull
            // 
            btnShowFull.Location = new Point(20, 486);
            btnShowFull.Name = "btnShowFull";
            btnShowFull.Size = new Size(173, 29);
            btnShowFull.TabIndex = 12;
            btnShowFull.Text = "Показати весь масив";
            btnShowFull.UseVisualStyleBackColor = true;
            btnShowFull.Click += btnShowFull_Click;
            // 
            // cmbGenType
            // 
            cmbGenType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGenType.FormattingEnabled = true;
            cmbGenType.Items.AddRange(new object[] { "Випадковий", "Впорядкований", "Зворотно впорядкований" });
            cmbGenType.Location = new Point(635, 58);
            cmbGenType.Name = "cmbGenType";
            cmbGenType.Size = new Size(214, 28);
            cmbGenType.TabIndex = 17;
            cmbGenType.SelectedIndexChanged += cmbGenType_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(537, 60);
            label1.Name = "label1";
            label1.Size = new Size(92, 20);
            label1.TabIndex = 18;
            label1.Text = "Тип масиву:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 553);
            Controls.Add(label1);
            Controls.Add(cmbGenType);
            Controls.Add(btnShowFull);
            Controls.Add(btnClear);
            Controls.Add(btnCompare);
            Controls.Add(btnSave);
            Controls.Add(btnAnimate);
            Controls.Add(btnShow);
            Controls.Add(txtOutput);
            Controls.Add(btnSort);
            Controls.Add(cmbAlgorithm);
            Controls.Add(lblAlgorithm);
            Controls.Add(btnGenerate);
            Controls.Add(txtSize);
            Controls.Add(lblSize);
            Controls.Add(lblMin);
            Controls.Add(txtMin);
            Controls.Add(lblMax);
            Controls.Add(txtMax);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Курсова робота - Сортування масивів";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSize;
        private TextBox txtSize;
        private Button btnGenerate;
        private Label lblAlgorithm;
        private ComboBox cmbAlgorithm;
        private Button btnSort;
        private TextBox txtOutput;
        private Button btnShow;
        private Button btnAnimate;
        private Button btnSave;
        private Button btnCompare;
        private Button btnClear;
        private Button btnShowFull;
        private Label lblMin;
        private TextBox txtMin;
        private Label lblMax;
        private TextBox txtMax;
        private ComboBox cmbGenType;
        private Label label1;
    }
}
