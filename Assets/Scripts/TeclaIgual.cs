using UnityEngine;
using System;
using Calculadora;

namespace Buffer
{
    public class TeclaIgual : MonoBehaviour
    {
        public static string buf;
        public void Resultado()
        {
            Debug.Log(Resolvedor.Resultado(buf));
        }
    }
}