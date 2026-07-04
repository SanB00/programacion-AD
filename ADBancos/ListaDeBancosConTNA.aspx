<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ListaDeBancosConTNA.aspx.cs" Inherits="ADBancos.ListaDeBancosConTNA" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h3>Análisis de Datos 2026 - Burgos Santiago</h3>
            <hr />
        </div>
        <div>
            <h1>Capital a Invertir</h1>
            <asp:TextBox ID="txtCapitalAInvertir" runat="server" placeholder="Ingrese el capital a invertir. Ejemplo: 500" Font-Bold="True" Font-Size="Medium" Height="31px" Width="334px"></asp:TextBox>

            <br />
            <asp:Button ID="btnCalcularGanancias" runat="server" Height="28px" OnClick="btnCalcularGanancias_Click" Text="Calcular Ganancias" Width="342px" />

            <br />
            <br />
            <h2>Lista de Bancos con TNA</h2>
            <asp:GridView ID="gvBancosTNA" runat="server"
                AutoGenerateColumns="true"
                AutoGenerateEditButton="true"
                DataKeyNames="Banco"
                OnRowEditing="gvBancosTNA_RowEditing"
                OnRowCancelingEdit="gvBancosTNA_RowCancelingEdit"
                OnRowUpdating="gvBancosTNA_RowUpdating"
                CssClass="table-style">
            </asp:GridView>

            <br />
            <h1>GANANCIAS</h1>
            <br />
            <h3>
                <asp:Label ID="lblResultado" runat="server" Text=""></asp:Label>
            </h3>
            <asp:GridView ID="gvGanancias" runat="server"
                AutoGenerateColumns="true"
                Visible="false"
                CssClass="table-style">
            </asp:GridView>
        </div>
    </form>
</body>
</html>
