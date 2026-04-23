using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reyes_201NS_LABACT3CDBS_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnEvaluate.Click += BtnEvaluate_Click;
            btnReset.Click += BtnReset_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void BtnEvaluate_Click(object sender, EventArgs e)
        {
            EvaluateAndDisplay();
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void EvaluateAndDisplay()
        {
            if (!ValidateInputs())
            {
                return;
            }

            double budget = double.Parse(txtBudget.Text.Trim());
            double cost = double.Parse(txtCost.Text.Trim());
            int importance = int.Parse(txtImportance.Text.Trim());
            string urgency = cmbUrgency.SelectedItem.ToString();
            string riskSelection = cmbRisk.SelectedItem.ToString();

            string affordability = CheckAffordability(budget, cost);
            double priority = ComputePriority(importance, urgency);
            string risk = EvaluateRisk(riskSelection);
            string decision = GenerateDecision(affordability, priority, risk);
            string explanation = GenerateExplanation(decision);

            DisplayResult(affordability, priority, risk, decision, explanation);
        }

        private bool ValidateInputs()
        {
            if (IsEmpty(txtBudget.Text) || IsEmpty(txtCost.Text) || IsEmpty(txtImportance.Text))
            {
                MessageBox.Show("Please fill in all numeric fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!IsNumeric(txtBudget.Text) || !IsNumeric(txtCost.Text) || !IsNumeric(txtImportance.Text))
            {
                MessageBox.Show("Budget, Cost, and Importance must be numeric.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            int importance;
            if (!int.TryParse(txtImportance.Text.Trim(), out importance) || importance < 1 || importance > 10)
            {
                MessageBox.Show("Importance must be between 1 and 10.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbUrgency.SelectedItem == null || cmbRisk.SelectedItem == null)
            {
                MessageBox.Show("Please select urgency and risk level.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool IsEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        private bool IsNumeric(string input)
        {
            double value;
            return double.TryParse(input, out value);
        }

        private string CheckAffordability(double budget, double cost)
        {
            if (budget <= 0 || cost <= 0)
            {
                return "Critical";
            }

            if (budget >= cost)
            {
                return "Affordable";
            }

            if (budget >= cost * 0.8)
            {
                return "Not Affordable";
            }

            return "Critical";
        }

        private double ComputePriority(int importance, string urgency)
        {
            int urgencyValue;

            if (urgency == "High")
            {
                urgencyValue = 3;
            }
            else if (urgency == "Medium")
            {
                urgencyValue = 2;
            }
            else
            {
                urgencyValue = 1;
            }

            return importance * urgencyValue;
        }

        private string EvaluateRisk(string riskLevel)
        {
            if (riskLevel == "High")
            {
                return "High Risk";
            }

            if (riskLevel == "Medium")
            {
                return "Moderate";
            }

            return "Safe";
        }

        private string GenerateDecision(string affordability, double priority, string risk)
        {
            if (affordability == "Critical")
            {
                return "Avoid";
            }

            if (affordability == "Not Affordable" && risk == "High Risk")
            {
                return "Avoid";
            }

            if (priority >= 20 && risk != "High Risk")
            {
                return "Proceed";
            }

            if (priority >= 12 && risk == "Moderate")
            {
                return "Proceed with Caution";
            }

            return "Reconsider";
        }

        private string GenerateExplanation(string decision)
        {
            if (decision == "Proceed")
            {
                return "The decision is affordable, important, and carries acceptable risk.";
            }

            if (decision == "Proceed with Caution")
            {
                return "The decision has moderate risk or affordability concerns, so proceed carefully.";
            }

            if (decision == "Avoid")
            {
                return "The decision is financially critical or too risky to proceed.";
            }

            return "The decision is not strong enough to justify moving forward.";
        }

        private void DisplayResult(string affordability, double priority, string risk, string decision, string explanation)
        {
            txtAffordability.Text = affordability;
            txtPriorityScore.Text = priority.ToString("0.##");
            txtRiskLevel.Text = risk;
            txtDecision.Text = decision;
            txtExplanation.Text = explanation;
        }

        private void ResetForm()
        {
            txtBudget.Clear();
            txtCost.Clear();
            txtImportance.Clear();
            cmbUrgency.SelectedIndex = -1;
            cmbRisk.SelectedIndex = -1;
            txtAffordability.Clear();
            txtPriorityScore.Clear();
            txtRiskLevel.Clear();
            txtDecision.Clear();
            txtExplanation.Clear();
            txtBudget.Focus();
        }
    }
}
