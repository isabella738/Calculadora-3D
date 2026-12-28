using UnityEngine;
using Buffer;
using System;
using PainelNamespace;

public class Teclas : MonoBehaviour
{
    public enum Acoes
    {
        _0, _1, _2, _3, _4, _5, _6, _7, _8, _9,
        clear, sqrt, porcento, divisao, mult, sub, soma, ponto
    }

    public Acoes tecla = Acoes.clear;

    public void Iniciar()
    {

        if(tecla == Acoes.clear)
        {
            Debug.Log("Clear\n");
            TeclaIgual.buf = "";
            Painel.AtualizarPainel("0");
            return;
        }
        
        if(TeclaIgual.buf.Length >= 16) return;
        
        string s = tecla switch
        {
            Acoes.sqrt => "√",
            Acoes.porcento => "%",
            Acoes.divisao => "/",
            Acoes.mult => "x",
            Acoes.sub => "-",
            Acoes.soma => "+",
            Acoes.ponto => ".",
            _ => tecla.ToString().Replace("_", "")
        };

        Debug.Log(s);
        TeclaIgual.buf += s;
        Painel.AtualizarPainel(TeclaIgual.buf);
    }
}