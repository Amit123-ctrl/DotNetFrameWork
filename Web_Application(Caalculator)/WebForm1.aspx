<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Web_Application_Caalculator_.WebForm1" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Calculator</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:TextBox ID="txtNumber1" runat="server" />
            <asp:DropDownList ID="ddlOperator" runat="server">
                <asp:ListItem Value="+">Addition</asp:ListItem>
                <asp:ListItem Value="-">Substraction</asp:ListItem>
                <asp:ListItem Value="*">Multiplication</asp:ListItem>
                <asp:ListItem Value="/">Division</asp:ListItem>
            </asp:DropDownList>
            <asp:TextBox ID="txtNumber2" runat="server" />
            <asp:Button ID="btnCalculate" runat="server" Text="Calculate" OnClick="btnCalculate_Click" />
            <br />
            <asp:Label ID="lblResult" runat="server" />
        </div>
    </form>
</body>
</html>