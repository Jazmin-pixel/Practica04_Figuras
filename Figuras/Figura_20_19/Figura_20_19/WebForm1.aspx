<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Figura_20_19.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>

    <asp:Label ID="lblProduct" runat="server" Text="Product">
    </asp:Label>

    <br />

    <asp:TextBox ID="txtProduct" runat="server" Width="250px">
    </asp:TextBox>

    <asp:Button 
        ID="btnFilter" 
        runat="server" 
        Text="Filter" OnClick="btnFilter_Click" />

    <br /><br />

    <asp:SqlDataSource 
        ID="srcProduct" 
        runat="server"
        ConnectionString="<%$ ConnectionStrings:SportsPlay %>"

        SelectCommand="
            SELECT ProductID, Product
            FROM Product
            WHERE Product LIKE '%' + @Product + '%'
            ORDER BY Product">

        <SelectParameters>

            <asp:SessionParameter Name="Product" SessionField="Product" Type="String" />

        </SelectParameters>

    </asp:SqlDataSource>

    <asp:ListBox
        ID="lstProduct"
        runat="server"
        Width="350px"
        Height="150px"
        DataSourceID="srcProduct"
        DataTextField="Product"
        DataValueField="ProductID">
    </asp:ListBox>
           </div>
    </form>
</body>
</html>
