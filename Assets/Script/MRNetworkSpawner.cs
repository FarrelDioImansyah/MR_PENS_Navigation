using UnityEngine;
using Fusion;
using System.Threading.Tasks;

public class MRNetworkSpawner : MonoBehaviour
{
    [SerializeField] private NetworkPrefabRef playerPrefab; // Masukkan prefab player kamu di sini
    private NetworkRunner _runner;

    async void Start()
    {
        // Menunggu sejenak memastikan sistem siap, atau kamu bisa panggil fungsi 
        // StartNetwork() ini tepat setelah skrip MultiSet kamu menyatakan status "Localized" sukses.
        await Task.Delay(2000);
        StartNetwork();
    }

    async void StartNetwork()
    {
        // Membuat Network Runner baru untuk Photon Fusion
        _runner = gameObject.AddComponent<NetworkRunner>();
        _runner.ProvideInput = true;

        // Memulai koneksi dengan Shared Mode (Sangat direkomendasikan untuk VR/MR kasual)
        var result = await _runner.StartGame(new StartGameArgs()
        {
            GameMode = GameMode.Shared,
            SessionName = "ColocatedMR_Room", // Nama room bebas
            SceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>()
        });

        if (result.Ok)
        {
            Debug.Log("Koneksi Photon Fusion Berhasil!");
            // Spawn player kita sendiri ke dalam network
            _runner.Spawn(playerPrefab, Vector3.zero, Quaternion.identity, _runner.LocalPlayer);
        }
        else
        {
            Debug.LogError($"Gagal koneksi ke Photon: {result.ShutdownReason}");
        }
    }
}