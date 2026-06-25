using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace WindowsFormsAppThread
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            highestNumberChecked = LoadHighestNumberChecked();
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            iloscWatkowZadana = trackBarhighestNumberChecked.Value;
            while (iloscWatkowUruchomiona < iloscWatkowZadana)
            {
                int nrWatku = Interlocked.Increment(ref iloscWatkowUruchomiona);
                Thread thread1 = new Thread(() => CialoFunkcjiWatku(nrWatku));
                thread1.IsBackground = true;
                thread1.Start();
            }
        }

        static long highestNumberChecked=1;
        private const string HighestNumberFile = "highestNumberChecked.txt";
        private static Object lockForNr = new Object();

        int iloscWatkowUruchomiona = 0;
        volatile int iloscWatkowZadana = 0;

        //dodać sobie np nrThread=1; dla numeracji watkow
        
        private void CialoFunkcjiWatku(int nrWatku)
        {
            while (nrWatku <= iloscWatkowZadana)
            {
                long liczba;
                lock (lockForNr)
                {
                    liczba = highestNumberChecked++;
                    SaveHighestNumberChecked(highestNumberChecked);
                }
                if (LabWsei.IsPrime(liczba))
                {
                    LabWsei.WriteInToFileLiczbyPierwsze(liczba, Thread.CurrentThread.ManagedThreadId);
                }
                Thread.Sleep(10);
            }
            Interlocked.Decrement(ref iloscWatkowUruchomiona);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            textBoxNumberOfThreads.Text = iloscWatkowUruchomiona.ToString();
            lock (lockForNr)
            {
                textBoxhighestNumberChecked.Text = highestNumberChecked.ToString();
            }
        }

        private void textBoxhighestNumberChecked_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            long liczba;
            lock (lockForNr)
            {
                liczba = highestNumberChecked++;
                SaveHighestNumberChecked(highestNumberChecked);
            }
            if (LabWsei.IsPrime(liczba) == true)
            {
                LabWsei.WriteInToFileLiczbyPierwsze(liczba, 0);
            }
        }

        private static long LoadHighestNumberChecked()
        {
            if (!File.Exists(HighestNumberFile))
            {
                return 1;
            }

            long value;
            if (long.TryParse(File.ReadAllText(HighestNumberFile), out value) && value > 0)
            {
                return value;
            }

            return 1;
        }

        private static void SaveHighestNumberChecked(long value)
        {
            File.WriteAllText(HighestNumberFile, value.ToString());
        }
    }
}
