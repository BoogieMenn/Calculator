using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;


namespace Calculator
{
    public partial class Form1 : Form
    {
        // ОСНОВНЫЕ ПЕРЕМЕННЫЕ СОСТОЯНИЯ КАЛЬКУЛЯТОРА
        private double firstNumber = 0;          // Первое число для операции
        private double secondNumber = 0;         // Второе число для операции
        private double memory = 0;               // Память для сохранения результатов
        private string operation = "";           // Текущая математическая операция
        private bool isOperationPressed = false; // Флаг нажатия операции
        private bool isResultShown = false;      // Флаг отображения результата
        private bool isDarkTheme = false;        // Флаг темной темы

        private void textBoxDisplay_TextChanged(object sender, EventArgs e)
        {
            // Можно  добавить дополнительную логику
        }

        // ЦВЕТОВЫЕ СХЕМЫ ДЛЯ ТЕМНОЙ И СВЕТЛОЙ ТЕМ
        private readonly Color lightBackground = Color.White;
        private readonly Color lightForeground = Color.Black;
        private readonly Color darkBackground = Color.FromArgb(45, 45, 45);
        private readonly Color darkForeground = Color.White;
        private readonly Color darkButtonBackground = Color.FromArgb(60, 60, 60);

        // КОНСТРУКТОР ФОРМЫ
        public Form1()
        {
            InitializeComponent();
            ConfigureTextBox(); // Настраиваем поле TextBox при запуске
            UpdateDisplay();    // Инициализируем отображение
        }

        // НАСТРОЙКА МНОГОСТРОЧНОГО TEXTBOX
        private void ConfigureTextBox()
        {
            // Устанавливаем свойства для многострочного отображения
            textBoxDisplay.Multiline = true;          // Включаем многострочный режим
            textBoxDisplay.ScrollBars = ScrollBars.Vertical; // Добавляем вертикальную прокрутку
            textBoxDisplay.WordWrap = true;           // Включаем перенос слов
            textBoxDisplay.AcceptsReturn = false;     // Отключаем перенос по Enter
            textBoxDisplay.ReadOnly = true;           // Запрещаем прямое редактирование
            textBoxDisplay.Font = new Font("Microsoft Sans Serif", 15); // Задаем шрифт
        }

        // АВТОМАТИЧЕСКОЕ ИЗМЕНЕНИЕ РАЗМЕРА ПОЛЯ TEXTBOX ПОД СОДЕРЖИМОЕ
        private void AutoResizeTextBox()
        {
            
            using (Graphics g = textBoxDisplay.CreateGraphics())
            {
                // Измеряем размер текста с текущими настройками шрифта
                SizeF textSize = g.MeasureString(textBoxDisplay.Text, textBoxDisplay.Font,
                                               textBoxDisplay.Width - 15); // Учитываем отступы

                // Вычисляем необходимое количество строк
                int requiredHeight = (int)textSize.Height + 10; // Добавляем отступ

                // Ограничиваем минимальную и максимальную высоту
                requiredHeight = Math.Max(40, Math.Min(200, requiredHeight));

                // Устанавливаем новую высоту
                textBoxDisplay.Height = requiredHeight;
            }
        }

        // ОБНОВЛЕНИЕ ОТОБРАЖЕНИЯ В МНОГОСТРОЧНОМ РЕЖИМЕ
        private void UpdateDisplay()
        {
            try
            {
                // ФОРМИРУЕМ ПОЛНОЕ ОТОБРАЖЕНИЕ
                string displayText = "";

                // Если есть операция, показываем полное выражение
                if (!string.IsNullOrEmpty(operation))
                {
                    displayText += $"{firstNumber} {operation}" + Environment.NewLine;
                    displayText += "────────────" + Environment.NewLine;
                }

                // Всегда добавляем текущее число
                displayText += GetCurrentNumber();

                // Устанавливаем текст и автоматически изменяем размер
                textBoxDisplay.Text = displayText;
                AutoResizeTextBox();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка обновления дисплея: {ex.Message}");
            }
        }

        // ПОЛУЧЕНИЕ ТЕКУЩЕГО ЧИСЛА ИЗ ПОЛЯ TEXTBOX
        private string GetCurrentNumber()
        {
            if (string.IsNullOrEmpty(textBoxDisplay.Text))
                return "0";

            // Разделяем текст на строки и берем последнюю непустую строку
            string[] lines = textBoxDisplay.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

            if (lines.Length == 0)
                return "0";

            // Возвращаем последнюю строку (текущее число)
            string lastLine = lines[lines.Length - 1];

            // Если последняя строка содержит разделительную линию, возвращаем "0"
            if (lastLine.Contains("─") || string.IsNullOrEmpty(lastLine))
                return "0";

            return lastLine;
        }

