using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class UIManage : MonoBehaviour {
    public Button hostBtn;
    public Button clientBtn;
    public TMP_Text statusText;
    public TMP_Text playersText;

    void Start() {
        hostBtn.onClick.AddListener(StartHost);
        clientBtn.onClick.AddListener(StartClient);

        NetworkManager.Singleton.OnClientConnectedCallback += UpdatePlayers;
        NetworkManager.Singleton.OnClientDisconnectCallback += UpdatePlayers;
    }


    void StartHost() {
        NetworkManager.Singleton.StartHost();
        statusText.text = "Modo Host";
    }

    void StartClient() {
        NetworkManager.Singleton.StartClient();
        statusText.text = "Modo cliente";
    }

    void UpdatePlayers(ulong id) {
        playersText.text = "Jugadores Conectados: \n";
        foreach (var client in NetworkManager.Singleton.ConnectedClientsList) {
            playersText.text += "Cliente ID: " + client.ClientId + "\n"; 
            
        }
        
    }







}
