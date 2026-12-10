using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class UIManage : MonoBehaviour {
    public Button hostBtn;
    public Button clientBtn;
    public TMP_Text statusText;
    public TMP_Text playersText;
    public Button colorBtn;
    public PlayerMovement player;

    void Start() {
        //Asociación de los botones con los métodos que ejecutan
        hostBtn.onClick.AddListener(StartHost);
        clientBtn.onClick.AddListener(StartClient);
        colorBtn.onClick.AddListener(ColorBtn);

        //Declaración de la conexión y desconexión y asoiación con el método updatePlayers
        NetworkManager.Singleton.OnClientConnectedCallback += UpdatePlayers;
        NetworkManager.Singleton.OnClientDisconnectCallback += UpdatePlayers;
    }
    //Inicia la sesión como servidor y cliente
    void StartHost() {
        NetworkManager.Singleton.StartHost();
        statusText.text = "Modo Host";
    }
    //Inicia la sesión como cliente
    void StartClient() {
        NetworkManager.Singleton.StartClient();
        statusText.text = "Modo cliente";
    }
    //Actualiza el listado de clientes cuando se conecta o desconecta
    void UpdatePlayers(ulong id) {
        playersText.text = "Jugadores Conectados: \n";
        foreach (var client in NetworkManager.Singleton.ConnectedClientsList) {
            playersText.text += "Cliente ID: " + client.ClientId + "\n";
        }
    }
    //Cambia el color del personaje asociado al cliente local
    void ColorBtn() {
        player = NetworkManager.Singleton.LocalClient.PlayerObject.GetComponent<PlayerMovement>(); //Obtenemos la instancia del jugador
        player.UpdateColorClientRPC(new Color(Random.value, Random.value, Random.value)); // Llamamos al método para actualizar el color pasandole como parámetro un color aleatorio 
    }
}
