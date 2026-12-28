using UnityEngine;
using System;
using Calculadora;
using PainelNamespace;

namespace Buffer
{
    public class TeclaIgual : MonoBehaviour
    {
        public static string buf = "0";

        public void Resultado()
        {
            buf = Resolvedor.Resultado(buf);

            Painel.AtualizarPainel(buf);
            Debug.Log(buf);

            if(buf == "error") buf = "";
        }
    }
}