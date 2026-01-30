using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Main : MonoBehaviour
{
    public TextMeshProUGUI debugText_;

    public bool[,] motorCommand_ = new bool[3, 3] {
        {false, false, false}, // モーター1、←、→、停止
        {false, false, false}, // モーター2、←、→、停止
        {false, false, false}, // モーター3、←、→、停止
    };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        debugText_.text = "Start";
    }

    // Update is called once per frame
    void Update()
    {
        var currentKey = Keyboard.current;
        if (currentKey == null)
            return;

        if (currentKey.qKey.wasPressedThisFrame)
        {
            // モーター1：←
            motorCommand_[0, 0] = true;
        }
        if (currentKey.eKey.wasPressedThisFrame)
        {
            // モーター1：→
            motorCommand_[0, 1] = true;
        }
        if (currentKey.wKey.wasPressedThisFrame)
        {
            // モーター1：停止
            motorCommand_[0, 2] = true;
        }

        if (currentKey.aKey.wasPressedThisFrame)
        {
            // モーター2：←
            motorCommand_[1, 0] = true;
        }
        if (currentKey.dKey.wasPressedThisFrame)
        {
            // モーター2：→
            motorCommand_[1, 1] = true;
        }
        if (currentKey.sKey.wasPressedThisFrame)
        {
            // モーター2：停止
            motorCommand_[1, 2] = true;
        }

        if (currentKey.zKey.wasPressedThisFrame)
        {
            // モーター3：←
            motorCommand_[2, 0] = true;
        }
        if (currentKey.cKey.wasPressedThisFrame)
        {
            // モーター3：→
            motorCommand_[2, 1] = true;
        }
        if (currentKey.xKey.wasPressedThisFrame)
        {
            // モーター3：停止
            motorCommand_[2, 2] = true;
        }
    }
}
