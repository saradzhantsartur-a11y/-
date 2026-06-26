using System;
using System.Drawing;
using System.Windows.Forms;

public class Form1 : Form
{
    private TextBox textBox1;
    private Label label1;

    public Form1()
    {
        this.Text = "Приветствие";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Size = new Size(350, 180);

        // Метка "Введите фамилию:"
        Label labelPrompt = new Label();
        labelPrompt.Text = "Введите фамилию:";
        labelPrompt.Location = new System.Drawing.Point(20, 20);
        labelPrompt.AutoSize = true;

        // Поле для ввода
        textBox1 = new TextBox();
        textBox1.Location = new System.Drawing.Point(150, 17);
        textBox1.Width = 150;

        // Метка для результата
        label1 = new Label();
        label1.Text = "";
        label1.Location = new System.Drawing.Point(20, 50);
        label1.AutoSize = true;

        // Кнопка "Приветствовать"
        Button button1 = new Button();
        button1.Text = "Приветствовать";
        button1.Location = new System.Drawing.Point(50, 80);
        button1.Size = new System.Drawing.Size(100, 30);
        button1.Click += new EventHandler(Button1_Click);

        // Кнопка "Выход"
        Button button2 = new Button();
        button2.Text = "Выход";
        button2.Location = new System.Drawing.Point(170, 80);
        button2.Size = new System.Drawing.Size(80, 30);
        button2.Click += new EventHandler(Button2_Click);

        // Добавление элементов
        this.Controls.Add(labelPrompt);
        this.Controls.Add(textBox1);
        this.Controls.Add(label1);
        this.Controls.Add(button1);
        this.Controls.Add(button2);
    }

    private void Button1_Click(object sender, EventArgs e)
    {
        string name = textBox1.Text.Trim();
        if (string.IsNullOrEmpty(name))
        {
            label1.Text = "Введите фамилию!";
        }
        else
        {
            label1.Text = "Уважаемый(ая), " + name + "!";
        }
    }

    private void Button2_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}