using System;
using System.Data;
using System.Web.UI;

namespace ADBancos {
    public partial class ListaDeBancosConTNA : Page {
        protected void page_Load(object sender, EventArgs e) {
            if (!this.IsPostBack) {
                loadBankData();
            }
        }

        private void loadBankData() {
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
                    dt.Columns.Add($"{year} {period}", typeof(string));
                }
            }

            // 3. Agregar filas de ejemplo (Aquí conectarías tu base de datos)
            dt.Rows.Add("Banco Provincia", "17%", "17%", "17%", "", "", "", "", "", "");
            dt.Rows.Add("Banco Nación", "21%", "21%", "21%", "", "", "", "", "", "");
            dt.Rows.Add("Banco Hipotecario", "18%", "18%", "18%", "", "", "", "", "", "");

            // 4. Enlazar al GridView
            gvBancosTNA.DataSource = dt;
            gvBancosTNA.DataBind();
        }
    }
}
