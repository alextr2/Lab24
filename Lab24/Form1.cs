using System;
using System.Threading;
using System.Windows.Forms;

namespace Lab24
{
    public partial class Form1 : Form
    {
        Thread thread1;
        Thread thread2;
        Thread thread3;

        bool Thread1IsRunning = false;
        bool Thread2IsRunning = false;
        bool Thread3IsRunning = false;

        private CaesarCipher caesarCipher = new CaesarCipher();

        public Form1()
        {
            InitializeComponent();
        }

        private void RunRC5()
        {
            try
            {
                Random rnd = new Random(); // Ініціалізація генератора випадкових чисел

                while (Thread1IsRunning)
                {
                    Thread.Sleep(1000);

                    string source = "RC5_TEST_" + rnd.Next(100, 999);
                    string result = RC5_Imitation(source);

                    if (!richTextBox1.IsDisposed) // Виконання оновлення UI в потоці, який створив елемент управління
                    {
                        richTextBox1.Invoke((MethodInvoker)delegate
                        {
                            richTextBox1.AppendText(source + " ----- " + result + Environment.NewLine);
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void RunMD3()
        {
            try
            {
                Random rnd = new Random(); // Ініціалізація генератора випадкових чисел

                while (Thread2IsRunning)
                {
                    Thread.Sleep(1000);

                    string source = "MD3_TEST_" + rnd.Next(100, 999);
                    string result = MD3_Imitation(source);

                    if (!richTextBox2.IsDisposed) // Виконання оновлення UI в потоці, який створив елемент управління
                    {
                        richTextBox2.Invoke((MethodInvoker)delegate
                        {
                            richTextBox2.AppendText(source + " ----- " + result + Environment.NewLine);
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void RunCaesar()
        {
            try
            {
                while (Thread3IsRunning)
                {
                    Thread.Sleep(1000);

                    string source = "Hello Caesar";
                    int key = 3;
                    string result = caesarCipher.Encrypt(source, key);

                    if (!richTextBox3.IsDisposed)
                    {
                        richTextBox3.Invoke((MethodInvoker)delegate
                        {
                            richTextBox3.AppendText(source + " ----- " + result + Environment.NewLine);
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private string RC5_Imitation(string text) // Імітація роботи алгоритму RC5 за допомогою XOR операції
        {
            char[] arr = text.ToCharArray(); // Конвертація рядка в масив символів

            for (int i = 0; i < arr.Length; i++) // Проходження по кожному символу в масиві
            {
                arr[i] = (char)(arr[i] ^ 5); // Виконання XOR операції з числом 5 для кожного символу
            }

            return new string(arr);
        }

        private string MD3_Imitation(string input)
        {
            int a = 17;
            int b = 31;
            int c = 47;

            foreach (char ch in input)
            {
                a = (a + ch * 3) % 256;
                b = (b ^ ch ^ a) % 256;
                c = (c + b + ch) % 256;
            }

            return a.ToString("X2") + b.ToString("X2") + c.ToString("X2");
        }

        private void start1btn_Click(object sender, EventArgs e)
        {
            if (thread1 == null || !thread1.IsAlive)
            {
                Thread1IsRunning = true;
                thread1 = new Thread(RunRC5);
                thread1.IsBackground = true;
                thread1.Start();
            }
        }

        private void start2btn_Click(object sender, EventArgs e)
        {
            if (thread2 == null || !thread2.IsAlive)
            {
                Thread2IsRunning = true;
                thread2 = new Thread(RunMD3);
                thread2.IsBackground = true;
                thread2.Start();
            }
        }

        private void start3btn_Click(object sender, EventArgs e)
        {
            if (thread3 == null || !thread3.IsAlive)
            {
                Thread3IsRunning = true;
                thread3 = new Thread(RunCaesar);
                thread3.IsBackground = true;
                thread3.Start();
            }
        }

        private void stop1btn_Click(object sender, EventArgs e)
        {
            Thread1IsRunning = false;
        }

        private void stop2btn_Click(object sender, EventArgs e)
        {
            Thread2IsRunning = false;
        }

        private void stop3btn_Click(object sender, EventArgs e)
        {
            Thread3IsRunning = false;
        }

        private void startAllbtn_Click(object sender, EventArgs e)
        {
            start1btn_Click(sender, e);
            start2btn_Click(sender, e);
            start3btn_Click(sender, e);
        }

        private void stopAllbtn_Click(object sender, EventArgs e)
        {
            Thread1IsRunning = false;
            Thread2IsRunning = false;
            Thread3IsRunning = false;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Thread1IsRunning = false;
            Thread2IsRunning = false;
            Thread3IsRunning = false;
        }
    }
}