<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CategoryUserArraySessionVariables.aspx.cs" Inherits="ASPCONSOLJORGE.CategoryUserArraySessionVariables" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Manejo de Sesiones con Arreglos</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Consulta de Categorías</h2>
            
            <asp:Button ID="btnInit" runat="server" Text="Cargar Datos de Prueba" OnClick="btnInit_Click" />
            <br /><br />

            <label>Ingrese el índice (0-4):</label>
            <asp:TextBox ID="txtIndex" runat="server"></asp:TextBox>
            <asp:Button ID="btnLookup" runat="server" Text="Buscar Categoría" OnClick="btnLookup_Click" />
            
            <br /><br />
            <strong>Resultado:</strong> 
            <asp:Label ID="lblCategory" runat="server" Text="Esperando consulta..."></asp:Label>
        </div>
    </form>
</body>
</html>