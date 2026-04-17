using System;
using System.Threading;
using System.Windows.Forms;

namespace Lab3_WinForms
{
    public partial class Form1 : Form
    {
        private readonly object _lockObj = new object();
        private Semaphore _semaphore = new Semaphore(1, 1);
        private AutoResetEvent _autoEvent = new AutoResetEvent(true);
        private ManualResetEvent _manualEvent = new ManualResetEvent(true);

        private volatile bool _stopRequested = false;
        private Thread[] _threads = Array.Empty<Thread>();

        public Form1()
        {
            InitializeComponent();
            InitializeUi();
        }

        private void InitializeUi()
        {
            cmbMode.Items.Add("Без синхронізації");
            cmbMode.Items.Add("lock");
            cmbMode.Items.Add("Semaphore");
            cmbMode.Items.Add("AutoResetEvent");
            cmbMode.Items.Add("ManualResetEvent");
            cmbMode.SelectedIndex = 1;

            lblStatus.Text = "Готово до запуску.";
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            _stopRequested = false;
            rtbLog.Clear();

            int n = (int)numThreads.Value;
            string mode = cmbMode.SelectedItem?.ToString() ?? "lock";

            _semaphore = new Semaphore(1, 1);
            _autoEvent = new AutoResetEvent(true);
            _manualEvent = new ManualResetEvent(true);

            _threads = new Thread[n];

            Log("=== Старт демонстрації ===");
            Log($"Режим: {mode}");
            Log($"Кількість потоків: {n}");
            Log("");

            for (int i = 0; i < n; i++)
            {
                int threadNumber = i + 1;
                _threads[i] = new Thread(() => Worker(threadNumber, mode));
                _threads[i].IsBackground = true;
                _threads[i].Start();
            }

            lblStatus.Text = $"Запущено потоків: {n}";
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            _stopRequested = true;
            lblStatus.Text = "Зупинка запрошена.";
            Log("");
            Log("=== Зупинка ===");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            rtbLog.Clear();
            lblStatus.Text = "Журнал очищено.";
        }

        private void Worker(int threadNumber, string mode)
        {
            try
            {
                for (int i = 1; i <= 5; i++)
                {
                    if (_stopRequested)
                        return;

                    switch (mode)
                    {
                        case "Без синхронізації":
                            PrintLine(threadNumber, i, false);
                            break;

                        case "lock":
                            lock (_lockObj)
                            {
                                PrintLine(threadNumber, i, true);
                            }
                            break;

                        case "Semaphore":
                            _semaphore.WaitOne();
                            try
                            {
                                PrintLine(threadNumber, i, true);
                            }
                            finally
                            {
                                _semaphore.Release();
                            }
                            break;

                        case "AutoResetEvent":
                            _autoEvent.WaitOne();
                            try
                            {
                                PrintLine(threadNumber, i, true);
                            }
                            finally
                            {
                                _autoEvent.Set();
                            }
                            break;

                        case "ManualResetEvent":
                            _manualEvent.WaitOne();
                            _manualEvent.Reset();
                            try
                            {
                                PrintLine(threadNumber, i, true);
                            }
                            finally
                            {
                                _manualEvent.Set();
                            }
                            break;
                    }

                    Thread.Sleep(150);
                }

                Log($"Потік {threadNumber} завершив роботу.");
            }
            catch (Exception ex)
            {
                Log($"Помилка в потоці {threadNumber}: {ex.Message}");
            }
        }

        private void PrintLine(int threadNumber, int iteration, bool wholeLine)
        {
            if (wholeLine)
            {
                string line = $"Потік {threadNumber}: ";
                for (int j = 0; j < 10; j++)
                {
                    line += $"{iteration} ";
                    Thread.Sleep(60);
                }
                Log(line);
            }
            else
            {
                LogInline($"Потік {threadNumber}: ");
                for (int j = 0; j < 10; j++)
                {
                    LogInline($"{iteration} ");
                    Thread.Sleep(60);
                }
                LogInline(Environment.NewLine);
            }
        }

        private void Log(string text)
        {
            if (rtbLog.InvokeRequired)
            {
                rtbLog.Invoke(new Action<string>(Log), text);
                return;
            }

            rtbLog.AppendText(text + Environment.NewLine);
            rtbLog.ScrollToCaret();
        }

        private void LogInline(string text)
        {
            if (rtbLog.InvokeRequired)
            {
                rtbLog.Invoke(new Action<string>(LogInline), text);
                return;
            }

            rtbLog.AppendText(text);
            rtbLog.ScrollToCaret();
        }
    }
}