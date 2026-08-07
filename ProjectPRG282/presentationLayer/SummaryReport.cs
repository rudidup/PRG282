using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProjectPRG282.dataLayer;

namespace ProjectPRG282.presentationLayer
{
    public partial class SummaryReport : Form
    {
        public SummaryReport()
        {
            InitializeComponent();

            // Load summary data
            dataHandeling handler = new dataHandeling();
            string[] averagesAndTotals = handler.totalAverages();

            lblNumSups.Text = averagesAndTotals[0];
            lblAvgAge.Text = averagesAndTotals[1];
            lblAvgExamScore.Text = averagesAndTotals[2];

            DataTable dt = new DataTable();
            Console.WriteLine("Made Data table");

            dt.Columns.Add("S-Rank");
            dt.Columns.Add("A-Rank");
            dt.Columns.Add("B-Rank");
            dt.Columns.Add("C-Rank");
            dt.Columns.Add("Non Ranked");
            Console.WriteLine("set col headings");

            dt.Rows.Add(handler.herosRankings());

            Console.WriteLine("added the data row of the heros");


            dgvRankings.DataSource = dt;
            Console.WriteLine("Should be displaying");



        }
    }
}
