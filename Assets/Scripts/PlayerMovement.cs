using Unity.Netcode;
using UnityEngine;
//Garantiza que se dispone de los componentes Rigidbody y Renderer
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Renderer))]
public class PlayerMovement : NetworkBehaviour {
    [Header("Movimiento")]
    public float moveForce = 15f;
    public float maxSpeed = 50f;
    private Rigidbody rb;
    private Renderer render;

    //Obtiene las referencias de Renderer y Rigidbody
    void Awake() {
        rb = GetComponent<Rigidbody>();
        render = GetComponent<Renderer>();
    }

    //Se ejecuta cada ciclo y actualiza la posición de los jugadores
    void FixedUpdate() {
        if (IsOwner) {
            Vector3 force = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
            MoveRequestRPC(force);
        }
    }

    //Asigna un color aleatorio al personaje
    public void ChangeColorRandom() {
        if (render != null) {
            render.material.color = new Color(Random.value, Random.value, Random.value);
        }
    }

    //Se ejecuta cuando un network object se conecta a la red
    //Si es el servidor, asigna al personaje una posición aleatoria y también un color
    //Si es un cliente, le solicitan al servidor el color del personaje
    public override void OnNetworkSpawn() {
        base.OnNetworkSpawn();
        if (IsServer) {
            Vector3 renderPos = new Vector3(Random.Range(-5f, 5f), 3f, Random.Range(-5f, 5f));
            transform.position = renderPos;
            ChangeColorRandom();
        } else {
            RequestColorRPC();
        }
    }
    //Se ejecuta en el servidor para gestionar el movimiento de los personajes y comunica la posición al resto
    [Rpc(SendTo.Server)]
    private void MoveRequestRPC(Vector3 direction) {
        rb.AddForce(direction * moveForce, ForceMode.Force);
        if (rb.linearVelocity.magnitude > maxSpeed) {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
        UpdatePositionClientRPC(transform.position);
    }

    //Se ejecuta en los clientes y en el host para actualizar la posición 
    [Rpc(SendTo.ClientsAndHost)]
    private void UpdatePositionClientRPC(Vector3 position) {
        if (!IsServer) {
            transform.position = position;
        }
    }

    //Solicita al servidor el color del personaje
    [Rpc(SendTo.Server)]
    public void RequestColorRPC() {
        UpdateColorClientRPC(render.material.color);
    }

    //Comunica a los clientes y al host el color del perosnaje
    [Rpc(SendTo.ClientsAndHost)]
    public void UpdateColorClientRPC(Color color) {
        render.material.color = color;
    }
}
