<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ListaDeBancosConTNA.aspx.cs" Inherits="ADBancos.ListaDeBancosConTNA" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="gvBancosTNA" runat="server" AutoGenerateColumns="true" CssClass="table-style">
            </asp:GridView>

        </div>
    </form>
</body>
</html>
