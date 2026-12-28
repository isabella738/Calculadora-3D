using UnityEngine;
using System;

namespace Calculadora
{
    public class Resolvedor{
        struct Itens
        {
            public int tipo; // 0: numero, 1: soma, 2: sub, 3: mult, 4: div, 5: porcento, 6: sqrt, 7: ponto
            public double valor; // caso seja numero
        }

        static void ConverterSimbolos(string s, Itens[] item, ref int tam, ref bool error)
        {
            /*
                Para a leitura dos numeros, cada novo algarismo lido é adicionado à variável num, conforme o valor de 
                'point'. Existem duas condições de parada nesta leitura:
                1. encontrou simbolo que não é número;
                2. o algarismo atual é o último caractere da string

                Este algoritmo também já faz as operacoes de raiz quadrada
            */

            double num = 0;
            int numSize = 0;
            int point = 0;

            if(s.Length >= 16)
            {
                error = true;
                Debug.Log("Expressão grande demais.");
                return;
            }

            for(int k=0; k < s.Length; k++)
            {
                bool readingNumber = false;
                int tipo=0;

                switch (s[k])
                {
                    case '+': tipo=1; break;
                    case '-': tipo=2; break;
                    case 'x': tipo=3; break;
                    case '/': tipo=4; break;
                    case '%': tipo=5; break;
                    case '√': tipo=6; break;
                    case '.': tipo=7; point = 1; readingNumber = true; break;
                    default : 
                        readingNumber = true;
                        numSize ++;
                        double add = s[k] - '0';

                        if(point == 0) num *= 10;
                        else {add /= Math.Pow(10.0, (double)point); point++;}

                        num += add;
                        break;
                }

                if(!readingNumber || k == s.Length-1) //condições de parada
                {
                    if (numSize > 0)
                    {
                        item[tam].tipo = 0;
                        item[tam].valor = num;
                        tam++;

                        num = 0;
                        numSize = 0;
                        point = 0;
                    }

                    if(k != s.Length-1)
                    {
                        //se o caractere não é o último, o atual deve ser um operador
                        item[tam].tipo = tipo;
                        tam++;
                    }
                    else if(tipo != 0)
                    {
                        error = true;
                        Debug.Log("Terminou com operador");
                        return;
                    }
                }
            } 
            tam++;

            // calculo de raizes quadradas
            for(int i=0; i < tam; i++)
            {
                if(item[i].tipo == 6)
                {
                    if(i == tam-1 || item[i+1].tipo != 0)
                    {
                        error = true;
                        Debug.Log("Raiz quadrada no final ou não calcula número");
                        return;
                    }

                    if(item[i+1].valor < 0){
                        error = true;
                        Debug.Log("Raiz de numero negativo");
                        return;
                    }

                    item[i].valor = Math.Sqrt(item[i+1].valor);
                    item[i].tipo = 0;
                    tam--;
                    for(int j=i+1; j < tam; j++) item[j] = item[j+1];
                    i--;
                }
            }
        }
        
        static double Calculos(Itens[] item, int k, ref bool error)
        {
            double num = item[0].valor;
            for(int i=0; i<k; i++)
            {
                if(
                    (item[i].tipo != 0 && i == k-1) || // ultimo item não deve ser operador
                    (i == 0  && item[i].tipo != 0) || // primeiro item deve ser número
                    (item[i].tipo != 0 && (item[i-1].tipo != 0 || item[i+1].tipo != 0)) // o antecessor e sucessor de um 
                    // operador devem ser números
                )
                { 
                    error = true;
                    Debug.Log("Erro de operadores em 'Calculos'");
                    break;
                }

                switch (item[i].tipo)
                {
                    case 1: num += item[i+1].valor; break;
                    case 2: num -= item[i+1].valor; break;
                    case 3: num *= item[i+1].valor; break;
                    case 4: 
                        if(item[i+1].valor == 0)
                        {
                            error = true;
                            Debug.Log("Divisao por zero");
                            return 0;
                        }
                        num /= item[i+1].valor; break;
                    case 5: num /= 100; num *= item[i+1].valor; break;
                }
            }
            return num;
        }
        
        public static string Resultado(string s)
        {
            Itens[] item = new Itens[100];
            int k=0;
            bool error = false;

            ConverterSimbolos(s, item, ref k, ref error);
            if(error)
            { 
                Debug.Log("Erro."); return "error";
            }

            double result = Calculos(item, k, ref error);

            if(error) return "error";
            else return result.ToString();

        }
    }   
}