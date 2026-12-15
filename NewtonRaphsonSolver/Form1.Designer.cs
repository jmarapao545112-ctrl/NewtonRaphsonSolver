namespace NewtonRaphsonSolver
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            mainLayout = new TableLayoutPanel();
            pnlHeader = new Panel();
            pictureBox3 = new PictureBox();
            btnClear = new Button();
            lblAppTitle = new Label();
            contentLayout = new TableLayoutPanel();
            grpFunction = new GroupBox();
            txtFunction = new TextBox();
            lblFunction = new Label();
            grpTable = new GroupBox();
            dgvIterations = new DataGridView();
            colk = new DataGridViewTextBoxColumn();
            colX0 = new DataGridViewTextBoxColumn();
            colX1 = new DataGridViewTextBoxColumn();
            colFX0 = new DataGridViewTextBoxColumn();
            colFPX0 = new DataGridViewTextBoxColumn();
            colEa = new DataGridViewTextBoxColumn();
            grpIteration = new GroupBox();
            txtSecondDerivative = new TextBox();
            lblSecondDerivative = new Label();
            txtFirstDerivative = new TextBox();
            lblFirstDerivative = new Label();
            grpConvergence = new GroupBox();
            btnLoadSample = new Button();
            txtEa = new TextBox();
            btnCalculate = new Button();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            lblStoppingError = new Label();
            txtGResult = new TextBox();
            lblGResult = new Label();
            lblFPPX = new Label();
            lblFormula = new Label();
            txtFPPX = new TextBox();
            txtFPX = new TextBox();
            lblFPX = new Label();
            txtFX = new TextBox();
            lblFX = new Label();
            txtInitialValue = new TextBox();
            lblInitialValue = new Label();
            mainLayout.SuspendLayout();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            contentLayout.SuspendLayout();
            grpFunction.SuspendLayout();
            grpTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIterations).BeginInit();
            grpIteration.SuspendLayout();
            grpConvergence.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // mainLayout
            // 
            mainLayout.BackColor = Color.White;
            mainLayout.ColumnCount = 1;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.Controls.Add(pnlHeader, 0, 0);
            mainLayout.Controls.Add(contentLayout, 0, 1);
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.Location = new Point(0, 0);
            mainLayout.Name = "mainLayout";
            mainLayout.Padding = new Padding(12);
            mainLayout.RowCount = 2;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.Size = new Size(1082, 903);
            mainLayout.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.DarkSlateBlue;
            pnlHeader.Controls.Add(pictureBox3);
            pnlHeader.Controls.Add(btnClear);
            pnlHeader.Controls.Add(lblAppTitle);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.ForeColor = Color.White;
            pnlHeader.Location = new Point(15, 15);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(5);
            pnlHeader.Size = new Size(1052, 49);
            pnlHeader.TabIndex = 0;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(8, 7);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(37, 34);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear.BackColor = Color.Silver;
            btnClear.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.Black;
            btnClear.Location = new Point(948, 9);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(96, 32);
            btnClear.TabIndex = 1;
            btnClear.Text = "Clear All";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // lblAppTitle
            // 
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(42, 7);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(301, 35);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "Newton-Raphson Solver";
            // 
            // contentLayout
            // 
            contentLayout.ColumnCount = 2;
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            contentLayout.Controls.Add(grpFunction, 0, 0);
            contentLayout.Controls.Add(grpTable, 1, 1);
            contentLayout.Controls.Add(grpIteration, 1, 0);
            contentLayout.Controls.Add(grpConvergence, 0, 1);
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.Location = new Point(15, 70);
            contentLayout.Name = "contentLayout";
            contentLayout.Padding = new Padding(5);
            contentLayout.RowCount = 2;
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 21.6620216F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 78.33798F));
            contentLayout.Size = new Size(1052, 818);
            contentLayout.TabIndex = 1;
            // 
            // grpFunction
            // 
            grpFunction.BackColor = Color.AliceBlue;
            grpFunction.Controls.Add(txtFunction);
            grpFunction.Controls.Add(lblFunction);
            grpFunction.Dock = DockStyle.Fill;
            grpFunction.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpFunction.Location = new Point(8, 8);
            grpFunction.Name = "grpFunction";
            grpFunction.Size = new Size(515, 169);
            grpFunction.TabIndex = 0;
            grpFunction.TabStop = false;
            grpFunction.Text = "Function and Derivatives";
            // 
            // txtFunction
            // 
            txtFunction.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFunction.BackColor = SystemColors.HighlightText;
            txtFunction.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtFunction.Location = new Point(19, 80);
            txtFunction.Name = "txtFunction";
            txtFunction.Size = new Size(473, 27);
            txtFunction.TabIndex = 3;
            // 
            // lblFunction
            // 
            lblFunction.AutoSize = true;
            lblFunction.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFunction.Location = new Point(19, 57);
            lblFunction.Name = "lblFunction";
            lblFunction.Size = new Size(104, 20);
            lblFunction.TabIndex = 0;
            lblFunction.Text = "Function f(x):";
            // 
            // grpTable
            // 
            grpTable.BackColor = Color.AliceBlue;
            grpTable.Controls.Add(dgvIterations);
            grpTable.Dock = DockStyle.Fill;
            grpTable.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpTable.Location = new Point(529, 183);
            grpTable.Name = "grpTable";
            grpTable.Size = new Size(515, 627);
            grpTable.TabIndex = 3;
            grpTable.TabStop = false;
            grpTable.Text = "Iteration Table";
            // 
            // dgvIterations
            // 
            dgvIterations.AllowUserToAddRows = false;
            dgvIterations.AllowUserToDeleteRows = false;
            dgvIterations.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvIterations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvIterations.BackgroundColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvIterations.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvIterations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIterations.Columns.AddRange(new DataGridViewColumn[] { colk, colX0, colX1, colFX0, colFPX0, colEa });
            dgvIterations.Location = new Point(3, 36);
            dgvIterations.MultiSelect = false;
            dgvIterations.Name = "dgvIterations";
            dgvIterations.ReadOnly = true;
            dgvIterations.RowHeadersVisible = false;
            dgvIterations.RowHeadersWidth = 51;
            dgvIterations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIterations.Size = new Size(509, 585);
            dgvIterations.TabIndex = 0;
            // 
            // colk
            // 
            colk.HeaderText = "k";
            colk.MinimumWidth = 6;
            colk.Name = "colk";
            colk.ReadOnly = true;
            colk.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colX0
            // 
            colX0.HeaderText = "X0";
            colX0.MinimumWidth = 6;
            colX0.Name = "colX0";
            colX0.ReadOnly = true;
            colX0.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colX1
            // 
            colX1.HeaderText = "X1";
            colX1.MinimumWidth = 6;
            colX1.Name = "colX1";
            colX1.ReadOnly = true;
            colX1.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colFX0
            // 
            colFX0.HeaderText = "f(X0)";
            colFX0.MinimumWidth = 6;
            colFX0.Name = "colFX0";
            colFX0.ReadOnly = true;
            colFX0.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colFPX0
            // 
            colFPX0.HeaderText = "f'(X0)";
            colFPX0.MinimumWidth = 6;
            colFPX0.Name = "colFPX0";
            colFPX0.ReadOnly = true;
            colFPX0.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colEa
            // 
            colEa.HeaderText = "Ea";
            colEa.MinimumWidth = 6;
            colEa.Name = "colEa";
            colEa.ReadOnly = true;
            colEa.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // grpIteration
            // 
            grpIteration.BackColor = Color.AliceBlue;
            grpIteration.Controls.Add(txtSecondDerivative);
            grpIteration.Controls.Add(lblSecondDerivative);
            grpIteration.Controls.Add(txtFirstDerivative);
            grpIteration.Controls.Add(lblFirstDerivative);
            grpIteration.Dock = DockStyle.Fill;
            grpIteration.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpIteration.Location = new Point(529, 8);
            grpIteration.Name = "grpIteration";
            grpIteration.Size = new Size(515, 169);
            grpIteration.TabIndex = 2;
            grpIteration.TabStop = false;
            grpIteration.Enter += grpIteration_Enter;
            // 
            // txtSecondDerivative
            // 
            txtSecondDerivative.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSecondDerivative.BackColor = Color.Lavender;
            txtSecondDerivative.Enabled = false;
            txtSecondDerivative.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSecondDerivative.Location = new Point(21, 120);
            txtSecondDerivative.Name = "txtSecondDerivative";
            txtSecondDerivative.ReadOnly = true;
            txtSecondDerivative.Size = new Size(473, 27);
            txtSecondDerivative.TabIndex = 5;
            // 
            // lblSecondDerivative
            // 
            lblSecondDerivative.AutoSize = true;
            lblSecondDerivative.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSecondDerivative.Location = new Point(21, 97);
            lblSecondDerivative.Name = "lblSecondDerivative";
            lblSecondDerivative.Size = new Size(172, 20);
            lblSecondDerivative.TabIndex = 2;
            lblSecondDerivative.Text = "Second Derivative f''(x)";
            // 
            // txtFirstDerivative
            // 
            txtFirstDerivative.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFirstDerivative.BackColor = Color.Lavender;
            txtFirstDerivative.Enabled = false;
            txtFirstDerivative.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtFirstDerivative.Location = new Point(21, 50);
            txtFirstDerivative.Name = "txtFirstDerivative";
            txtFirstDerivative.ReadOnly = true;
            txtFirstDerivative.Size = new Size(473, 27);
            txtFirstDerivative.TabIndex = 4;
            // 
            // lblFirstDerivative
            // 
            lblFirstDerivative.AutoSize = true;
            lblFirstDerivative.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFirstDerivative.Location = new Point(21, 27);
            lblFirstDerivative.Name = "lblFirstDerivative";
            lblFirstDerivative.Size = new Size(149, 20);
            lblFirstDerivative.TabIndex = 1;
            lblFirstDerivative.Text = "First Derivative f'(x)";
            // 
            // grpConvergence
            // 
            grpConvergence.BackColor = Color.AliceBlue;
            grpConvergence.Controls.Add(btnLoadSample);
            grpConvergence.Controls.Add(txtEa);
            grpConvergence.Controls.Add(btnCalculate);
            grpConvergence.Controls.Add(pictureBox2);
            grpConvergence.Controls.Add(pictureBox1);
            grpConvergence.Controls.Add(lblStoppingError);
            grpConvergence.Controls.Add(txtGResult);
            grpConvergence.Controls.Add(lblGResult);
            grpConvergence.Controls.Add(lblFPPX);
            grpConvergence.Controls.Add(lblFormula);
            grpConvergence.Controls.Add(txtFPPX);
            grpConvergence.Controls.Add(txtFPX);
            grpConvergence.Controls.Add(lblFPX);
            grpConvergence.Controls.Add(txtFX);
            grpConvergence.Controls.Add(lblFX);
            grpConvergence.Controls.Add(txtInitialValue);
            grpConvergence.Controls.Add(lblInitialValue);
            grpConvergence.Dock = DockStyle.Fill;
            grpConvergence.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpConvergence.Location = new Point(8, 183);
            grpConvergence.Name = "grpConvergence";
            grpConvergence.Size = new Size(515, 627);
            grpConvergence.TabIndex = 1;
            grpConvergence.TabStop = false;
            grpConvergence.Text = "Convergence Test";
            // 
            // btnLoadSample
            // 
            btnLoadSample.BackColor = Color.Silver;
            btnLoadSample.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLoadSample.Location = new Point(11, 592);
            btnLoadSample.Name = "btnLoadSample";
            btnLoadSample.Size = new Size(112, 29);
            btnLoadSample.TabIndex = 12;
            btnLoadSample.Text = "Load Sample";
            btnLoadSample.UseVisualStyleBackColor = false;
            btnLoadSample.Click += btnLoadSample_Click;
            // 
            // txtEa
            // 
            txtEa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtEa.BackColor = SystemColors.HighlightText;
            txtEa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtEa.Location = new Point(198, 508);
            txtEa.Name = "txtEa";
            txtEa.Size = new Size(294, 27);
            txtEa.TabIndex = 3;
            // 
            // btnCalculate
            // 
            btnCalculate.Anchor = AnchorStyles.Top;
            btnCalculate.BackColor = Color.Tomato;
            btnCalculate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalculate.ForeColor = Color.White;
            btnCalculate.Location = new Point(146, 545);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(189, 34);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Anchor = AnchorStyles.Top;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(146, 411);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(208, 62);
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(146, 177);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(207, 61);
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // lblStoppingError
            // 
            lblStoppingError.AutoSize = true;
            lblStoppingError.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStoppingError.Location = new Point(19, 511);
            lblStoppingError.Name = "lblStoppingError";
            lblStoppingError.Size = new Size(169, 20);
            lblStoppingError.TabIndex = 2;
            lblStoppingError.Text = "Stopping Error (Ea<=):\r\n";
            // 
            // txtGResult
            // 
            txtGResult.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtGResult.BackColor = Color.Lavender;
            txtGResult.Enabled = false;
            txtGResult.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtGResult.Location = new Point(19, 289);
            txtGResult.Name = "txtGResult";
            txtGResult.ReadOnly = true;
            txtGResult.Size = new Size(473, 27);
            txtGResult.TabIndex = 10;
            // 
            // lblGResult
            // 
            lblGResult.AutoSize = true;
            lblGResult.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGResult.Location = new Point(19, 266);
            lblGResult.Name = "lblGResult";
            lblGResult.Size = new Size(86, 20);
            lblGResult.TabIndex = 9;
            lblGResult.Text = "\tg(x) Result";
            // 
            // lblFPPX
            // 
            lblFPPX.Anchor = AnchorStyles.Top;
            lblFPPX.AutoSize = true;
            lblFPPX.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFPPX.Location = new Point(341, 99);
            lblFPPX.Name = "lblFPPX";
            lblFPPX.Size = new Size(43, 20);
            lblFPPX.TabIndex = 7;
            lblFPPX.Text = "f''(x)";
            // 
            // lblFormula
            // 
            lblFormula.AutoSize = true;
            lblFormula.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFormula.Location = new Point(19, 366);
            lblFormula.Name = "lblFormula";
            lblFormula.Size = new Size(153, 23);
            lblFormula.TabIndex = 0;
            lblFormula.Text = "Iterative Formula:";
            // 
            // txtFPPX
            // 
            txtFPPX.Anchor = AnchorStyles.Top;
            txtFPPX.BackColor = Color.Lavender;
            txtFPPX.Enabled = false;
            txtFPPX.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtFPPX.Location = new Point(341, 122);
            txtFPPX.Name = "txtFPPX";
            txtFPPX.ReadOnly = true;
            txtFPPX.Size = new Size(155, 27);
            txtFPPX.TabIndex = 6;
            // 
            // txtFPX
            // 
            txtFPX.Anchor = AnchorStyles.Top;
            txtFPX.BackColor = Color.Lavender;
            txtFPX.Enabled = false;
            txtFPX.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtFPX.Location = new Point(180, 122);
            txtFPX.Name = "txtFPX";
            txtFPX.ReadOnly = true;
            txtFPX.Size = new Size(155, 27);
            txtFPX.TabIndex = 5;
            // 
            // lblFPX
            // 
            lblFPX.Anchor = AnchorStyles.Top;
            lblFPX.AutoSize = true;
            lblFPX.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFPX.Location = new Point(180, 99);
            lblFPX.Name = "lblFPX";
            lblFPX.Size = new Size(39, 20);
            lblFPX.TabIndex = 4;
            lblFPX.Text = "f'(x)";
            // 
            // txtFX
            // 
            txtFX.Anchor = AnchorStyles.Top;
            txtFX.BackColor = Color.Lavender;
            txtFX.Enabled = false;
            txtFX.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtFX.Location = new Point(19, 122);
            txtFX.Name = "txtFX";
            txtFX.ReadOnly = true;
            txtFX.Size = new Size(155, 27);
            txtFX.TabIndex = 3;
            // 
            // lblFX
            // 
            lblFX.Anchor = AnchorStyles.Top;
            lblFX.AutoSize = true;
            lblFX.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFX.Location = new Point(19, 99);
            lblFX.Name = "lblFX";
            lblFX.Size = new Size(35, 20);
            lblFX.TabIndex = 2;
            lblFX.Text = "f(x)";
            // 
            // txtInitialValue
            // 
            txtInitialValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtInitialValue.BackColor = SystemColors.HighlightText;
            txtInitialValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtInitialValue.Location = new Point(23, 59);
            txtInitialValue.Name = "txtInitialValue";
            txtInitialValue.Size = new Size(473, 27);
            txtInitialValue.TabIndex = 1;
            // 
            // lblInitialValue
            // 
            lblInitialValue.AutoSize = true;
            lblInitialValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInitialValue.Location = new Point(23, 36);
            lblInitialValue.Name = "lblInitialValue";
            lblInitialValue.Size = new Size(119, 20);
            lblInitialValue.TabIndex = 0;
            lblInitialValue.Text = "Initial Value (x):";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1082, 903);
            Controls.Add(mainLayout);
            MinimumSize = new Size(950, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Newton-Raphson Solver";
            mainLayout.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            contentLayout.ResumeLayout(false);
            grpFunction.ResumeLayout(false);
            grpFunction.PerformLayout();
            grpTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvIterations).EndInit();
            grpIteration.ResumeLayout(false);
            grpIteration.PerformLayout();
            grpConvergence.ResumeLayout(false);
            grpConvergence.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel mainLayout;
        private Panel pnlHeader;
        private Label lblAppTitle;
        private Button btnClear;
        private TableLayoutPanel contentLayout;
        private GroupBox grpFunction;
        private TextBox txtSecondDerivative;
        private TextBox txtFirstDerivative;
        private TextBox txtFunction;
        private Label lblSecondDerivative;
        private Label lblFirstDerivative;
        private Label lblFunction;
        private GroupBox grpTable;
        private DataGridView dgvIterations;
        private DataGridViewTextBoxColumn colk;
        private DataGridViewTextBoxColumn colX0;
        private DataGridViewTextBoxColumn colX1;
        private DataGridViewTextBoxColumn colFX0;
        private DataGridViewTextBoxColumn colFPX0;
        private DataGridViewTextBoxColumn colEa;
        private GroupBox grpIteration;
        private Button btnCalculate;
        private TextBox txtEa;
        private Label lblStoppingError;
        private Label lblFormula;
        private GroupBox grpConvergence;
        private TextBox txtGResult;
        private Label lblGResult;
        private Label lblFPPX;
        private TextBox txtFPPX;
        private TextBox txtFPX;
        private Label lblFPX;
        private TextBox txtFX;
        private Label lblFX;
        private TextBox txtInitialValue;
        private Label lblInitialValue;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Button btnLoadSample;
        private PictureBox pictureBox3;
    }
}