        // ОБНОВЛЕНИЕ ПОСЛЕДНЕЙ СТРОКИ
        private void UpdateLastLine(string newContent)
        {
            string[] lines = textBoxDisplay.Lines;

            if (lines.Length == 0)
            {
                textBoxDisplay.Text = newContent;
                return;
            }

            // Заменяем только последнюю строку
            lines[lines.Length - 1] = newContent;
            textBoxDisplay.Lines = lines;
        }

        // ОБРАБОТЧИКИ ДЛЯ ЦИФРОВЫХ КНОПОК (0-9)
        private void button0_Click(object sender, EventArgs e) => AddNumberToDisplay("0");
        private void button1_Click(object sender, EventArgs e) => AddNumberToDisplay("1");
        private void button2_Click(object sender, EventArgs e) => AddNumberToDisplay("2");
        private void button3_Click(object sender, EventArgs e) => AddNumberToDisplay("3");
        private void button4_Click(object sender, EventArgs e) => AddNumberToDisplay("4");
        private void button5_Click(object sender, EventArgs e) => AddNumberToDisplay("5");
        private void button6_Click(object sender, EventArgs e) => AddNumberToDisplay("6");
        private void button7_Click(object sender, EventArgs e) => AddNumberToDisplay("7");
        private void button8_Click(object sender, EventArgs e) => AddNumberToDisplay("8");
        private void button9_Click(object sender, EventArgs e) => AddNumberToDisplay("9");

        // ДОБАВЛЕНИЕ ЦИФРЫ НА ДИСПЛЕЙ
        private void AddNumberToDisplay(string number)
        {
            try
            {
                string currentNumber = GetCurrentNumber();

                // Если показывается результат или было нажатие операции, начинаем новое число
                if (currentNumber == "0" || isOperationPressed || isResultShown)
                {
                    textBoxDisplay.Text = number;
                    isOperationPressed = false;
                    isResultShown = false;
                }
                else
                {
                    // Добавляем цифру к текущему числу
                    string newNumber = currentNumber + number;
                    UpdateLastLine(newNumber);
                }

                UpdateDisplay();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка ввода: {ex.Message}");
            }
        }

        // КНОПКА ИЗМЕНЕНИЯ ЗНАКА (ОТРИЦАТЕЛЬНЫЕ ЧИСЛА)
        private void buttonSign_Click(object sender, EventArgs e)
        {
            try
            {
                string currentNumber = GetCurrentNumber();

                if (currentNumber != "0" && !string.IsNullOrEmpty(currentNumber))
                {
                    string newNumber;

                    // Меняем знак числа
                    if (currentNumber.StartsWith("-"))
                    {
                        newNumber = currentNumber.Substring(1);
                    }
                    else
                    {
                        newNumber = "-" + currentNumber;
                    }

                    UpdateLastLine(newNumber);
                    UpdateDisplay();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка смены знака: {ex.Message}");
            }
        }

        // ОБРАБОТЧИКИ ДЛЯ МАТЕМАТИЧЕСКИХ ОПЕРАЦИЙ
        private void buttonAdd_Click(object sender, EventArgs e) => SetOperation("+");
        private void buttonSubtract_Click(object sender, EventArgs e) => SetOperation("-");
        private void buttonMultiply_Click(object sender, EventArgs e) => SetOperation("×");
        private void buttonDivide_Click(object sender, EventArgs e) => SetOperation("÷");

        // УСТАНОВКА ОПЕРАЦИИ И СОХРАНЕНИЕ ПЕРВОГО ЧИСЛА
        private void SetOperation(string op)
        {
            try
            {
                if (!isOperationPressed)
                {
                    // Сохраняем текущее число как первое число
                    firstNumber = double.Parse(GetCurrentNumber());
                    operation = op;
                    isOperationPressed = true;
                    isResultShown = false;
                    UpdateDisplay();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка установки операции: {ex.Message}");
            }
        }

        // КНОПКА РАВНО - ВЫПОЛНЕНИЕ ВЫЧИСЛЕНИЙ
        private void buttonEquals_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(operation) && !isOperationPressed)
                {
                    // Получаем второе число из текущего отображения
                    secondNumber = double.Parse(GetCurrentNumber());

                    double result = 0;
                    bool error = false;
                    string errorMessage = "";

                    // ВЫПОЛНЯЕМ МАТЕМАТИЧЕСКУЮ ОПЕРАЦИЮ
                    switch (operation)
                    {
                        case "+":
                            result = firstNumber + secondNumber;
                            break;
                        case "-":
                            result = firstNumber - secondNumber;
                            break;
                        case "×":
                            result = firstNumber * secondNumber;
                            break;
                        case "÷":
                            if (secondNumber != 0)
                                result = firstNumber / secondNumber;
                            else
                            {
                                error = true;
                                errorMessage = "Делить на ноль нельзя!";
                            }
                            break;
                    }

                    if (error)
                    {
                        ShowError(errorMessage);
                    }
                    else
                    {
                        // Обновляем дисплей с результатом
                        textBoxDisplay.Text = $"{firstNumber} {operation} {secondNumber}" +
                                             Environment.NewLine + "────────────" +
                                             Environment.NewLine + result.ToString();

                        memory = result; // Сохраняем результат в память
                        isResultShown = true;
                        operation = ""; // Сбрасываем операцию после вычисления
                        AutoResizeTextBox();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка вычисления: {ex.Message}");
            }
        }

        // КНОПКА ОЧИСТКИ - ПОЛНЫЙ СБРОС КАЛЬКУЛЯТОРА
        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxDisplay.Text = "0";
            firstNumber = 0;
            secondNumber = 0;
            operation = "";
            isOperationPressed = false;
            isResultShown = false;
            AutoResizeTextBox();
        }

