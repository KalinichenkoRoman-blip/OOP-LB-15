using System;
using System.Windows.Forms;

namespace OOP_LB_15
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Варіант 9";
            this.Size = new System.Drawing.Size(800, 600);
            SetupUI();
        }

        private void SetupUI()
        {
            TabControl tabControl = new TabControl { Dock = DockStyle.Fill };
            this.Controls.Add(tabControl);

            SetupTask1(tabControl);
            SetupTask2(tabControl);
            SetupTask3(tabControl);
            SetupTask4(tabControl);
            SetupTask5(tabControl);
            SetupTask6(tabControl);
            SetupTask7(tabControl);
        }

        // Завдання 1: ln|cos(x)| / ln(1+x²)
        private void SetupTask1(TabControl tabControl)
        {
            TabPage page = new TabPage("Завдання 1");

            // Підпис "x:"
            Label lblX = new Label();
            lblX.Text = "x:";
            lblX.Location = new System.Drawing.Point(20, 20);
            lblX.AutoSize = true;
            lblX.Font = new System.Drawing.Font("Tahoma", 10);

            // Поле для введення X
            TextBox txtX = new TextBox();
            txtX.Location = new System.Drawing.Point(45, 17);
            txtX.Width = 150;
            txtX.BorderStyle = BorderStyle.Fixed3D;
            txtX.BackColor = System.Drawing.Color.White;
            txtX.ForeColor = System.Drawing.Color.Black;
            txtX.Font = new System.Drawing.Font("Tahoma", 10);

            // Кнопка обчислення
            Button btnCalc = new Button();
            btnCalc.Text = "Обчислити";
            btnCalc.Location = new System.Drawing.Point(200, 15);
            btnCalc.Size = new System.Drawing.Size(90, 26);
            btnCalc.Font = new System.Drawing.Font("Tahoma", 9);
            btnCalc.UseVisualStyleBackColor = true;

            // Поле для результату
            Label lblResult = new Label();
            lblResult.Text = "Результат: ";
            lblResult.Location = new System.Drawing.Point(20, 60);
            lblResult.Width = 600;
            lblResult.Font = new System.Drawing.Font("Tahoma", 9);

            // Додаємо всі елементи
            page.Controls.Add(lblX);
            page.Controls.Add(txtX);
            page.Controls.Add(btnCalc);
            page.Controls.Add(lblResult);

            // Обробник кліку
            btnCalc.Click += (s, e) =>
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(txtX.Text))
                    {
                        lblResult.Text = "Результат: ПОМИЛКА - введіть x";
                        return;
                    }

                    double x = Convert.ToDouble(txtX.Text);

                    if (x == 0)
                    {
                        lblResult.Text = "Результат: ПОМИЛКА - x не може дорівнювати 0";
                        return;
                    }

                    if (Math.Abs(Math.Cos(x)) < 0.000001)
                    {
                        lblResult.Text = "Результат: ПОМИЛКА - cos(x) = 0";
                        return;
                    }

                    double result = Math.Log(Math.Abs(Math.Cos(x))) / Math.Log(1 + x * x);
                    lblResult.Text = "Результат: " + result.ToString("F4");
                }
                catch
                {
                    lblResult.Text = "Результат: ПОМИЛКА - введіть число";
                }
            };

            tabControl.TabPages.Add(page);
        }
        // Завдання 2: Площа трикутника за двома сторонами і кутом
        private void SetupTask2(TabControl tabControl)
        {
            TabPage page = new TabPage("Завдання 2");

            // Підпис "a:"
            Label lblA = new Label();
            lblA.Text = "a:";
            lblA.Location = new System.Drawing.Point(20, 20);
            lblA.AutoSize = true;
            lblA.Font = new System.Drawing.Font("Tahoma", 10);

            // Поле для введення a
            TextBox txtA = new TextBox();
            txtA.Location = new System.Drawing.Point(45, 17);
            txtA.Width = 80;
            txtA.BorderStyle = BorderStyle.Fixed3D;
            txtA.BackColor = System.Drawing.Color.White;
            txtA.ForeColor = System.Drawing.Color.Black;
            txtA.Font = new System.Drawing.Font("Tahoma", 10);

            // Підпис "b:"
            Label lblB = new Label();
            lblB.Text = "b:";
            lblB.Location = new System.Drawing.Point(140, 20);
            lblB.AutoSize = true;
            lblB.Font = new System.Drawing.Font("Tahoma", 10);

            // Поле для введення b
            TextBox txtB = new TextBox();
            txtB.Location = new System.Drawing.Point(165, 17);
            txtB.Width = 80;
            txtB.BorderStyle = BorderStyle.Fixed3D;
            txtB.BackColor = System.Drawing.Color.White;
            txtB.ForeColor = System.Drawing.Color.Black;
            txtB.Font = new System.Drawing.Font("Tahoma", 10);

            // Підпис "кут γ:"
            Label lblGamma = new Label();
            lblGamma.Text = "кут γ°:";
            lblGamma.Location = new System.Drawing.Point(260, 20);
            lblGamma.AutoSize = true;
            lblGamma.Font = new System.Drawing.Font("Tahoma", 10);

            // Поле для введення кута
            TextBox txtGamma = new TextBox();
            txtGamma.Location = new System.Drawing.Point(320, 17);
            txtGamma.Width = 70;
            txtGamma.BorderStyle = BorderStyle.Fixed3D;
            txtGamma.BackColor = System.Drawing.Color.White;
            txtGamma.ForeColor = System.Drawing.Color.Black;
            txtGamma.Font = new System.Drawing.Font("Tahoma", 10);

            // Кнопка обчислення
            Button btnCalc = new Button();
            btnCalc.Text = "Обчислити";
            btnCalc.Location = new System.Drawing.Point(410, 15);
            btnCalc.Size = new System.Drawing.Size(90, 26);
            btnCalc.Font = new System.Drawing.Font("Tahoma", 9);
            btnCalc.UseVisualStyleBackColor = true;

            // Поле для результату
            Label lblResult = new Label();
            lblResult.Text = "Площа: ";
            lblResult.Location = new System.Drawing.Point(20, 60);
            lblResult.Width = 600;
            lblResult.Font = new System.Drawing.Font("Tahoma", 9);

            // Додаємо всі елементи
            page.Controls.Add(lblA);
            page.Controls.Add(txtA);
            page.Controls.Add(lblB);
            page.Controls.Add(txtB);
            page.Controls.Add(lblGamma);
            page.Controls.Add(txtGamma);
            page.Controls.Add(btnCalc);
            page.Controls.Add(lblResult);

            // Обробник кліку
            btnCalc.Click += (s, e) =>
            {
                try
                {
                    // Перевірка на порожні поля
                    if (string.IsNullOrWhiteSpace(txtA.Text) ||
                        string.IsNullOrWhiteSpace(txtB.Text) ||
                        string.IsNullOrWhiteSpace(txtGamma.Text))
                    {
                        lblResult.Text = "Площа: ПОМИЛКА - заповніть всі поля";
                        return;
                    }

                    // Конвертація
                    double a = Convert.ToDouble(txtA.Text);
                    double b = Convert.ToDouble(txtB.Text);
                    double gammaDeg = Convert.ToDouble(txtGamma.Text);

                    // Перевірка на додатні сторони
                    if (a <= 0 || b <= 0)
                    {
                        lblResult.Text = "Площа: ПОМИЛКА - сторони мають бути додатними";
                        return;
                    }

                    // Перевірка кута
                    if (gammaDeg <= 0 || gammaDeg >= 180)
                    {
                        lblResult.Text = "Площа: ПОМИЛКА - кут має бути між 0° та 180°";
                        return;
                    }

                    // Обчислення
                    double gammaRad = gammaDeg * Math.PI / 180.0;
                    double area = 0.5 * a * b * Math.Sin(gammaRad);

                    // Виведення результату
                    lblResult.Text = "Площа: " + area.ToString("F4") + " кв. од.";
                }
                catch (FormatException)
                {
                    lblResult.Text = "Площа: ПОМИЛКА - введіть числа (використовуйте кому для дробів)";
                }
                catch
                {
                    lblResult.Text = "Площа: ПОМИЛКА введення";
                }
            };

            tabControl.TabPages.Add(page);
        }

        // Завдання 3: Перевірка подібності прямокутних трикутників
        private void SetupTask3(TabControl tabControl)
        {
            TabPage page = new TabPage("Завдання 3");

            // Трикутник 1
            Label lbl1 = new Label();
            lbl1.Text = "Трикутник 1 (катети a, b):";
            lbl1.Location = new System.Drawing.Point(20, 20);
            lbl1.AutoSize = true;
            lbl1.Font = new System.Drawing.Font("Tahoma", 10);

            // Поле для a
            TextBox txtA1 = new TextBox();
            txtA1.Location = new System.Drawing.Point(200, 17);
            txtA1.Width = 70;
            txtA1.BorderStyle = BorderStyle.Fixed3D;
            txtA1.BackColor = System.Drawing.Color.White;
            txtA1.ForeColor = System.Drawing.Color.Black;
            txtA1.Font = new System.Drawing.Font("Tahoma", 10);

            // Поле для b
            TextBox txtB1 = new TextBox();
            txtB1.Location = new System.Drawing.Point(280, 17);
            txtB1.Width = 70;
            txtB1.BorderStyle = BorderStyle.Fixed3D;
            txtB1.BackColor = System.Drawing.Color.White;
            txtB1.ForeColor = System.Drawing.Color.Black;
            txtB1.Font = new System.Drawing.Font("Tahoma", 10);

            // Трикутник 2
            Label lbl2 = new Label();
            lbl2.Text = "Трикутник 2 (катети c, d):";
            lbl2.Location = new System.Drawing.Point(20, 60);
            lbl2.AutoSize = true;
            lbl2.Font = new System.Drawing.Font("Tahoma", 10);

            // Поле для c
            TextBox txtC = new TextBox();
            txtC.Location = new System.Drawing.Point(200, 57);
            txtC.Width = 70;
            txtC.BorderStyle = BorderStyle.Fixed3D;
            txtC.BackColor = System.Drawing.Color.White;
            txtC.ForeColor = System.Drawing.Color.Black;
            txtC.Font = new System.Drawing.Font("Tahoma", 10);

            // Поле для d
            TextBox txtD = new TextBox();
            txtD.Location = new System.Drawing.Point(280, 57);
            txtD.Width = 70;
            txtD.BorderStyle = BorderStyle.Fixed3D;
            txtD.BackColor = System.Drawing.Color.White;
            txtD.ForeColor = System.Drawing.Color.Black;
            txtD.Font = new System.Drawing.Font("Tahoma", 10);

            // Кнопка перевірки
            Button btnCheck = new Button();
            btnCheck.Text = "Перевірити";
            btnCheck.Location = new System.Drawing.Point(380, 35);
            btnCheck.Size = new System.Drawing.Size(100, 30);
            btnCheck.Font = new System.Drawing.Font("Tahoma", 9);
            btnCheck.UseVisualStyleBackColor = true;

            // Поле для результату
            Label lblResult = new Label();
            lblResult.Text = "Результат: ";
            lblResult.Location = new System.Drawing.Point(20, 100);
            lblResult.Width = 600;
            lblResult.Font = new System.Drawing.Font("Tahoma", 9);

            // Додаємо всі елементи
            page.Controls.Add(lbl1);
            page.Controls.Add(txtA1);
            page.Controls.Add(txtB1);
            page.Controls.Add(lbl2);
            page.Controls.Add(txtC);
            page.Controls.Add(txtD);
            page.Controls.Add(btnCheck);
            page.Controls.Add(lblResult);

            // Обробник кліку
            btnCheck.Click += (s, e) =>
            {
                try
                {
                    // Перевірка на порожні поля
                    if (string.IsNullOrWhiteSpace(txtA1.Text) ||
                        string.IsNullOrWhiteSpace(txtB1.Text) ||
                        string.IsNullOrWhiteSpace(txtC.Text) ||
                        string.IsNullOrWhiteSpace(txtD.Text))
                    {
                        lblResult.Text = "Результат: ПОМИЛКА - заповніть всі поля";
                        return;
                    }

                    // Конвертація
                    double a = Convert.ToDouble(txtA1.Text);
                    double b = Convert.ToDouble(txtB1.Text);
                    double c = Convert.ToDouble(txtC.Text);
                    double d = Convert.ToDouble(txtD.Text);

                    // Перевірка на додатні сторони
                    if (a <= 0 || b <= 0 || c <= 0 || d <= 0)
                    {
                        lblResult.Text = "Результат: ПОМИЛКА - сторони мають бути додатними";
                        return;
                    }

                    // Обчислення гіпотенуз
                    double hyp1 = Math.Sqrt(a * a + b * b);
                    double hyp2 = Math.Sqrt(c * c + d * d);

                    // Сортуємо сторони кожного трикутника
                    double[] s1 = new double[] { a, b, hyp1 };
                    double[] s2 = new double[] { c, d, hyp2 };
                    Array.Sort(s1);
                    Array.Sort(s2);

                    // Перевіряємо пропорційність
                    bool similar = (Math.Abs(s1[0] / s2[0] - s1[1] / s2[1]) < 0.001) &&
                                   (Math.Abs(s1[1] / s2[1] - s1[2] / s2[2]) < 0.001);

                    // Виведення результату
                    lblResult.Text = similar ? "Результат: Трикутники ПОДІБНІ" : "Результат: Трикутники НЕ ПОДІБНІ";
                }
                catch (FormatException)
                {
                    lblResult.Text = "Результат: ПОМИЛКА - введіть числа (використовуйте кому для дробів)";
                }
                catch
                {
                    lblResult.Text = "Результат: ПОМИЛКА введення";
                }
            };

            tabControl.TabPages.Add(page);
        }

        // Завдання 4: Перевірка, чи є сума двох чисел позитивною
        private void SetupTask4(TabControl tabControl)
        {
            TabPage page = new TabPage("Завдання 4");

            // Масив для текстових полів
            TextBox[] txt = new TextBox[3];

            // Створюємо 3 поля для введення чисел
            for (int i = 0; i < 3; i++)
            {
                // Підпис для числа
                Label lbl = new Label();
                lbl.Text = "Число " + (i + 1) + ":";
                lbl.Location = new System.Drawing.Point(20, 20 + i * 35);
                lbl.AutoSize = true;
                lbl.Font = new System.Drawing.Font("Tahoma", 10);

                // Поле для введення
                txt[i] = new TextBox();
                txt[i].Location = new System.Drawing.Point(90, 17 + i * 35);
                txt[i].Width = 120;
                txt[i].BorderStyle = BorderStyle.Fixed3D;
                txt[i].BackColor = System.Drawing.Color.White;
                txt[i].ForeColor = System.Drawing.Color.Black;
                txt[i].Font = new System.Drawing.Font("Tahoma", 10);

                page.Controls.Add(lbl);
                page.Controls.Add(txt[i]);
            }

            // Кнопка перевірки
            Button btnCheck = new Button();
            btnCheck.Text = "Перевірити";
            btnCheck.Location = new System.Drawing.Point(230, 45);
            btnCheck.Size = new System.Drawing.Size(100, 30);
            btnCheck.Font = new System.Drawing.Font("Tahoma", 9);
            btnCheck.UseVisualStyleBackColor = true;

            // Поле для результату
            Label lblResult = new Label();
            lblResult.Text = "Результат: ";
            lblResult.Location = new System.Drawing.Point(20, 130);
            lblResult.Width = 550;
            lblResult.Font = new System.Drawing.Font("Tahoma", 9);

            // Додаємо кнопку і результат
            page.Controls.Add(btnCheck);
            page.Controls.Add(lblResult);

            // Обробник кліку
            btnCheck.Click += (s, e) =>
            {
                try
                {
                    // Перевірка на порожні поля
                    for (int i = 0; i < 3; i++)
                    {
                        if (string.IsNullOrWhiteSpace(txt[i].Text))
                        {
                            lblResult.Text = "Результат: ПОМИЛКА - заповніть всі поля";
                            return;
                        }
                    }

                    // Конвертація
                    double n1 = Convert.ToDouble(txt[0].Text);
                    double n2 = Convert.ToDouble(txt[1].Text);
                    double n3 = Convert.ToDouble(txt[2].Text);

                    // Перевірка всіх можливих сум
                    bool ok = (n1 + n2 > 0) || (n1 + n3 > 0) || (n2 + n3 > 0);

                    // Виведення результату
                    lblResult.Text = "Результат: " + (ok ? "true" : "false");
                }
                catch (FormatException)
                {
                    lblResult.Text = "Результат: ПОМИЛКА - введіть числа (використовуйте кому для дробів)";
                }
                catch
                {
                    lblResult.Text = "Результат: ПОМИЛКА введення";
                }
            };

            tabControl.TabPages.Add(page);
        }

        // Завдання 5: Задача про довгожителя
        private void SetupTask5(TabControl tabControl)
        {
            TabPage page = new TabPage("Завдання 5");

            // Підпис для поля введення
            Label lblDay = new Label();
            lblDay.Text = "День народження (1-31):";
            lblDay.Location = new System.Drawing.Point(20, 45);
            lblDay.AutoSize = true;
            lblDay.Font = new System.Drawing.Font("Tahoma", 10);

            // Поле для введення дня
            TextBox txtDay = new TextBox();
            txtDay.Location = new System.Drawing.Point(190, 42);
            txtDay.Width = 60;
            txtDay.BorderStyle = BorderStyle.Fixed3D;
            txtDay.BackColor = System.Drawing.Color.White;
            txtDay.ForeColor = System.Drawing.Color.Black;
            txtDay.Font = new System.Drawing.Font("Tahoma", 10);

            // Кнопка пошуку
            Button btnFind = new Button();
            btnFind.Text = "Знайти вік";
            btnFind.Location = new System.Drawing.Point(260, 40);
            btnFind.Size = new System.Drawing.Size(90, 26);
            btnFind.Font = new System.Drawing.Font("Tahoma", 9);
            btnFind.UseVisualStyleBackColor = true;

            // Поле для результату (без виділення)
            Label lblResult = new Label();
            lblResult.Text = "Вік: ";
            lblResult.Location = new System.Drawing.Point(20, 90);
            lblResult.Width = 550;
            lblResult.Font = new System.Drawing.Font("Tahoma", 9);

            // Додаємо всі елементи
            page.Controls.Add(lblDay);
            page.Controls.Add(txtDay);
            page.Controls.Add(btnFind);
            page.Controls.Add(lblResult);

            // Обробник кліку
            btnFind.Click += (s, e) =>
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(txtDay.Text))
                    {
                        lblResult.Text = "Вік: ПОМИЛКА - введіть день народження";
                        return;
                    }

                    int day = Convert.ToInt32(txtDay.Text);

                    if (day < 1 || day > 31)
                    {
                        lblResult.Text = "Вік: ПОМИЛКА - день має бути від 1 до 31";
                        return;
                    }

                    string result = "";
                    for (int age = 100; age <= 150; age++)
                    {
                        int sum = 0;
                        int n = age;

                        while (n > 0)
                        {
                            int d = n % 10;
                            sum += d * d;
                            n /= 10;
                        }

                        if (sum + day == age)
                        {
                            result += age + " ";
                        }
                    }

                    if (result == "")
                    {
                        lblResult.Text = "Вік: Для дня " + day + " не знайдено віку в діапазоні 100-150 років";
                    }
                    else
                    {
                        lblResult.Text = "Вік: Можливий вік: " + result + "років";
                    }
                }
                catch (FormatException)
                {
                    lblResult.Text = "Вік: ПОМИЛКА - введіть ціле число";
                }
                catch
                {
                    lblResult.Text = "Вік: ПОМИЛКА введення";
                }
            };

            tabControl.TabPages.Add(page);
        }

        // Завдання 6: Масиви
        private void SetupTask6(TabControl tabControl)
        {
            TabPage page = new TabPage("Завдання 6");

            Label lblA = new Label();
            lblA.Text = "Масив A (числа через пробіл):";
            lblA.Location = new System.Drawing.Point(20, 20);
            lblA.AutoSize = true;
            lblA.Font = new System.Drawing.Font("Tahoma", 10);

            TextBox txtA = new TextBox();
            txtA.Location = new System.Drawing.Point(220, 17);
            txtA.Width = 250;
            txtA.BorderStyle = BorderStyle.Fixed3D;
            txtA.BackColor = System.Drawing.Color.White;
            txtA.ForeColor = System.Drawing.Color.Black;
            txtA.Font = new System.Drawing.Font("Tahoma", 10);

            Label lblB = new Label();
            lblB.Text = "Масив B (числа через пробіл):";
            lblB.Location = new System.Drawing.Point(20, 60);
            lblB.AutoSize = true;
            lblB.Font = new System.Drawing.Font("Tahoma", 10);

            TextBox txtB = new TextBox();
            txtB.Location = new System.Drawing.Point(220, 57);
            txtB.Width = 250;
            txtB.BorderStyle = BorderStyle.Fixed3D;
            txtB.BackColor = System.Drawing.Color.White;
            txtB.ForeColor = System.Drawing.Color.Black;
            txtB.Font = new System.Drawing.Font("Tahoma", 10);

            Button btnCalc = new Button();
            btnCalc.Text = "Перетворити B";
            btnCalc.Location = new System.Drawing.Point(480, 35);
            btnCalc.Size = new System.Drawing.Size(100, 26);
            btnCalc.Font = new System.Drawing.Font("Tahoma", 9);
            btnCalc.UseVisualStyleBackColor = true;

            Label lblResult = new Label();
            lblResult.Text = "Новий масив B: ";
            lblResult.Location = new System.Drawing.Point(20, 100);
            lblResult.Width = 700;
            lblResult.Font = new System.Drawing.Font("Tahoma", 9);

            page.Controls.Add(lblA);
            page.Controls.Add(txtA);
            page.Controls.Add(lblB);
            page.Controls.Add(txtB);
            page.Controls.Add(btnCalc);
            page.Controls.Add(lblResult);

            btnCalc.Click += (s, e) =>
            {
                try
                {
                    string[] aStr = txtA.Text.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
                    string[] bStr = txtB.Text.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);

                    if (aStr.Length != bStr.Length)
                    {
                        lblResult.Text = "Новий масив B: ПОМИЛКА - масиви мають різну довжину!";
                        return;
                    }

                    if (aStr.Length == 0)
                    {
                        lblResult.Text = "Новий масив B: ПОМИЛКА - введіть числа";
                        return;
                    }

                    int[] A = new int[aStr.Length];
                    int[] B = new int[bStr.Length];

                    for (int i = 0; i < aStr.Length; i++)
                    {
                        A[i] = Convert.ToInt32(aStr[i]);
                        B[i] = Convert.ToInt32(bStr[i]);

                        if (A[i] <= 0)
                        {
                            B[i] *= 10;
                        }
                        else
                        {
                            B[i] = 0;
                        }
                    }

                    string result = "";
                    for (int i = 0; i < B.Length; i++)
                        result += B[i] + " ";

                    lblResult.Text = "Новий масив B: " + result;
                }
                catch
                {
                    lblResult.Text = "Новий масив B: ПОМИЛКА введення (використовуйте цілі числа)";
                }
            };

            tabControl.TabPages.Add(page);
        }

        // Завдання 7: Пошук "abc"
        private void SetupTask7(TabControl tabControl)
        {
            TabPage page = new TabPage("Завдання 7");

            Label lblText = new Label();
            lblText.Text = "Рядок:";
            lblText.Location = new System.Drawing.Point(20, 20);
            lblText.AutoSize = true;
            lblText.Font = new System.Drawing.Font("Tahoma", 10);

            TextBox txtText = new TextBox();
            txtText.Location = new System.Drawing.Point(80, 17);
            txtText.Width = 400;
            txtText.BorderStyle = BorderStyle.Fixed3D;
            txtText.BackColor = System.Drawing.Color.White;
            txtText.ForeColor = System.Drawing.Color.Black;
            txtText.Font = new System.Drawing.Font("Tahoma", 10);

            Button btnCount = new Button();
            btnCount.Text = "Порахувати 'abc'";
            btnCount.Location = new System.Drawing.Point(490, 15);
            btnCount.Size = new System.Drawing.Size(120, 26);
            btnCount.Font = new System.Drawing.Font("Tahoma", 9);
            btnCount.UseVisualStyleBackColor = true;

            Label lblResult = new Label();
            lblResult.Text = "Кількість: ";
            lblResult.Location = new System.Drawing.Point(20, 60);
            lblResult.Width = 600;
            lblResult.Font = new System.Drawing.Font("Tahoma", 9);

            page.Controls.Add(lblText);
            page.Controls.Add(txtText);
            page.Controls.Add(btnCount);
            page.Controls.Add(lblResult);

            btnCount.Click += (s, e) =>
            {
                string text = txtText.Text.ToLower();
                int count = 0;
                int pos = 0;

                while ((pos = text.IndexOf("abc", pos)) != -1)
                {
                    count++;
                    pos += 3;
                }

                lblResult.Text = "Кількість входжень 'abc': " + count;
            };

            tabControl.TabPages.Add(page);
        }
    }
}