using ELaboTech.Models;
using Microsoft.EntityFrameworkCore;

namespace ELaboTech
{
    public partial class MainForm : Form
    {
        private ELaboTechContext? _dbContext;

        public MainForm() => InitializeComponent();

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            _dbContext = new ELaboTechContext();
            _dbContext.CalculateResults.Load();
            calculateResultBindingSource.DataSource = _dbContext.CalculateResults.Local.ToBindingList();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            try
            {
                double m1 = Convert.ToDouble(m1TextBox.Text);
                double m2 = Convert.ToDouble(m2TextBox.Text);
                double v = Convert.ToDouble(vTextBox.Text);

                double x = ((m2 - m1) * 100.0) / v;
                bool hasPollution = m2 - m1 < 0.0002;

                var calculateResult = new CalculateResult
                {
                    MassBeforePassingGas = m1,
                    MassAfterPassingGas = m2,
                    GasVolume = v,
                    Result = x,
                    Pollution = hasPollution
                };

                _dbContext?.CalculateResults.Add(calculateResult);
                _dbContext?.SaveChanges();

                resultLabel.Visible = true;
                resultLabel.ForeColor = Color.Black;
                resultLabel.Text = "Результат: " + x + "\n" + (hasPollution ? "Загрязнения обнаружены" : "Загрязнения не обнаружены");
            }
            catch (FormatException ex)
            {
                resultLabel.Visible = true;
                resultLabel.ForeColor = Color.Red;
                resultLabel.Text = "Ошибка: проверьте введенные данные.";
            }
        }

        private void calculateResultGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 4)
            {
                bool originalValue = (bool)e.Value;

                e.Value = originalValue ? "Обнаружено" : "Не обнаружено";
                e.FormattingApplied = true;
            }
        }
    }
}
