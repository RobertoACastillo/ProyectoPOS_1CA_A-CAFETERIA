using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace ProyectoPOS_1CA_A.CapaEntidades
{
    public static class Validaciones
    {
        //valida que el dato sea entero
        public static bool EsEntero(string s)
        {
            int numero;
            return int.TryParse(s, out numero);
        }
        //valida que el dato sea decimal
        public static bool EsDecimal(string s)
        {
            decimal numero;
            return decimal.TryParse(s, out numero);
        }
        //valida direccion de correo electronico
        public static bool EsCorreoValido(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;
            //expresion regular para validar correo
            var patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, patron);
        }

        public static bool EsTexto(string s)
        {
            
            if (string.IsNullOrWhiteSpace(s))
                return false;
            //expresion regular para validar correo
            var patron = @"abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
            return Regex.IsMatch(s, patron);


        }
        
    }
}
