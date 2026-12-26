using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class PressionarBotao : MonoBehaviour
{
    public UnityEvent proximoScript;
    private Vector3 deslocamento = new Vector3(-0.25f, 0f, 0f);
    private Vector3 posicao_0, posicao_1;
    private bool pressionado = false;

    void Start()
    {
        posicao_0 = transform.localPosition;
        posicao_1 = posicao_0 - deslocamento;
    }

    void Update(){
        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hit) && hit.transform == transform)
            {
                pressionado = true;
            }
        }
        
        if (Mouse.current.leftButton.wasReleasedThisFrame && pressionado)
        {
            pressionado = false;
            proximoScript?.Invoke();
        }

        Vector3 destino = pressionado ? posicao_1 : posicao_0;

        transform.localPosition = Vector3.Lerp(
            transform.localPosition, 
            destino, 
            Time.deltaTime * 12f
        );
    }
}