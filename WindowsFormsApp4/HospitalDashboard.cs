using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace WindowsFormsApp4
{
    public partial class HospitalDashboard : Form
    {
        public HospitalDashboard()
        {
            InitializeComponent();
        }

        private void HospitalDashboard_Load(object sender, EventArgs e)
        {
            this.IsMdiContainer = true;
        }

        private void newPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PatientForm pf = new PatientForm();
            pf.MdiParent = this;
            pf.Show();

        }

        private void newDoctorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DoctorForm df = new DoctorForm();
            df.MdiParent = this;
            df.Show();

        }

        private void newBillingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BillingForm bf = new BillingForm();
            bf.MdiParent = this;
            bf.Show();

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            newPatientToolStripMenuItem.PerformClick();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            newDoctorToolStripMenuItem.PerformClick();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            newBillingToolStripMenuItem.PerformClick();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
            this.LayoutMdi(MdiLayout.TileHorizontal);
            this.LayoutMdi(MdiLayout.TileVertical);
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }

        }
    }
}
