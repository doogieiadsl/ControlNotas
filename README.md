# ControlNotas
// Usamos el control Error Provider (Activa un icono junto al control que le indiquemos que presenta un eror al validarlo y le agregamos el mensaje de error que deseamos)
// Utilizamos una clase en C# propia de Visual Basic para validar un control de texto que solo permita caracteres numericos 
if (Information.IsNumeric(txtalumno.Text))
// o sen su caso solo caracteres de texto
if (!Information.IsNumeric(txtalumno.Text))
en ambos casos agregamos el using: using Microsoft.VisualBasic;
