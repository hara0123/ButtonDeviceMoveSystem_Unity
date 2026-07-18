using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Main : MonoBehaviour
{
    public TextMeshProUGUI debugText_;
    public TextMeshProUGUI IPAddrText_;
    public TextMeshProUGUI receivedText_;

    [SerializeField] int port_ = 55555;

    TcpListener listener_;
    CancellationTokenSource cts_;

    readonly ConcurrentQueue<string> rxQueue_ = new ConcurrentQueue<string>();

    public bool[,] motorCommand_ = new bool[3, 3] {
        {false, false, false}, // ���[�^�[1�A���A���A��~
        {false, false, false}, // ���[�^�[2�A���A���A��~
        {false, false, false}, // ���[�^�[3�A���A���A��~
    };

    private void Awake()
    {
        Application.runInBackground = true;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    async void Start()
    {
        debugText_.text = "Start";

        IPAddrText_.text = GetPreferredLocalIPv4();
        receivedText_.text = "Receive";

        cts_ = new CancellationTokenSource();

        listener_ = new TcpListener(IPAddress.Any, port_);
        listener_.Start();
        Debug.Log($"[Server] Listening on 0.0.0.0:{port_}");

        try
        {
            // �����N���C�A���g���󂯕t����
            while (!cts_.IsCancellationRequested)
            {
                TcpClient client = await listener_.AcceptTcpClientAsync();
                Debug.Log("[Server] Client connected");

                // �N���C�A���g���ƂɎ�M���[�v�𑖂点��i�Ҏ󃋁[�v�͎~�߂Ȃ��j
                _ = HandleClientAsync(client, cts_.Token);
            }
        }
        catch (ObjectDisposedException)
        {
            // Stop()��Accept�����������Ƃ����ɗ���\������A����
        }
        catch (Exception ex)
        {
            Debug.LogError("[Server] Accept loop error: " + ex);
        }
    }

    // Update is called once per frame
    void Update()
    {
        var currentKey = Keyboard.current;
        if (currentKey == null)
            return;

        if (currentKey.qKey.wasPressedThisFrame)
        {
            // ���[�^�[1�F��
            motorCommand_[0, 0] = true;
        }
        if (currentKey.eKey.wasPressedThisFrame)
        {
            // ���[�^�[1�F��
            motorCommand_[0, 1] = true;
        }
        if (currentKey.wKey.wasPressedThisFrame)
        {
            // ���[�^�[1�F��~
            motorCommand_[0, 2] = true;
        }

        if (currentKey.aKey.wasPressedThisFrame)
        {
            // ���[�^�[2�F��
            motorCommand_[1, 0] = true;
        }
        if (currentKey.dKey.wasPressedThisFrame)
        {
            // ���[�^�[2�F��
            motorCommand_[1, 1] = true;
        }
        if (currentKey.sKey.wasPressedThisFrame)
        {
            // ���[�^�[2�F��~
            motorCommand_[1, 2] = true;
        }

        if (currentKey.zKey.wasPressedThisFrame)
        {
            // ���[�^�[3�F��
            motorCommand_[2, 0] = true;
        }
        if (currentKey.cKey.wasPressedThisFrame)
        {
            // ���[�^�[3�F��
            motorCommand_[2, 1] = true;
        }
        if (currentKey.xKey.wasPressedThisFrame)
        {
            // ���[�^�[3�F��~
            motorCommand_[2, 2] = true;
        }

        while (rxQueue_.TryDequeue(out var msg))
        {
            receivedText_.text = msg;
            int motNo;
            int behavior;
            bool result = Decode(msg, out motNo, out behavior);
            if (result)
            {
                motorCommand_[motNo, behavior] = true;
            }
            Debug.Log("result:" + result.ToString() + ", motNo:" + motNo.ToString() + ", beh.:" + behavior.ToString());
        }
    }

    bool Decode(string msg, out int motNo, out int behavior)
    {
        // ���M������t�H�[�}�b�g Mot[n],[x]E
        // ��F���[�^�[1�𐳓]�����遁Mot1,0E
        if (msg.Length != 7)
        {
            motNo = -1;
            behavior = -1;
            return false;
        }

        if (msg[0] != 'M' || msg[1] != 'o' || msg[2] != 't' || msg[4] != ',' || msg[6] != 'E')
        {
            motNo = -1;
            behavior = -1;
            return false;
        }

        motNo = msg[3] - '0';
        behavior = msg[5] - '0';

        // �͈͊O�`�F�b�N�AmotNo�Ebehavior�Ƃ���0�`2
        if (motNo < 0 || motNo > 2 || behavior < 0 || behavior > 2)
        {
            motNo = -1;
            behavior = -1;
            return false;
        }
        else
            return true;
    }

    public static string GetPreferredLocalIPv4()
    {
        using (var s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, 0))
        {
            // �O�֏o��Ƃ��Ɏg�����[�J��IP���I�΂��A���ۂ̒ʐM�͂��Ȃ�
            s.Connect("8.8.8.8", 65530);
            return ((IPEndPoint)s.LocalEndPoint).Address.ToString();
        }
    }

    async Task HandleClientAsync(TcpClient client, CancellationToken ct)
    {
        using (client)
        using (NetworkStream stream = client.GetStream())
        {
            var buf = new byte[4096];
            var sb = new StringBuilder();

            try
            {
                while (!ct.IsCancellationRequested)
                {
                    int n = await stream.ReadAsync(buf, 0, buf.Length, ct);
                    if (n == 0)
                        break; // �ؒf

                    sb.Append(Encoding.UTF8.GetString(buf, 0, n));

                    // ���s��؂�Ŏ��o���i\n�j
                    while (true)
                    {
                        string s = sb.ToString();
                        int idx = s.IndexOf('\n');
                        if (idx < 0) break;

                        string line = s.Substring(0, idx).TrimEnd('\r'); // \r\n�΍�
                        sb.Remove(0, idx + 1);

                        rxQueue_.Enqueue(line);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // ����I��
            }
            catch (System.IO.IOException)
            {
                // �N���C�A���g�ؒf����
            }
            catch (ObjectDisposedException)
            {
                // �I��
            }
            catch (Exception ex)
            {
                Debug.LogError("[Server] Client loop error: " + ex);
            }
        }

        Debug.Log("[Server] Client disconnected");
    }

    void OnDestroy()
    {
        try
        {
            cts_?.Cancel();
            listener_?.Stop();
        }
        catch { }
    }
}
