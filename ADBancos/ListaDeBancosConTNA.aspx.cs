using System;
using System.Collections.Generic;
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

        private DataTable obtenerCabecera() {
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
                    dt.Columns.Add($"{year} \n({period}) %", typeof(string));
                }
            }

            return dt;
        }


        private void cargarTNAPorDefecto() {
            DataTable dt = obtenerCabecera();
            // 3. Agregar filas de ejemplo con TNA estimados
            dt.Rows.Add("Banco Provincia", "17", "17", "18", "45", "42", "40", "110", "95", "80");
            dt.Rows.Add("Banco Nación", "21", "21", "22", "47", "44", "41", "133", "110", "85");
            dt.Rows.Add("Banco Hipotecario", "18", "18", "19", "42", "39", "38", "115", "100", "80");

            // 4. Guardar Session con los TNA y enlazarlo al GridView
            Session["sesionConDatosBancoTNA"] = dt;
            cargarGrillaBancosTNA();

        }

        private void cargarGrillaBancosTNA() {
            gvBancosTNA.DataSource = (DataTable)Session["sesionConDatosBancoTNA"]; ;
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
            DataTable dt = (DataTable)Session["sesionConDatosBancoTNA"];

            // The primary key (Banco) helps locate the correct row
            string nombreDelBanco = gvBancosTNA.DataKeys[e.RowIndex].Value.ToString();
            DataRow rowToUpdate = null;

            foreach (DataRow dr in dt.Rows) {
                if (dr["Banco"].ToString() == nombreDelBanco) {
                    rowToUpdate = dr;
                    break;
                }
            }

            String msgDeErrores = String.Empty;
            if (rowToUpdate != null) {
                // Start at cell 1 (Cell 0 contains the Action Edit link button)
                // Skip Cell 1 if "Banco" isn't meant to be renamed
                for (int i = 2; i < row.Cells.Count; i++) {
                    string columnName = dt.Columns[i - 1].ColumnName; // Adjust index mapping for DataTable

                    if (row.Cells[i].Controls.Count > 0 && row.Cells[i].Controls[0] is TextBox) {
                        TextBox txtValorPorcentaje = (TextBox)row.Cells[i].Controls[0];
                        // Validar que el valor ingresado sea un número válido entre 1 y 100

                        String strValorPorcentaje = Common.eliminarEspaciosDelTexto(txtValorPorcentaje.Text);
                        // 2. Validar el importe ingresado
                        if (string.IsNullOrEmpty(strValorPorcentaje)) { msgDeErrores += "\n * Por favor complete el todas los valores de porcentajes de TNA"; }
                        if (!Common.esUnNroValidoMayorACero(strValorPorcentaje)) { msgDeErrores += "\n * El porcentajes de TNA a invertir debe ser mayor a cero"; }
                        //Convertir a decimal para validar el rango de 1 a 100
                        float valorPorcentaje = float.Parse(strValorPorcentaje);
                        if (valorPorcentaje < 1 || valorPorcentaje > 1000) {
                            msgDeErrores += "\n * El valor del porcentaje debe estar entre 1 y 100";
                        }

                        if (!string.IsNullOrEmpty(msgDeErrores)) {
                            Common.mostrarMensajeEnAlerta("Errores:" + msgDeErrores, this);
                            return;
                        }
                        rowToUpdate[columnName] = strValorPorcentaje;
                    }

                }
            }
            if (!string.IsNullOrEmpty(msgDeErrores)) {
                Common.mostrarMensajeEnAlerta("Errores:" + msgDeErrores, this);
                return;
            }
            // Close editing view and re-render updated data
            gvBancosTNA.EditIndex = -1;
            Session["sesionConDatosBancoTNA"] = dt;
            cargarGrillaBancosTNA();
        }

        protected void btnCalcularGanancias_Click(object sender, EventArgs e) {
            // 1. Obtener el importe a invertir
            String strCapitalAInvertir = Common.eliminarEspaciosDelTexto(txtCapitalAInvertir.Text);
            // 2. Validar el importe ingresado
            String msgDeErrores = String.Empty;
            if (string.IsNullOrEmpty(strCapitalAInvertir)) { msgDeErrores += "\n * Por favor complete el importe a invertir"; }
            if (!Common.esUnNroValidoMayorACero(strCapitalAInvertir)) { msgDeErrores += "\n * El importe a invertir debe ser número positivo"; }
            if (!Common.esUnNroValido(strCapitalAInvertir)) { msgDeErrores += "\n * El importe a invertir debe ser un número válido"; }
            if (!string.IsNullOrEmpty(msgDeErrores)) {
                Common.mostrarMensajeEnAlerta("Errores:" + msgDeErrores, this);
                return;
            }
            // 3. Obtener el TNA de la tabla gvBancosTNA y calcular las ganancias para cada banco y período
            float capitalAInvertir = float.Parse(strCapitalAInvertir);

            String bancoConMayorGanancia = String.Empty;
            float mayorGananciaTotal = 0.0f;
            DataTable dtGanancias = obtenerCabecera();
            DataTable dtBancosTNA = (DataTable)Session["sesionConDatosBancoTNA"];

            foreach (DataRow dr in dtBancosTNA.Rows) {
                String nombreBancoActual = dr["Banco"].ToString();
                if (String.IsNullOrEmpty(bancoConMayorGanancia)) {
                    bancoConMayorGanancia = nombreBancoActual;
                }
                float gananciaEsteBanco = 0.0f;

                // SIMPLIFICACIÓN: Creamos una fila vacía con la estructura de dtGanancias
                DataRow nuevaFila = dtGanancias.NewRow();
                nuevaFila["Banco"] = nombreBancoActual; // Asignamos el nombre del banco

                foreach (DataColumn col in dtBancosTNA.Columns) {
                    if (col.ColumnName != "Banco") {
                        // Limpiamos el % por si viene con formato de texto
                        string valorTNA = dr[col.ColumnName].ToString().Replace("%", "").Trim();
                        float porcentajeTNA = string.IsNullOrEmpty(valorTNA) ? 0.0f : float.Parse(valorTNA);

                        // Calcular la ganancia para este período
                        float gananciaPeriodo = capitalAInvertir * (porcentajeTNA / 100);
                        gananciaEsteBanco += gananciaPeriodo;

                        // SIMPLIFICACIÓN: Guardamos directamente en la celda correspondiente de la nueva fila
                        nuevaFila[col.ColumnName] = gananciaPeriodo;
                    }
                }

                // Agregamos la fila ya armada con todas sus celdas individuales al DataTable
                dtGanancias.Rows.Add(nuevaFila);

                if (gananciaEsteBanco > mayorGananciaTotal) {
                    mayorGananciaTotal = gananciaEsteBanco;
                    bancoConMayorGanancia = nombreBancoActual;
                }
            }

            // 4. Guardar en un DataTable

            // 5. Hacer visible la grilla de ganancias y enlazarla con los datos calculados
            lblResultado.Text = $"Conviene invertir en el {bancoConMayorGanancia} por tener mejores resultados para un capital de ${strCapitalAInvertir} con una ganancia total de {mayorGananciaTotal}";
            lblResultado.Visible = true;
            gvGanancias.Visible = true;
            gvGanancias.DataSource = dtGanancias;
            gvGanancias.DataBind();
        }
    }
}
