<%@ Page Language="C#" AutoEventWireup="true"
CodeBehind="Calculadora.aspx.cs"
Inherits="CalculadoraVeronica.Calculadora" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta charset="utf-8" />

<title>Calculadora Web</title>

<style>

body {
    font-family: 'Century Gothic', Arial, sans-serif;
    background: linear-gradient(
        135deg,
        #ffd6e8,
        #f8d5ff,
        #e7d7ff
    );
    margin: 0;
    padding: 40px;
}

.calculadora {
    width: 380px;
    margin: auto;
    background: #fff9fc;
    padding: 25px;
    border-radius: 25px;
    border: 3px solid #ffd6e8;
    box-shadow: 0px 10px 30px rgba(255, 105, 180, 0.30);
}

.titulo {
    text-align: center;
    color: #d63384;
    margin-bottom: 20px;
    font-size: 42px;
    font-weight: bold;
}

.pantalla {
    width: 100%;
    height: 70px;
    font-size: 32px;
    text-align: right;
    border-radius: 15px;
    border: 2px solid #ffc0cb;
    background-color: #fffdfd;
    color: #c2185b;
    box-sizing: border-box;
    padding-right: 10px;
    margin-bottom: 15px;
}

.fila {
    display: flex;
    justify-content: center;
}

.btn {
    width: 80px;
    height: 60px;
    margin: 4px;
    border: none;
    border-radius: 18px;
    font-size: 22px;
    cursor: pointer;
    transition: all 0.2s ease;
}

.btn:hover {
    transform: scale(1.05);
}

/* Botones numéricos */

.numero {
    background: #ffe5ec;
    color: #c2185b;
    font-weight: bold;
}

.numero:hover {
    background: #ffd1dc;
}

/* Operadores */

.operador {
    background: #ff69b4;
    color: white;
    font-weight: bold;
}

.operador:hover {
    background: #e75480;
}

/* Igual */

.igual {
    background: #ff1493;
    color: white;
    font-weight: bold;
}

.igual:hover {
    background: #d1117d;
}

/* Limpiar */

.limpiar {
    background: #ff6b81;
    color: white;
    font-weight: bold;
}

.limpiar:hover {
    background: #e55067;
}

/* Operaciones especiales */

.especial {
    background: #b388eb;
    color: white;
    font-weight: bold;
}

.especial:hover {
    background: #9c6ade;
}

/* Fibonacci */

.fibonacci {
    width: 340px;
    height: 50px;
    border: none;
    border-radius: 18px;
    background: #d291ff;
    color: white;
    font-size: 18px;
    font-weight: bold;
    cursor: pointer;
}

.fibonacci:hover {
    background: #bb6ef2;
}

.resultado {
    display: block;
    margin-top: 18px;
    text-align: center;
    font-size: 22px;
    font-weight: bold;
    color: #c2185b;
}

</style>

</head>

<body>

<form id="form1" runat="server">

<div class="calculadora">

<h1 class="titulo">Calculadora Web</h1>

<asp:TextBox
    ID="txtPantalla"
    runat="server"
    CssClass="pantalla">
</asp:TextBox>

<div class="fila">

    <asp:Button
        ID="btn7"
        runat="server"
        Text="7"
        CssClass="btn numero"
        OnClick="Numero_Click" />

    <asp:Button
        ID="btn8"
        runat="server"
        Text="8"
        CssClass="btn numero"
        OnClick="Numero_Click" />

    <asp:Button
        ID="btn9"
        runat="server"
        Text="9"
        CssClass="btn numero"
        OnClick="Numero_Click" />

    <asp:Button
        ID="btnDividir"
        runat="server"
        Text="÷"
        CssClass="btn operador"
        OnClick="btnDividir_Click" />

</div>

<div class="fila">

    <asp:Button
        ID="btn4"
        runat="server"
        Text="4"
        CssClass="btn numero"
        OnClick="Numero_Click" />

    <asp:Button
        ID="btn5"
        runat="server"
        Text="5"
        CssClass="btn numero"
        OnClick="Numero_Click" />

    <asp:Button
        ID="btn6"
        runat="server"
        Text="6"
        CssClass="btn numero"
        OnClick="Numero_Click" />

    <asp:Button
        ID="btnMultiplicar"
        runat="server"
        Text="×"
        CssClass="btn operador"
        OnClick="btnMultiplicar_Click" />

</div>

<div class="fila">

    <asp:Button
        ID="btn1"
        runat="server"
        Text="1"
        CssClass="btn numero"
        OnClick="Numero_Click" />

    <asp:Button
        ID="btn2"
        runat="server"
        Text="2"
        CssClass="btn numero"
        OnClick="Numero_Click" />

    <asp:Button
        ID="btn3"
        runat="server"
        Text="3"
        CssClass="btn numero"
        OnClick="Numero_Click" />

    <asp:Button
        ID="btnRestar"
        runat="server"
        Text="-"
        CssClass="btn operador"
        OnClick="btnRestar_Click" />

</div>

<div class="fila">

    <asp:Button
        ID="btn0"
        runat="server"
        Text="0"
        CssClass="btn numero"
        OnClick="Numero_Click" />

    <asp:Button
        ID="btnLimpiar"
        runat="server"
        Text="C"
        CssClass="btn limpiar"
        OnClick="btnLimpiar_Click" />

    <asp:Button
        ID="btnIgual"
        runat="server"
        Text="="
        CssClass="btn igual"
        OnClick="btnIgual_Click" />

    <asp:Button
        ID="btnSumar"
        runat="server"
        Text="+"
        CssClass="btn operador"
        OnClick="btnSumar_Click" />

</div>

<br />

<div class="fila">

    <asp:Button
        ID="btnPotencia2"
        runat="server"
        Text="x²"
        CssClass="btn especial"
        OnClick="btnPotencia2_Click" />

    <asp:Button
        ID="btnPotencia3"
        runat="server"
        Text="x³"
        CssClass="btn especial"
        OnClick="btnPotencia3_Click" />

    <asp:Button
        ID="btnRaiz"
        runat="server"
        Text="√"
        CssClass="btn especial"
        OnClick="btnRaiz_Click" />

    <asp:Button
        ID="btnFactorial"
        runat="server"
        Text="n!"
        CssClass="btn especial"
        OnClick="btnFactorial_Click" />

</div>

<br />

<div class="fila">

    <asp:Button
        ID="btnFibonacci"
        runat="server"
        Text="Fibonacci"
        CssClass="fibonacci"
        OnClick="btnFibonacci_Click" />

</div>

<asp:Label
    ID="lblResultado"
    runat="server"
    CssClass="resultado">
</asp:Label>

</div>

</form>

</body>
</html>