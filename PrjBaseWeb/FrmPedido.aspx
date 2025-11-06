<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FrmPedido.aspx.cs" Inherits="PrjCalculadoraWeb.FrmPedido" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table>
                <tr>
                    <td colspan="2">
                        <hr />
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align:center">
                        <asp:Label ID="lbtitutlo" runat="server" style="font-size:large"  Text="Pedidos do Depósito de bebidas XPTO"/>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <hr />
                    </td>
                </tr>
                <tr>
                    <td style="width:10%">
                        <asp:Label ID="lbCliente" runat="server" Text="Cliente:" />
                    </td>
                    <td  colspan="3">
                        <asp:DropDownList ID="comboCliente" runat="server" width="200px"/> 
                    </td>
                </tr>
                <tr>
                    <td style="width:10%">
                        <asp:Label ID="lbFornecedor" runat="server" Text="Fornecedor:" />
                    </td>
                    <td  colspan="3">
                        <asp:DropDownList ID="comboFornecedor" runat="server" width="200px" AutoPostBack="true"/> 
                    </td>
                </tr>
                <tr>
                    <td style="width:10%">
                        <asp:Label ID="lbProduto" runat="server" Text="Produto:" />
                    </td>
                    <td  colspan="3">
                        <asp:DropDownList ID="comboProduto" runat="server" width="200px"/> 
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
