using System;
using System.Collections.Generic;
using System.Windows.Forms;
using VC_FXT_Editor.Core;

namespace VC_FXT_Editor
{
    public partial class DiagnosticsForm : Form
    {
        public DiagnosticsForm(List<FxtDiagnostic> diagnostics)
        {
            InitializeComponent();

            diagView.View = View.Details;
            diagView.FullRowSelect = true;
            diagView.GridLines = true;
            diagView.SmallImageList = imageList1;

            diagView.Columns.Add("Severity", 150);
            diagView.Columns.Add("Line", 150);
            diagView.Columns.Add("Message", 300);

            foreach (FxtDiagnostic diagnostic in diagnostics)
            {

                string iconKey = diagnostic.Severity.ToString().ToLowerInvariant();

                ListViewItem item = new ListViewItem(diagnostic.Severity.ToString(), iconKey);

                item.SubItems.Add(diagnostic.Line.ToString());
                item.SubItems.Add(diagnostic.Message);

                diagView.Items.Add(item);
            }
        }

        private void DiagnosticsForm_Load(object sender, EventArgs e)
        {

        }
    }
}
