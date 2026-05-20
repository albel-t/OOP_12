namespace OOP_12
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.richTextBoxTextFile1 = new System.Windows.Forms.RichTextBox();
            this.richTextBoxTextFile2 = new System.Windows.Forms.RichTextBox();
            this.buttonTask1 = new System.Windows.Forms.Button();
            this.buttonTask2 = new System.Windows.Forms.Button();
            this.buttonOpen1 = new System.Windows.Forms.Button();
            this.buttonOpen2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // richTextBoxTextFile1
            // 
            this.richTextBoxTextFile1.Location = new System.Drawing.Point(505, 46);
            this.richTextBoxTextFile1.Name = "richTextBoxTextFile1";
            this.richTextBoxTextFile1.Size = new System.Drawing.Size(283, 392);
            this.richTextBoxTextFile1.TabIndex = 0;
            this.richTextBoxTextFile1.Text = "";
            // 
            // richTextBoxTextFile2
            // 
            this.richTextBoxTextFile2.Location = new System.Drawing.Point(222, 46);
            this.richTextBoxTextFile2.Name = "richTextBoxTextFile2";
            this.richTextBoxTextFile2.Size = new System.Drawing.Size(277, 392);
            this.richTextBoxTextFile2.TabIndex = 1;
            this.richTextBoxTextFile2.Text = "";
            // 
            // buttonTask1
            // 
            this.buttonTask1.Location = new System.Drawing.Point(86, 72);
            this.buttonTask1.Name = "buttonTask1";
            this.buttonTask1.Size = new System.Drawing.Size(75, 23);
            this.buttonTask1.TabIndex = 2;
            this.buttonTask1.Text = "Task1";
            this.buttonTask1.UseVisualStyleBackColor = true;
            // 
            // buttonTask2
            // 
            this.buttonTask2.Location = new System.Drawing.Point(86, 133);
            this.buttonTask2.Name = "buttonTask2";
            this.buttonTask2.Size = new System.Drawing.Size(75, 23);
            this.buttonTask2.TabIndex = 3;
            this.buttonTask2.Text = "Task2";
            this.buttonTask2.UseVisualStyleBackColor = true;
            // 
            // buttonOpen1
            // 
            this.buttonOpen1.Location = new System.Drawing.Point(31, 363);
            this.buttonOpen1.Name = "buttonOpen1";
            this.buttonOpen1.Size = new System.Drawing.Size(75, 23);
            this.buttonOpen1.TabIndex = 4;
            this.buttonOpen1.Text = "Open1";
            this.buttonOpen1.UseVisualStyleBackColor = true;
            // 
            // buttonOpen2
            // 
            this.buttonOpen2.Location = new System.Drawing.Point(123, 363);
            this.buttonOpen2.Name = "buttonOpen2";
            this.buttonOpen2.Size = new System.Drawing.Size(75, 23);
            this.buttonOpen2.TabIndex = 5;
            this.buttonOpen2.Text = "Open2";
            this.buttonOpen2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonOpen2);
            this.Controls.Add(this.buttonOpen1);
            this.Controls.Add(this.buttonTask2);
            this.Controls.Add(this.buttonTask1);
            this.Controls.Add(this.richTextBoxTextFile2);
            this.Controls.Add(this.richTextBoxTextFile1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.RichTextBox richTextBoxTextFile1;
        private System.Windows.Forms.RichTextBox richTextBoxTextFile2;
        private System.Windows.Forms.Button buttonTask1;
        private System.Windows.Forms.Button buttonTask2;
        private System.Windows.Forms.Button buttonOpen1;
        private System.Windows.Forms.Button buttonOpen2;
    }
}

