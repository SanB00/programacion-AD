using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ADBancos {
    public partial class ListaDeBancosConTNA : Page {
        protected void page_Load(object sender, EventArgs e) {
            if (!this.IsPostBack) {
                cargarTNAPorDefecto();
            }
        }

        private void cargarTNAPorDefecto() {
            // 1. Crear la estructura del DataTable dinámico
            DataTable dt = new DataTable();
            dt.Columns.Add("Banco", typeof(string));

            // 2. Generar las columnas de los últimos 3 años de forma dinámica
            int currentYear = 2026; // O DateTime.Now.Year
            string[] periods = { "30d", "90d", "365d" };

            for (int i = 0; i < 3; i++) {
                int year = currentYear - i;
                foreach (string period in periods) {
                    // Esto creará columnas como "2026 30d", "2026 90d", etc.
                    dt.Columns.Add($"{year} ({period})", typeof(string));
                }
            }

            // 3. Agregar filas de ejemplo con TNA estimados
            dt.Rows.Add("Banco Provincia", "17%", "17%", "18%", "45%", "42%", "40%", "110%", "95%", "80%");
            dt.Rows.Add("Banco Nación", "21%", "21%", "22%", "47%", "44%", "41%", "133%", "110%", "85%");
            dt.Rows.Add("Banco Hipotecario", "18%", "18%", "19%", "42%", "39%", "38%", "115%", "100%", "80%");

            // 4. Guardar Session con los TNA y enlazarlo al GridView
            Session["seionConDatosBancoTNA"] = dt;
            cargarGrillaBancosTNA();

        }

        private void cargarGrillaBancosTNA() {
            gvBancosTNA.DataSource = (DataTable)Session["seionConDatosBancoTNA"]; ;
            gvBancosTNA.DataBind();
        }

        // Activated when clicking the "Edit" link
        protected void gvBancosTNA_RowEditing(object sender, GridViewEditEventArgs e) {
            gvBancosTNA.EditIndex = e.NewEditIndex;
            cargarGrillaBancosTNA();
        }

        // Activated when clicking "Cancel"
        protected void gvBancosTNA_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e) {
            gvBancosTNA.EditIndex = -1;
            cargarGrillaBancosTNA();
        }

        // Activated when clicking "Update" to persist data
        protected void gvBancosTNA_RowUpdating(object sender, GridViewUpdateEventArgs e) {
            GridViewRow row = gvBancosTNA.Rows[e.RowIndex];
            DataTable dt = (DataTable)Session["seionConDatosBancoTNA"];

            // The primary key (Banco) helps locate the correct row
            string bankName = gvBancosTNA.DataKeys[e.RowIndex].Value.ToString();
            DataRow rowToUpdate = null;

            foreach (DataRow dr in dt.Rows) {
                if (dr["Banco"].ToString() == bankName) {
                    rowToUpdate = dr;
                    break;
                }
            }

            if (rowToUpdate != null) {
                // Start at cell 1 (Cell 0 contains the Action Edit link button)
                // Skip Cell 1 if "Banco" isn't meant to be renamed
                for (int i = 2; i < row.Cells.Count; i++) {
                    string columnName = dt.Columns[i - 1].ColumnName; // Adjust index mapping for DataTable

                    if (row.Cells[i].Controls.Count > 0 && row.Cells[i].Controls[0] is TextBox) {
                        TextBox txtValue = (TextBox)row.Cells[i].Controls[0];
                        rowToUpdate[columnName] = txtValue.Text;
                    }
                }
            }

            // Close editing view and re-render updated data
            gvBancosTNA.EditIndex = -1;
            Session["seionConDatosBancoTNA"] = dt;
            cargarGrillaBancosTNA();
        }
    }
}
