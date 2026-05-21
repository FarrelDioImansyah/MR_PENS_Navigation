using UnityEngine;
using Fusion;

public class ColocatedPlayerSync : NetworkBehaviour
{
    [Header("References (Diisi Otomatis saat Spawn)")]
    private Transform _mapSpaceTransform;
    private Transform _localCenterEyeAnchor;
    private Transform _localLeftHand;
    private Transform _localRightHand;

    [Header("Avatar Visuals (Prefab Anak)")]
    [SerializeField] private GameObject headVisual;
    [SerializeField] private GameObject leftHandVisual;
    [SerializeField] private GameObject rightHandVisual;

    // Variabel jaringan Photon Fusion yang disinkronkan secara otomatis
    [Networked] private Vector3 NetworkedHeadPos { get; set; }
    [Networked] private Quaternion NetworkedHeadRot { get; set; }

    [Networked] private Vector3 NetworkedLeftHandPos { get; set; }
    [Networked] private Quaternion NetworkedLeftHandRot { get; set; }

    [Networked] private Vector3 NetworkedRightHandPos { get; set; }
    [Networked] private Quaternion NetworkedRightHandRot { get; set; }

    public override void Spawned()
    {
        // 1. Cari Map Space yang ada di scene sebagai acuan jangkar bersama
        GameObject mapSpaceObj = GameObject.Find("Map Space");
        if (mapSpaceObj != null)
        {
            _mapSpaceTransform = mapSpaceObj.transform;
            // Jadikan prefab ini sebagai anak dari Map Space agar hierarkinya benar
            transform.SetParent(_mapSpaceTransform, false);
        }
        else
        {
            Debug.LogError("Gagal menemukan GameObject 'Map Space' di Scene!");
        }

        // 2. Jika ini adalah device kita sendiri (Local Player)
        if (Object.HasStateAuthority)
        {
            // Sembunyikan visual avatar kita sendiri agar tidak menghalangi pandangan VR
            if (headVisual) headVisual.SetActive(false);
            if (leftHandVisual) leftHandVisual.SetActive(false);
            if (rightHandVisual) rightHandVisual.SetActive(false);

            // Cari referensi tracking dari Multiset Rig di scene
            _localCenterEyeAnchor = GameObject.Find("CenterEyeAnchor")?.transform;
            _localLeftHand = GameObject.Find("LeftHandAnchor")?.transform;
            _localRightHand = GameObject.Find("RightHandAnchor")?.transform;
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (_mapSpaceTransform == null) return;

        // JIKA INI ADALAH DEVICE KITA (Kirim data ke internet)
        if (Object.HasStateAuthority)
        {
            // Sinkronisasi Kepala (Kamera)
            if (_localCenterEyeAnchor != null)
            {
                NetworkedHeadPos = _mapSpaceTransform.InverseTransformPoint(_localCenterEyeAnchor.position);
                NetworkedHeadRot = Quaternion.Inverse(_mapSpaceTransform.rotation) * _localCenterEyeAnchor.rotation;
            }

            // Sinkronisasi Tangan Kiri
            if (_localLeftHand != null)
            {
                NetworkedLeftHandPos = _mapSpaceTransform.InverseTransformPoint(_localLeftHand.position);
                NetworkedLeftHandRot = Quaternion.Inverse(_mapSpaceTransform.rotation) * _localLeftHand.rotation;
            }

            // Sinkronisasi Tangan Kanan
            if (_localRightHand != null)
            {
                NetworkedRightHandPos = _mapSpaceTransform.InverseTransformPoint(_localRightHand.position);
                NetworkedRightHandRot = Quaternion.Inverse(_mapSpaceTransform.rotation) * _localRightHand.rotation;
            }
        }
    }

    // RenderUpdate berjalan setiap frame untuk memperhalus gerakan visual di layar
    public override void Render()
    {
        if (_mapSpaceTransform == null) return;

        // JIKA INI ADALAH PLAYER LAIN (Terima data dari internet dan ubah ke dunia nyata kita)
        if (!Object.HasStateAuthority)
        {
            // Update Posisi Kepala Avatar Pemain Lain
            if (headVisual != null)
            {
                headVisual.transform.position = _mapSpaceTransform.TransformPoint(NetworkedHeadPos);
                headVisual.transform.rotation = _mapSpaceTransform.rotation * NetworkedHeadRot;
            }

            // Update Posisi Tangan Kiri Avatar Pemain Lain
            if (leftHandVisual != null)
            {
                leftHandVisual.transform.position = _mapSpaceTransform.TransformPoint(NetworkedLeftHandPos);
                leftHandVisual.transform.rotation = _mapSpaceTransform.rotation * NetworkedLeftHandRot;
            }

            // Update Posisi Tangan Kanan Avatar Pemain Lain
            if (rightHandVisual != null)
            {
                rightHandVisual.transform.position = _mapSpaceTransform.TransformPoint(NetworkedRightHandPos);
                rightHandVisual.transform.rotation = _mapSpaceTransform.rotation * NetworkedRightHandRot;
            }
        }
    }
}