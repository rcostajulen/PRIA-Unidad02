using Unity.Netcode;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]

[RequireComponent(typeof(Renderer))]
public class PlayerMovement : NetworkBehaviour {
    [Header("Movimiento")]
    public float moveForce = 15f;
    public float maxSpeed = 50f;
    private Rigidbody rb;
    private Renderer render;

    void Awake() {
        rb = GetComponent<Rigidbody>();
        render = GetComponent<Renderer>();
    }

    void FixedUpdate() {
        if (IsOwner) {
            Vector3 force = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
            MoveRequestRPC(force);
            UpdateColorClientRPC(render.material.color);
        }
    }

    public void ChangeColorRandom() {
        if (render != null) {
            render.material.color = new Color(Random.value, Random.value, Random.value);
        }
    }

    public override void OnNetworkSpawn() {
        base.OnNetworkSpawn();
        if (IsServer) {
            Vector3 renderPos = new Vector3(Random.Range(-5f, 5f), 3f, Random.Range(-5f, 5f));
            transform.position = renderPos;
        }
        ChangeColorRandom();
    }

    [Rpc(SendTo.Server)]
    private void MoveRequestRPC(Vector3 direction) {
        rb.AddForce(direction * moveForce, ForceMode.Force);
        if (rb.linearVelocity.magnitude > maxSpeed) {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
        UpdatePositionClientRPC(transform.position);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void UpdatePositionClientRPC(Vector3 position) {
        if (!IsServer) {
            transform.position = position;
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    public void UpdateColorClientRPC(Color color) {
        render.material.color = color;
    }
}
