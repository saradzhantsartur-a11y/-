using System;
using System.Drawing;
using System.Windows.Forms;

public class Form1 : Form
{
    private Label lblPrompt;
    private Label lblResult;
    private TextBox txtSurname;
    private Button btnGreet;
    private Button btnExit;

    public Form1()
    {
        // Настройка формы
        this.Text = "Приветствие";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Size = new Size(350, 180);

        // Метка "Введите фамилию:"
        lblPrompt = new Label();
        lblPrompt.Text = "Введите фамилию:";
        lblPrompt.Location = new Point(20, 20);
        lblPrompt.AutoSize = true;

        // Поле для ввода фамилии
        txtSurname = new TextBox();
        txtSurname.Location = new Point(150, 17);
        txtSurname.Width = 150;

        // Метка для результата
        lblResult = new Label();
        lblResult.Text = "";
        lblResult.Location = new Point(20, 50);
        lblResult.AutoSize = true;

        // Кнопка "Приветствовать"
        btnGreet = new Button();
        btnGreet.Text = "Приветствовать";
        btnGreet.Location = new Point(50, 80);
        btnGreet.Size = new Size(100, 30);
        btnGreet.Click += new EventHandler(GreetButton_Click);

        // Кнопка "Выход"
        btnExit = new Button();
        btnExit.Text = "Выход";
        btnExit.Location = new Point(170, 80);
        btnExit.Size = new Size(80, 30);
        btnExit.Click += new EventHandler(ExitButton_Click);

        // Добавление элементов на форму
        this.Controls.Add(lblPrompt);
        this.Controls.Add(txtSurname);
        this.Controls.Add(lblResult);
        this.Controls.Add(btnGreet);
        this.Controls.Add(btnExit);
    }

    // Обработчик кнопки "Приветствовать"
    private void GreetButton_Click(object sender, EventArgs e)
    {
        string name = txtSurname.Text.Trim();

        if (string.IsNullOrEmpty(name))
        {
            lblResult.Text = "Введите фамилию!";
        }
        else
        {
            lblResult.Text = "Уважаемый(ая), " + name + "!";
        }
    }

    // Обработчик кнопки "Выход"
    private void ExitButton_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}