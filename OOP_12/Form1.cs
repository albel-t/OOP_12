using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace OOP_12
{
    public partial class Form1 : Form
    {
        private string currentFilePath1 = "";
        private string currentFilePath2 = "";

        public Form1()
        {
            InitializeComponent();
            this.buttonTask1.Click += new EventHandler(buttonTask1_Click);
            this.buttonTask2.Click += new EventHandler(buttonTask2_Click);
            this.buttonOpen1.Click += new EventHandler(buttonOpen1_Click);
            this.buttonOpen2.Click += new EventHandler(buttonOpen2_Click);
        }

        // Открытие файла для первого RichTextBox
        private void buttonOpen1_Click(object sender, EventArgs e)
        {
            openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            openFileDialog1.Title = "Выберите текстовый файл для первого окна";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                currentFilePath1 = openFileDialog1.FileName;
                try
                {
                    string content = File.ReadAllText(currentFilePath1, Encoding.Default);
                    richTextBoxTextFile1.Text = content;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при открытии файла: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Открытие файла для второго RichTextBox
        private void buttonOpen2_Click(object sender, EventArgs e)
        {
            openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            openFileDialog1.Title = "Выберите текстовый файл для второго окна";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                currentFilePath2 = openFileDialog1.FileName;
                try
                {
                    string content = File.ReadAllText(currentFilePath2, Encoding.Default);
                    richTextBoxTextFile2.Text = content;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при открытии файла: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Задача 1: Вычислить длину файла в байтах и сохранить ее в конце файла
        private void buttonTask1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath1))
            {
                MessageBox.Show("Сначала откройте первый файл!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Получаем размер файла в байтах
                FileInfo fileInfo = new FileInfo(currentFilePath1);
                long fileSizeInBytes = fileInfo.Length;

                // Добавляем информацию о размере в конец файла
                string sizeInfo = $"\n\n[Длина файла в байтах: {fileSizeInBytes}]";
                File.AppendAllText(currentFilePath1, sizeInfo, Encoding.Default);

                // Обновляем содержимое в RichTextBox
                string updatedContent = File.ReadAllText(currentFilePath1, Encoding.Default);
                richTextBoxTextFile1.Text = updatedContent;

                MessageBox.Show($"Размер файла: {fileSizeInBytes} байт\nИнформация добавлена в конец файла.",
                    "Задача 1 выполнена", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выполнении задачи: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Задача 2: Поменять самую длинную строку первого файла с самой короткой строкой второго файла
        private void buttonTask2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath1) || string.IsNullOrEmpty(currentFilePath2))
            {
                MessageBox.Show("Сначала откройте оба файла!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Читаем строки из обоих файлов
                string[] lines1 = File.ReadAllLines(currentFilePath1, Encoding.Default);
                string[] lines2 = File.ReadAllLines(currentFilePath2, Encoding.Default);

                if (lines1.Length == 0 || lines2.Length == 0)
                {
                    MessageBox.Show("Файлы не должны быть пустыми!", "Предупреждение",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Находим самую длинную строку в первом файле
                int longestIndex1 = 0;
                int longestLength1 = lines1[0].Length;
                for (int i = 1; i < lines1.Length; i++)
                {
                    if (lines1[i].Length > longestLength1)
                    {
                        longestLength1 = lines1[i].Length;
                        longestIndex1 = i;
                    }
                }

                // Находим самую короткую строку во втором файле
                int shortestIndex2 = 0;
                int shortestLength2 = lines2[0].Length;
                for (int i = 1; i < lines2.Length; i++)
                {
                    if (lines2[i].Length < shortestLength2)
                    {
                        shortestLength2 = lines2[i].Length;
                        shortestIndex2 = i;
                    }
                }

                // Меняем строки местами
                string tempLine = lines1[longestIndex1];
                lines1[longestIndex1] = lines2[shortestIndex2];
                lines2[shortestIndex2] = tempLine;

                // Записываем изменения обратно в файлы
                File.WriteAllLines(currentFilePath1, lines1, Encoding.Default);
                File.WriteAllLines(currentFilePath2, lines2, Encoding.Default);

                // Обновляем содержимое в RichTextBox
                richTextBoxTextFile1.Text = File.ReadAllText(currentFilePath1, Encoding.Default);
                richTextBoxTextFile2.Text = File.ReadAllText(currentFilePath2, Encoding.Default);

                MessageBox.Show($"Самая длинная строка первого файла (длина: {longestLength1}) " +
                    $"поменяна с самой короткой строкой второго файла (длина: {shortestLength2})\n" +
                    $"Файлы успешно обновлены!", "Задача 2 выполнена",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выполнении задачи: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}