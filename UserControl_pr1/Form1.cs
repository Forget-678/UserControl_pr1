using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserControl_pr1.FolderforModel;

namespace UserControl_pr1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonleft_(object sender, EventArgs e)
        {
            loading(true);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            loading(false);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            loading();
        }
        public static Model1 DB = new Model1();

        List<Table_Motorbike> Motorbikes = DB.Table_Motorbike.ToList();
        int AccNumber = 0;

        private void loading()
        {
            userControlName1.Fill(Motorbikes[AccNumber]);
            userControlName2.Fill(Motorbikes[AccNumber+1]);
        }
         private void loading(bool Incr)
        {
            if (Incr == true && Motorbikes.Count > AccNumber + 2)
                AccNumber++;
            else if (Incr == false && 0 <= AccNumber - 1)
                AccNumber--;
            else
                return;
            loading();
        }
    }
}
