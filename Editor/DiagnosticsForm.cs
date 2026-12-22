using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Core.Diagnostics;

namespace Editor
{
    public partial class DiagnosticsForm : Form
    {
        public DiagnosticsForm(List<FxtDiagnostic> diagnostics)
        {
            InitializeComponent();

            lvwDiagnostics.Columns.Add("Severity", 150);
            lvwDiagnostics.Columns.Add("Line", 150);
            lvwDiagnostics.Columns.Add("Message", 300);

            foreach(FxtDiagnostic diagnostic in diagnostics)
            {
                string iconKey = diagnostic.Severity.ToString().ToLowerInvariant();

                ListViewItem item = new(diagnostic.Severity.ToString(), iconKey);

                item.SubItems.Add(diagnostic.Line.ToString());
                item.SubItems.Add(diagnostic.Message);

                lvwDiagnostics.Items.Add(item);
            }
        }
    }
}