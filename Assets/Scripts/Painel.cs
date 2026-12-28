using UnityEngine;
using TMPro;

namespace PainelNamespace
{
    public class Painel : MonoBehaviour
    {
        [SerializeField] private TMP_Text original;
        public static string novo_texto = "";
        public static TMP_Text painel;

        void Awake(){
            painel = original;
            painel.text = "0";
        }

        public static void AtualizarPainel(string s){
            painel.text = s;
        }
    }
}
