namespace ELaboTech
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
            components = new System.ComponentModel.Container();
            m1TextBox = new TextBox();
            m2TextBox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            vTextBox = new TextBox();
            calculateButton = new Button();
            resultLabel = new Label();
            calculateResultGridView = new DataGridView();
            massBeforePassingGasDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            massAfterPassingGasDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            gasVolumeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            resultDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            Pollution = new DataGridViewTextBoxColumn();
            calculateResultBindingSource = new BindingSource(components);
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)calculateResultGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)calculateResultBindingSource).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // m1TextBox
            // 
            m1TextBox.Location = new Point(17, 65);
            m1TextBox.Name = "m1TextBox";
            m1TextBox.Size = new Size(383, 31);
            m1TextBox.TabIndex = 0;
            // 
            // m2TextBox
            // 
            m2TextBox.Location = new Point(17, 137);
            m2TextBox.Name = "m2TextBox";
            m2TextBox.Size = new Size(383, 31);
            m2TextBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 37);
            label1.Name = "label1";
            label1.Size = new Size(371, 25);
            label1.TabIndex = 2;
            label1.Text = "Масса трубки до пропускания газа, г/100м³\r\n";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 109);
            label2.Name = "label2";
            label2.Size = new Size(397, 25);
            label2.TabIndex = 3;
            label2.Text = "Масса трубки после пропускания газа, г/100м³\r\n";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 181);
            label3.Name = "label3";
            label3.Size = new Size(140, 25);
            label3.TabIndex = 4;
            label3.Text = "Объем газа, м³:";
            // 
            // vTextBox
            // 
            vTextBox.Location = new Point(17, 209);
            vTextBox.Name = "vTextBox";
            vTextBox.Size = new Size(383, 31);
            vTextBox.TabIndex = 5;
            // 
            // calculateButton
            // 
            calculateButton.Location = new Point(17, 849);
            calculateButton.Name = "calculateButton";
            calculateButton.Size = new Size(383, 59);
            calculateButton.TabIndex = 6;
            calculateButton.Text = "Рассчитать";
            calculateButton.UseVisualStyleBackColor = true;
            calculateButton.Click += calculateButton_Click;
            // 
            // resultLabel
            // 
            resultLabel.AutoSize = true;
            resultLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            resultLabel.Location = new Point(17, 243);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new Size(96, 25);
            resultLabel.TabIndex = 7;
            resultLabel.Text = "Результат";
            resultLabel.Visible = false;
            // 
            // calculateResultGridView
            // 
            calculateResultGridView.AllowUserToAddRows = false;
            calculateResultGridView.AllowUserToDeleteRows = false;
            calculateResultGridView.AutoGenerateColumns = false;
            calculateResultGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            calculateResultGridView.Columns.AddRange(new DataGridViewColumn[] { massBeforePassingGasDataGridViewTextBoxColumn, massAfterPassingGasDataGridViewTextBoxColumn, gasVolumeDataGridViewTextBoxColumn, resultDataGridViewTextBoxColumn, Pollution });
            calculateResultGridView.DataSource = calculateResultBindingSource;
            calculateResultGridView.Location = new Point(443, 12);
            calculateResultGridView.Name = "calculateResultGridView";
            calculateResultGridView.ReadOnly = true;
            calculateResultGridView.RowHeadersWidth = 62;
            calculateResultGridView.Size = new Size(884, 927);
            calculateResultGridView.TabIndex = 8;
            calculateResultGridView.CellFormatting += calculateResultGridView_CellFormatting;
            // 
            // massBeforePassingGasDataGridViewTextBoxColumn
            // 
            massBeforePassingGasDataGridViewTextBoxColumn.DataPropertyName = "MassBeforePassingGas";
            massBeforePassingGasDataGridViewTextBoxColumn.HeaderText = "Масса до пропускания газа";
            massBeforePassingGasDataGridViewTextBoxColumn.MinimumWidth = 8;
            massBeforePassingGasDataGridViewTextBoxColumn.Name = "massBeforePassingGasDataGridViewTextBoxColumn";
            massBeforePassingGasDataGridViewTextBoxColumn.ReadOnly = true;
            massBeforePassingGasDataGridViewTextBoxColumn.Width = 150;
            // 
            // massAfterPassingGasDataGridViewTextBoxColumn
            // 
            massAfterPassingGasDataGridViewTextBoxColumn.DataPropertyName = "MassAfterPassingGas";
            massAfterPassingGasDataGridViewTextBoxColumn.HeaderText = "Масса после пропускания газа";
            massAfterPassingGasDataGridViewTextBoxColumn.MinimumWidth = 8;
            massAfterPassingGasDataGridViewTextBoxColumn.Name = "massAfterPassingGasDataGridViewTextBoxColumn";
            massAfterPassingGasDataGridViewTextBoxColumn.ReadOnly = true;
            massAfterPassingGasDataGridViewTextBoxColumn.Width = 150;
            // 
            // gasVolumeDataGridViewTextBoxColumn
            // 
            gasVolumeDataGridViewTextBoxColumn.DataPropertyName = "GasVolume";
            gasVolumeDataGridViewTextBoxColumn.HeaderText = "Объем газа";
            gasVolumeDataGridViewTextBoxColumn.MinimumWidth = 8;
            gasVolumeDataGridViewTextBoxColumn.Name = "gasVolumeDataGridViewTextBoxColumn";
            gasVolumeDataGridViewTextBoxColumn.ReadOnly = true;
            gasVolumeDataGridViewTextBoxColumn.Width = 150;
            // 
            // resultDataGridViewTextBoxColumn
            // 
            resultDataGridViewTextBoxColumn.DataPropertyName = "Result";
            resultDataGridViewTextBoxColumn.HeaderText = "Результат";
            resultDataGridViewTextBoxColumn.MinimumWidth = 8;
            resultDataGridViewTextBoxColumn.Name = "resultDataGridViewTextBoxColumn";
            resultDataGridViewTextBoxColumn.ReadOnly = true;
            resultDataGridViewTextBoxColumn.Width = 150;
            // 
            // Pollution
            // 
            Pollution.DataPropertyName = "Pollution";
            Pollution.HeaderText = "Загрязнение";
            Pollution.MinimumWidth = 8;
            Pollution.Name = "Pollution";
            Pollution.ReadOnly = true;
            Pollution.Resizable = DataGridViewTriState.True;
            Pollution.SortMode = DataGridViewColumnSortMode.NotSortable;
            Pollution.Width = 150;
            // 
            // calculateResultBindingSource
            // 
            calculateResultBindingSource.DataSource = typeof(Models.CalculateResult);
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(m1TextBox);
            groupBox1.Controls.Add(resultLabel);
            groupBox1.Controls.Add(m2TextBox);
            groupBox1.Controls.Add(calculateButton);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(vTextBox);
            groupBox1.Controls.Add(label3);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(425, 927);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ввод данных";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1339, 951);
            Controls.Add(groupBox1);
            Controls.Add(calculateResultGridView);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            Text = "Метод определения содержания смолы и пыли";
            ((System.ComponentModel.ISupportInitialize)calculateResultGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)calculateResultBindingSource).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox m1TextBox;
        private TextBox m2TextBox;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox vTextBox;
        private Button calculateButton;
        private Label resultLabel;
        private DataGridView calculateResultGridView;
        private BindingSource calculateResultBindingSource;
        private GroupBox groupBox1;
        private DataGridViewTextBoxColumn massBeforePassingGasDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn massAfterPassingGasDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn gasVolumeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn resultDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Pollution;
    }
}