        // КНОПКА ТОЧКИ - ДОБАВЛЕНИЕ ДРОБНОЙ ЧАСТИ
        private void buttonDecimal_Click(object sender, EventArgs e)
        {
            try
            {
                string currentNumber = GetCurrentNumber();

                // Проверяем, что точка еще не добавлена
                if (!currentNumber.Contains("."))
                {
                    UpdateLastLine(currentNumber + ","); // Ставим здесь запятую иначе приложение не сможет создать дробную часть!
                    UpdateDisplay();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка ввода точки: {ex.Message}");
            }
        }

        // СОХРАНЕНИЕ РЕЗУЛЬТАТА В ФАЙЛ
        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                    saveFileDialog.Title = "Сохранить результат";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllText(saveFileDialog.FileName, textBoxDisplay.Text);
                        MessageBox.Show("Результат успешно сохранен!", "Сохранение",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }

        // ЗАГРУЗКА РЕЗУЛЬТАТА ИЗ ФАЙЛА
        private void buttonLoad_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                    openFileDialog.Title = "Загрузить результат";

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string content = File.ReadAllText(openFileDialog.FileName);
                        textBoxDisplay.Text = content;

                        // Пытаемся извлечь число из последней строки для памяти
                        string[] lines = content.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                        if (lines.Length > 0 && double.TryParse(lines[lines.Length - 1], out double loadedNumber))
                        {
                            memory = loadedNumber;
                        }

                        AutoResizeTextBox();
                        MessageBox.Show("Результат успешно загружен!", "Загрузка",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка загрузки: {ex.Message}");
            }
        }

        // ИСПОЛЬЗОВАНИЕ СОХРАНЕННОГО РЕЗУЛЬТАТА ИЗ ПАМЯТИ
        private void buttonMemory_Click(object sender, EventArgs e)
        {
            textBoxDisplay.Text = memory.ToString();
            isOperationPressed = false;
            isResultShown = false;
            operation = "";
            AutoResizeTextBox();
        }

        // ПЕРЕКЛЮЧЕНИЕ ТЕМНОЙ ТЕМЫ
        private void buttonTheme_Click(object sender, EventArgs e)
        {
            isDarkTheme = !isDarkTheme;
            ApplyTheme();
        }

        // ПРИМЕНЕНИЕ ЦВЕТОВОЙ ТЕМЫ
        private void ApplyTheme()
        {
            if (isDarkTheme)
            {
                // ТЕМНАЯ ТЕМА
                this.BackColor = darkBackground;
                this.ForeColor = darkForeground;
                textBoxDisplay.BackColor = darkBackground;
                textBoxDisplay.ForeColor = darkForeground;

                foreach (Control control in this.Controls)
                {
                    if (control is Button button)
                    {
                        button.BackColor = darkButtonBackground;
                        button.ForeColor = darkForeground;
                    }
                }

                buttonTheme.Text = "☀️ Светлая тема";
            }
            else
            {
                // СВЕТЛАЯ ТЕМА
                this.BackColor = lightBackground;
                this.ForeColor = lightForeground;
                textBoxDisplay.BackColor = lightBackground;
                textBoxDisplay.ForeColor = lightForeground;

                foreach (Control control in this.Controls)
                {
                    if (control is Button button)
                    {
                        button.BackColor = SystemColors.Control;
                        button.ForeColor = lightForeground;
                    }
                }

                buttonTheme.Text = "🌙 Темная тема";
            }
        }

        // ОБРАБОТКА И ОТОБРАЖЕНИЕ ОШИБОК
        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            buttonClear_Click(null, null);
        }

        // ОБРАБОТКА ИЗМЕНЕНИЯ РАЗМЕРА ФОРМЫ
        private void Form1_Resize(object sender, EventArgs e)
        {
            // При изменении размера формы также обновляем размер TextBox
            AutoResizeTextBox();
        }
    }
}