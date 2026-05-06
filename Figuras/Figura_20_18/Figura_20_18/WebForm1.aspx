<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Figura_20_18.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
   <form id="form1" runat="server">

    <asp:DropDownList 
        ID="ddlCategory" 
        runat="server" 
        AutoPostBack="true"
        DataSourceID="srcCategory"
        DataTextField="Category"
        DataValueField="CategoryID">
    </asp:DropDownList>

    <br /><br />

    <asp:SqlDataSource 
        ID="srcCategory" 
        runat="server" 
        ConnectionString="<%$ ConnectionStrings:SportsPlay %>"
        SelectCommand="
            SELECT CategoryID, Category 
            FROM Category
            ORDER BY Category">
    </asp:SqlDataSource>

    <asp:SqlDataSource 
        ID="srcProduct" 
        runat="server" 
        ConnectionString="<%$ ConnectionStrings:SportsPlay %>"
        SelectCommand="
            SELECT ProductID, Product 
            FROM Product
            WHERE CategoryID = @CategoryID
            ORDER BY Product">

        <SelectParameters>

            <asp:SessionParameter Name="CategoryID" SessionField="ddlCategory" Type="Int32" />

        </SelectParameters>

    </asp:SqlDataSource>

    <br />

    <asp:ListBox 
        ID="lstProduct" 
        runat="server" 
        DataSourceID="srcProduct"
        DataTextField="Product"
        DataValueField="ProductID">
    </asp:ListBox>

</form>
</body>
</html>