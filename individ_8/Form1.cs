using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace individ_8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private int ParseAndCalculate(string formula)
        {

            formula = new string(formula.Where(c => !char.IsWhiteSpace(c)).ToArray());

            if (Regex.IsMatch(formula, @"^\d$"))
            {
                return int.Parse(formula);
            }

            
            if (formula.StartsWith("M(") || formula.StartsWith("m("))
            {

                int commaIndex = FindTopLevelComma(formula);


                string arg1 = formula.Substring(2, commaIndex - 2);

                string arg2 = formula.Substring(commaIndex + 1, formula.Length - commaIndex -2);

                int val1 = ParseAndCalculate(arg1);
                int val2 = ParseAndCalculate(arg2);

                if (formula[0] == 'M')
                    return Math.Max(val1, val2);
                else 
                    return Math.Min(val1, val2);
            }

            throw new ArgumentException("Неверный формат формулы");
        }

        private int FindTopLevelComma(string formula)
        {
            int depth = 0;
            for (int i = 0; i < formula.Length; i++)
            {
                char c = formula[i];
                if (c == '(')
                    depth++;
                else if (c == ')')
                    depth--;
                else if (c == ',' && depth == 1) 
                {
                    return i;
                }
            }
            throw new ArgumentException("Запятая не найдена");
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                string formula = textBoxFormula.Text.Trim();
                if (string.IsNullOrEmpty(formula))
                {
                    MessageBox.Show("Введите формулу", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int result = ParseAndCalculate(formula);
                textBoxResult.Text = $"Результат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при вычислении: {ex.Message}", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxResult.Text = "Ошибка";
            }
        }
       

        private void buttonLoadFile_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Текстовые файлы|*.txt|Все файлы|*.*";
            openFileDialog1.Title = "Выберите файл с формулой";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string formula = System.IO.File.ReadAllText(openFileDialog1.FileName).Trim();
                    textBoxFormula.Text = formula;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при чтении файла: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

