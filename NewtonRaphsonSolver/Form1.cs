using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using AngouriMath;

namespace NewtonRaphsonSolver
{
    public partial class Form1 : Form
    {
        private const int MaxIterations = 100;
        private const string Digits = "⁰¹²³⁴⁵⁶⁷⁸⁹";

        private string variable = "x";
        private string prefix = "f( ) = ";
        private string lastText = "f( ) = ";
        private bool updating;

        public Form1()
        {
            InitializeComponent();

            btnCalculate.Click += btnCalculate_Click;
            btnClear.Click += btnClear_Click;
            txtFunction.TextChanged += txtFunction_TextChanged;
            txtFunction.Leave += txtFunction_Leave;
            AcceptButton = btnCalculate;   // Enter key = Calculate
            btnLoadSample.Click += btnLoadSample_Click;

            ClearAll();
        }

        // ---------- Events ----------

        private void btnCalculate_Click(object? sender, EventArgs e)
        {
            ClearResults();
            try
            {
                Solve();
            }
            catch (Exception ex)
            {
                ShowError("Could not solve. Check the function (example: x^3 - x - 1).\n\n" + ex.Message);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e) => ClearAll();

        // Keeps "f(x) = " from being deleted
        private void txtFunction_TextChanged(object? sender, EventArgs e)
        {
            if (updating) return;

            if (txtFunction.Text.StartsWith(prefix))
            {
                lastText = txtFunction.Text;
                return;
            }

            SetFunctionText(lastText);
        }

        // Shows x^2 as x² and renames the labels when you leave the box
        private void txtFunction_Leave(object? sender, EventArgs e)
        {
            string body = Body();
            if (body.Length == 0) return;

            try
            {
                Entity f = Plain(body);
                var names = f.Vars.Select(v => v.Name).ToList();
                if (names.Count == 1 && names[0].Length == 1)
                    SetVariable(names[0]);
                SetFunctionText(prefix + Pretty(body));
            }
            catch
            {
                // Incomplete input: the error is shown when Calculate is pressed
            }
        }

        private void grpIteration_Enter(object sender, EventArgs e)
        {
        }

        // ---------- Solver ----------

        private void Solve()
        {
            string body = Body();
            if (body.Length == 0) { ShowError("Enter a function."); return; }

            Entity f = Plain(body);
            var names = f.Vars.Select(v => v.Name).ToList();
            if (names.Count != 1 || names[0].Length != 1)
            {
                ShowError("The function must use exactly one single-letter variable.");
                return;
            }
            SetVariable(names[0]);
            SetFunctionText(prefix + Pretty(body));

            if (!TryRead(txtInitialValue, out double x0))
            {
                ShowError("Enter a valid initial value.");
                return;
            }
            if (!TryRead(txtEa, out double tolerance) || tolerance < 0)
            {
                ShowError("Enter a valid stopping error (example: 0.000001).");
                return;
            }

            // Derivatives
            Entity d1 = f.Differentiate(variable);
            Entity d2 = d1.Differentiate(variable);
            txtFirstDerivative.Text = Pretty(d1.Simplify().ToString());
            txtSecondDerivative.Text = Pretty(d2.Simplify().ToString());

            Func<double, double> F = f.Compile<double, double>(variable);
            Func<double, double> F1 = d1.Compile<double, double>(variable);
            Func<double, double> F2 = d2.Compile<double, double>(variable);

            // Convergence test at the initial value
            x0 = R(x0);
            double fx = R(F(x0)), fpx = R(F1(x0)), fppx = R(F2(x0));
            txtFX.Text = Show(fx);
            txtFPX.Text = Show(fpx);
            txtFPPX.Text = Show(fppx);

            if (!double.IsFinite(fx) || !double.IsFinite(fpx) || !double.IsFinite(fppx))
            {
                txtGResult.Text = "Undefined at this initial value.";
                return;
            }
            if (fpx == 0)
            {
                txtGResult.Text = $"f'({variable}) = 0, choose another initial value.";
                return;
            }

            double g = R(Math.Abs(fx * fppx / (fpx * fpx)));
            if (!(g < 1))
            {
                txtGResult.Text = $"{Show(g)} ≥ 1, diverges. Try another initial value.";
                return;
            }
            txtGResult.Text = $"{Show(g)} < 1, converges.";

            Iterate(F, F1, x0, tolerance);
        }

        private void Iterate(Func<double, double> F, Func<double, double> F1,
                             double x0, double tolerance)
        {
            double previousF = 0;

            for (int k = 0; k < MaxIterations; k++)
            {
                // Round every step, the same way the spreadsheet does
                double fx = R(F(x0));
                double fpx = R(F1(x0));
                double x1 = R(x0 - fx / fpx);

                if (fpx == 0 || !double.IsFinite(x1))
                {
                    ShowError($"Diverged at iteration k = {k}: f'({variable}) is zero or the value is undefined.");
                    return;
                }

                // Ea = | |f new| - |f old| |, starting at k = 1
                double? ea = k == 0 ? null : R(Math.Abs(Math.Abs(fx) - Math.Abs(previousF)));

                dgvIterations.Rows.Add(k, Show(x0), Show(x1), Show(fx), Show(fpx),
                                       ea.HasValue ? Show(ea.Value) : "---");

                if (ea <= tolerance) return;

                previousF = fx;
                x0 = x1;
            }

            ShowError($"Stopping error not reached after {MaxIterations} iterations.");
        }

        // ---------- Helpers ----------

        private void ClearAll()
        {
            SetVariable("x");
            prefix = "f( ) = ";
            SetFunctionText(prefix);
            txtInitialValue.Clear();
            txtEa.Clear();
            ClearResults();
            ActiveControl = txtFunction;
        }

        private void ClearResults()
        {
            txtFirstDerivative.Clear();
            txtSecondDerivative.Clear();
            txtFX.Clear();
            txtFPX.Clear();
            txtFPPX.Clear();
            txtGResult.Clear();
            dgvIterations.Rows.Clear();
        }

        private void SetVariable(string name)
        {
            string body = Body();
            variable = name;
            prefix = $"f({name}) = ";
            SetFunctionText(prefix + body);

            lblFunction.Text = $"Function f({name}):";
            lblFirstDerivative.Text = $"First Derivative f'({name})";
            lblSecondDerivative.Text = $"Second Derivative f''({name})";
            lblInitialValue.Text = $"Initial Value ({name}):";
            lblFX.Text = $"f({name})";
            lblFPX.Text = $"f'({name})";
            lblFPPX.Text = $"f''({name})";
            lblGResult.Text = $"g({name}) Result";

            string upper = name.ToUpper();
            colX0.HeaderText = upper + "0";
            colX1.HeaderText = upper + "1";
            colFX0.HeaderText = $"f({upper}0)";
            colFPX0.HeaderText = $"f'({upper}0)";
        }

        // The part typed after "f(x) = "
        private string Body()
        {
            // All prefixes have the same length
            return lastText.Length >= prefix.Length ? lastText.Substring(prefix.Length).Trim() : "";
        }

        private void SetFunctionText(string text)
        {
            updating = true;
            txtFunction.Text = text;
            lastText = text;
            txtFunction.SelectionStart = text.Length;
            updating = false;
        }

        // x^2 -> x²
        private static string Pretty(string s) =>
            Regex.Replace(s, @"\s*\^\s*(\d+)(?![\d./])",
                m => new string(m.Groups[1].Value.Select(c => Digits[c - '0']).ToArray()));

        // x² -> x^(2)
        private static string Plain(string s) =>
            Regex.Replace(s, "[" + Digits + "]+",
                m => "^(" + new string(m.Value.Select(c => (char)('0' + Digits.IndexOf(c))).ToArray()) + ")");

        private static bool TryRead(TextBox box, out double value) =>
            double.TryParse(box.Text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
            && double.IsFinite(value);

        // Round to 6 decimals like Excel's ROUND (+ 0.0 avoids "-0.000000")
        private static double R(double value) =>
            Math.Round(value, 6, MidpointRounding.AwayFromZero) + 0.0;

        private static string Show(double value) => value.ToString("F6", CultureInfo.InvariantCulture);

        private void ShowError(string message) =>
            MessageBox.Show(this, message, "Newton-Raphson Solver",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private void btnLoadSample_Click(object? sender, EventArgs e)
        {
            SetVariable("x");

            SetFunctionText("f(x) = x^3 - x - 1");

            txtInitialValue.Text = "1.5";
            txtEa.Text = "0.0001";

            // Automatically calculate the sample
            btnCalculate.PerformClick();
        }
    }
}