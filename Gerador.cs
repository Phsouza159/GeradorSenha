using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeradorSenha
{
    public class Gerador
    {
        public int  LENGHT_PASS = 45;
        public bool IS_CASE_SENTIVE = true;
        public bool IS_ESPECIAL_CARACTER = true;
        public bool IS_NUMERICO = true;

        const string CaracterEspecial = "!\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~";
        const string TextoCaracteres  = "abcdefghijklmnopqrstuvwxyz";

        public enum TIPO_CARACTER
        {
            INICIAL = 0,
            NUMERICO,
            ESPECIAL,
            NORMAL_MINUSCULO,
            NORMAL_MAISCULO
        }

        public string GerarSenha()
        {
            char[] senha = new char[this.LENGHT_PASS];

            TIPO_CARACTER tipoCaracter = TIPO_CARACTER.INICIAL;

            for (int i = 0; i < this.LENGHT_PASS; i++)
            {
                int MAX_TENTATIVA_CARACTER_NAO_REPETIDO = 10;
                char caracter = '\0';

                for (int j = 0; j < MAX_TENTATIVA_CARACTER_NAO_REPETIDO; j += 1)
                {
                    caracter = this.ProximoCaracter(ref tipoCaracter);
                    if (!senha.Contains(caracter)) break;
                }
           
                senha[i] = caracter;
            }

            return string.Join("", senha);
        }

        private char ProximoCaracter(ref TIPO_CARACTER tipoCaracter)
        {
            Random rd = new();

            int lengthTexto = TextoCaracteres.Length;
            int lengthEspecial = CaracterEspecial.Length;

            // DEFAULT
            char caracter = TextoCaracteres[rd.Next(0, lengthTexto)]; ;

            if (IS_ESPECIAL_CARACTER && rd.Next(0, 10) < 3
                && tipoCaracter != TIPO_CARACTER.NUMERICO)
            {
                caracter = rd.Next(0, 10).ToString()[0];
                tipoCaracter = TIPO_CARACTER.NUMERICO;
            }
            else if (IS_ESPECIAL_CARACTER && rd.Next(0, 2) == 1
                && tipoCaracter != TIPO_CARACTER.ESPECIAL)
            {
                caracter = CaracterEspecial[rd.Next(0, lengthEspecial)];
                tipoCaracter = TIPO_CARACTER.ESPECIAL;
            }
            else
            {

                if (IS_CASE_SENTIVE && rd.Next(0, 2) == 1
                    && tipoCaracter != TIPO_CARACTER.NORMAL_MAISCULO)
                {
                    caracter = char.ToUpper(TextoCaracteres[rd.Next(0, lengthTexto)]);
                    tipoCaracter = TIPO_CARACTER.NORMAL_MAISCULO;
                }
                else
                {
                    caracter = TextoCaracteres[rd.Next(0, lengthTexto)];
                    tipoCaracter = TIPO_CARACTER.NORMAL_MINUSCULO;
                }
            }

            return caracter;
        }
    }
}
