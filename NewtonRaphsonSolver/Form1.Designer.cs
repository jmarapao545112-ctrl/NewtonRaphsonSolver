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
            mainLayout = new TableLayoutPanel();
            pnlHeader = new Panel();
            lblAppTitle = new Label();
            btnClear = new Button();
            contentLayout = new TableLayoutPanel();
            grpFunction = new GroupBox();
            grpConvergence = new GroupBox();
            grpIteration = new GroupBox();
            grpTable = new GroupBox();
            lblFunction = new Label();
            lblFirstDerivative = new Label();
            lblSecondDerivative = new Label();
            txtFunction = new TextBox();
            txtFirstDerivative = new TextBox();
            txtSecondDerivative = new TextBox();
            lblInitialValue = new Label();
            txtInitialValue = new TextBox();
            lblFX = new Label();
            txtFX = new TextBox();
            lblFPX = new Label();
            txtFPX = new TextBox();
            txtFPPX = new TextBox();
            lblFPPX = new Label();
            lblGFormula = new Label();
            lblGResult = new Label();
            txtGResult = new TextBox();
            lblFormula = new Label();
            lblFormulaDisplay = new Label();
            lblStoppingError = new Label();
            textBox1 = new TextBox();
            btnCalculate = new Button();
            dgvIterations = new DataGridView();
            colk = new DataGridViewTextBoxColumn();
            colX0 = new DataGridViewTextBoxColumn();
            colX1 = new DataGridViewTextBoxColumn();
            colFX0 = new DataGridViewTextBoxColumn();
            colFPX0 = new DataGridViewTextBoxColumn();
            colEa = new DataGridViewTextBoxColumn();
            mainLayout.SuspendLayout();
            pnlHeader.SuspendLayout();
            contentLayout.SuspendLayout();
            grpFunction.SuspendLayout();
            grpConvergence.SuspendLayout();
            grpIteration.SuspendLayout();
            grpTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIterations).BeginInit();
            SuspendLayout();
            // 
            // mainLayout
            // 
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
            mainLayout.Size = new Size(1082, 603);
            mainLayout.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnClear);
            pnlHeader.Controls.Add(lblAppTitle);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(15, 15);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(5);
            pnlHeader.Size = new Size(1052, 49);
            pnlHeader.TabIndex = 0;
            // 
            // lblAppTitle
            // 
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppTitle.ForeColor = Color.DarkSlateBlue;
            lblAppTitle.Location = new Point(8, 9);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(301, 35);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "Newton-Raphson Solver";
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear.BackColor = Color.SteelBlue;
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(957, 9);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(87, 32);
            btnClear.TabIndex = 1;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // contentLayout
            // 
            contentLayout.ColumnCount = 2;
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            contentLayout.Controls.Add(grpFunction, 0, 0);
            contentLayout.Controls.Add(grpConvergence, 0, 1);
            contentLayout.Controls.Add(grpIteration, 1, 0);
            contentLayout.Controls.Add(grpTable, 1, 1);
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.Location = new Point(15, 70);
            contentLayout.Name = "contentLayout";
            contentLayout.Padding = new Padding(5);
            contentLayout.RowCount = 2;
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            contentLayout.Size = new Size(1052, 518);
            contentLayout.TabIndex = 1;
            // 
            // grpFunction
            // 
            grpFunction.BackColor = Color.PowderBlue;
            grpFunction.Controls.Add(txtSecondDerivative);
            grpFunction.Controls.Add(txtFirstDerivative);
            grpFunction.Controls.Add(txtFunction);
            grpFunction.Controls.Add(lblSecondDerivative);
            grpFunction.Controls.Add(lblFirstDerivative);
            grpFunction.Controls.Add(lblFunction);
            grpFunction.Dock = DockStyle.Fill;
            grpFunction.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpFunction.Location = new Point(8, 8);
            grpFunction.Name = "grpFunction";
            grpFunction.Size = new Size(515, 222);
            grpFunction.TabIndex = 0;
            grpFunction.TabStop = false;
            grpFunction.Text = "Function and Derivatives";
            // 
            // grpConvergence
            // 
            grpConvergence.BackColor = SystemColors.InactiveCaption;
            grpConvergence.Controls.Add(txtGResult);
            grpConvergence.Controls.Add(lblGResult);
            grpConvergence.Controls.Add(lblGFormula);
            grpConvergence.Controls.Add(lblFPPX);
            grpConvergence.Controls.Add(txtFPPX);
            grpConvergence.Controls.Add(txtFPX);
            grpConvergence.Controls.Add(lblFPX);
            grpConvergence.Controls.Add(txtFX);
            grpConvergence.Controls.Add(lblFX);
            grpConvergence.Controls.Add(txtInitialValue);
            grpConvergence.Controls.Add(lblInitialValue);
            grpConvergence.Dock = DockStyle.Fill;
            grpConvergence.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpConvergence.Location = new Point(8, 236);
            grpConvergence.Name = "grpConvergence";
            grpConvergence.Size = new Size(515, 274);
            grpConvergence.TabIndex = 1;
            grpConvergence.TabStop = false;
            grpConvergence.Text = "Convergence Test";
            // 
            // grpIteration
            // 
            grpIteration.BackColor = Color.PowderBlue;
            grpIteration.Controls.Add(btnCalculate);
            grpIteration.Controls.Add(textBox1);
            grpIteration.Controls.Add(lblStoppingError);
            grpIteration.Controls.Add(lblFormulaDisplay);
            grpIteration.Controls.Add(lblFormula);
            grpIteration.Dock = DockStyle.Fill;
            grpIteration.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpIteration.Location = new Point(529, 8);
            grpIteration.Name = "grpIteration";
            grpIteration.Size = new Size(515, 222);
            grpIteration.TabIndex = 2;
            grpIteration.TabStop = false;
            grpIteration.Text = "Iteration Parameters";
            // 
            // grpTable
            // 
            grpTable.BackColor = SystemColors.InactiveCaption;
            grpTable.Controls.Add(dgvIterations);
            grpTable.Dock = DockStyle.Fill;
            grpTable.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpTable.Location = new Point(529, 236);
            grpTable.Name = "grpTable";
            grpTable.Size = new Size(515, 274);
            grpTable.TabIndex = 3;
            grpTable.TabStop = false;
            grpTable.Text = "Iteration Table";
            // 
            // lblFunction
            // 
            lblFunction.AutoSize = true;
            lblFunction.Location = new Point(19, 37);
            lblFunction.Name = "lblFunction";
            lblFunction.Size = new Size(100, 20);
            lblFunction.TabIndex = 0;
            lblFunction.Text = "Function f(x)";
            // 
            // lblFirstDerivative
            // 
            lblFirstDerivative.AutoSize = true;
            lblFirstDerivative.Location = new Point(19, 90);
            lblFirstDerivative.Name = "lblFirstDerivative";
            lblFirstDerivative.Size = new Size(149, 20);
            lblFirstDerivative.TabIndex = 1;
            lblFirstDerivative.Text = "First Derivative f'(x)";
            // 
            // lblSecondDerivative
            // 
            lblSecondDerivative.AutoSize = true;
            lblSecondDerivative.Location = new Point(19, 143);
            lblSecondDerivative.Name = "lblSecondDerivative";
            lblSecondDerivative.Size = new Size(172, 20);
            lblSecondDerivative.TabIndex = 2;
            lblSecondDerivative.Text = "Second Derivative f''(x)";
            // 
            // txtFunction
            // 
            txtFunction.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFunction.BackColor = Color.WhiteSmoke;
            txtFunction.Location = new Point(19, 60);
            txtFunction.Name = "txtFunction";
            txtFunction.Size = new Size(473, 27);
            txtFunction.TabIndex = 3;
            // 
            // txtFirstDerivative
            // 
            txtFirstDerivative.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFirstDerivative.BackColor = Color.WhiteSmoke;
            txtFirstDerivative.Location = new Point(19, 113);
            txtFirstDerivative.Name = "txtFirstDerivative";
            txtFirstDerivative.ReadOnly = true;
            txtFirstDerivative.Size = new Size(473, 27);
            txtFirstDerivative.TabIndex = 4;
            // 
            // txtSecondDerivative
            // 
            txtSecondDerivative.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSecondDerivative.BackColor = Color.WhiteSmoke;
            txtSecondDerivative.Location = new Point(19, 166);
            txtSecondDerivative.Name = "txtSecondDerivative";
            txtSecondDerivative.ReadOnly = true;
            txtSecondDerivative.Size = new Size(473, 27);
            txtSecondDerivative.TabIndex = 5;
            // 
            // lblInitialValue
            // 
            lblInitialValue.AutoSize = true;
            lblInitialValue.Location = new Point(19, 33);
            lblInitialValue.Name = "lblInitialValue";
            lblInitialValue.Size = new Size(119, 20);
            lblInitialValue.TabIndex = 0;
            lblInitialValue.Text = "Initial Value (x):";
            // 
            // txtInitialValue
            // 
            txtInitialValue.Location = new Point(19, 56);
            txtInitialValue.Name = "txtInitialValue";
            txtInitialValue.Size = new Size(473, 27);
            txtInitialValue.TabIndex = 1;
            // 
            // lblFX
            // 
            lblFX.AutoSize = true;
            lblFX.Location = new Point(19, 95);
            lblFX.Name = "lblFX";
            lblFX.Size = new Size(35, 20);
            lblFX.TabIndex = 2;
            lblFX.Text = "f(x)";
            // 
            // txtFX
            // 
            txtFX.Location = new Point(19, 118);
            txtFX.Name = "txtFX";
            txtFX.ReadOnly = true;
            txtFX.Size = new Size(155, 27);
            txtFX.TabIndex = 3;
            // 
            // lblFPX
            // 
            lblFPX.AutoSize = true;
            lblFPX.Location = new Point(180, 95);
            lblFPX.Name = "lblFPX";
            lblFPX.Size = new Size(39, 20);
            lblFPX.TabIndex = 4;
            lblFPX.Text = "f'(x)";
            // 
            // txtFPX
            // 
            txtFPX.Location = new Point(180, 118);
            txtFPX.Name = "txtFPX";
            txtFPX.ReadOnly = true;
            txtFPX.Size = new Size(155, 27);
            txtFPX.TabIndex = 5;
            // 
            // txtFPPX
            // 
            txtFPPX.Location = new Point(341, 118);
            txtFPPX.Name = "txtFPPX";
            txtFPPX.ReadOnly = true;
            txtFPPX.Size = new Size(155, 27);
            txtFPPX.TabIndex = 6;
            // 
            // lblFPPX
            // 
            lblFPPX.AutoSize = true;
            lblFPPX.Location = new Point(341, 95);
            lblFPPX.Name = "lblFPPX";
            lblFPPX.Size = new Size(43, 20);
            lblFPPX.TabIndex = 7;
            lblFPPX.Text = "f''(x)";
            // 
            // lblGFormula
            // 
            lblGFormula.AutoSize = true;
            lblGFormula.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGFormula.Location = new Point(113, 163);
            lblGFormula.Name = "lblGFormula";
            lblGFormula.Size = new Size(287, 25);
            lblGFormula.TabIndex = 8;
            lblGFormula.Text = "\tg(x) = | (f(x) * f''(x)) / (f'(x))^2 |";
            // 
            // lblGResult
            // 
            lblGResult.AutoSize = true;
            lblGResult.Location = new Point(19, 209);
            lblGResult.Name = "lblGResult";
            lblGResult.Size = new Size(86, 20);
            lblGResult.TabIndex = 9;
            lblGResult.Text = "\tg(x) Result";
            // 
            // txtGResult
            // 
            txtGResult.Location = new Point(19, 232);
            txtGResult.Name = "txtGResult";
            txtGResult.ReadOnly = true;
            txtGResult.Size = new Size(473, 27);
            txtGResult.TabIndex = 10;
            // 
            // lblFormula
            // 
            lblFormula.AutoSize = true;
            lblFormula.Location = new Point(67, 60);
            lblFormula.Name = "lblFormula";
            lblFormula.Size = new Size(134, 20);
            lblFormula.TabIndex = 0;
            lblFormula.Text = "Iterative Formula:";
            // 
            // lblFormulaDisplay
            // 
            lblFormulaDisplay.AutoSize = true;
            lblFormulaDisplay.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFormulaDisplay.Location = new Point(198, 56);
            lblFormulaDisplay.Name = "lblFormulaDisplay";
            lblFormulaDisplay.Size = new Size(242, 25);
            lblFormulaDisplay.TabIndex = 1;
            lblFormulaDisplay.Text = "Xk+1 = Xk - (f(Xk) / f'(Xk))";
            // 
            // lblStoppingError
            // 
            lblStoppingError.AutoSize = true;
            lblStoppingError.Location = new Point(19, 113);
            lblStoppingError.Name = "lblStoppingError";
            lblStoppingError.Size = new Size(165, 20);
            lblStoppingError.TabIndex = 2;
            lblStoppingError.Text = "Stopping Error (Ea<=)";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(19, 140);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(281, 27);
            textBox1.TabIndex = 3;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.MidnightBlue;
            btnCalculate.ForeColor = Color.White;
            btnCalculate.Location = new Point(306, 138);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(188, 29);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = false;
            // 
            // dgvIterations
            // 
            dgvIterations.AllowUserToAddRows = false;
            dgvIterations.AllowUserToDeleteRows = false;
            dgvIterations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvIterations.BackgroundColor = Color.White;
            dgvIterations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIterations.Columns.AddRange(new DataGridViewColumn[] { colk, colX0, colX1, colFX0, colFPX0, colEa });
            dgvIterations.Dock = DockStyle.Top;
            dgvIterations.Location = new Point(3, 23);
            dgvIterations.MultiSelect = false;
            dgvIterations.Name = "dgvIterations";
            dgvIterations.ReadOnly = true;
            dgvIterations.RowHeadersVisible = false;
            dgvIterations.RowHeadersWidth = 51;
            dgvIterations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIterations.Size = new Size(509, 245);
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
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1082, 603);
            Controls.Add(mainLayout);
            MinimumSize = new Size(950, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Newton-Raphson Solver";
            mainLayout.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            contentLayout.ResumeLayout(false);
            grpFunction.ResumeLayout(false);
            grpFunction.PerformLayout();
            grpConvergence.ResumeLayout(false);
            grpConvergence.PerformLayout();
            grpIteration.ResumeLayout(false);
            grpIteration.PerformLayout();
            grpTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvIterations).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel mainLayout;
        private Panel pnlHeader;
        private Label lblAppTitle;
        private Button btnClear;
        private TableLayoutPanel contentLayout;
        private GroupBox grpFunction;
        private GroupBox grpConvergence;
        private GroupBox grpIteration;
        private GroupBox grpTable;
        private TextBox txtSecondDerivative;
        private TextBox txtFirstDerivative;
        private TextBox txtFunction;
        private Label lblSecondDerivative;
        private Label lblFirstDerivative;
        private Label lblFunction;
        private Label lblFX;
        private TextBox txtInitialValue;
        private Label lblInitialValue;
        private TextBox txtFX;
        private Label lblFPX;
        private Label lblGFormula;
        private Label lblFPPX;
        private TextBox txtFPPX;
        private TextBox txtFPX;
        private TextBox txtGResult;
        private Label lblGResult;
        private Label lblFormulaDisplay;
        private Label lblFormula;
        private Button btnCalculate;
        private TextBox textBox1;
        private Label lblStoppingError;
        private DataGridView dgvIterations;
        private DataGridViewTextBoxColumn colk;
        private DataGridViewTextBoxColumn colX0;
        private DataGridViewTextBoxColumn colX1;
        private DataGridViewTextBoxColumn colFX0;
        private DataGridViewTextBoxColumn colFPX0;
        private DataGridViewTextBoxColumn colEa;
    }
}
