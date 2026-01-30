// Unityでシリアル通信で送られてくるデータをデコードする雛形
// 2025_8月Ver.


using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class DoSomething : MonoBehaviour
{
    // 制御対象のオブジェクト用に宣言しておいて、Start関数内で名前で検索
    GameObject targetObject;

    // 制御対象にアタッチされたスクリプト
    Main targetScript; // この記述ではアタッチするGameObjectにMainスクリプトがアタッチされている必要がある

    // シリアル通信のクラス、クラス名は正しく書くこと
    public SerialHandler serialHandler;

    void Start()
    {
        // 制御対象のオブジェクトを取得、このオブジェクトにMain.csが関連付けられている
        targetObject = GameObject.Find("GameMaster"); // この記述ではUnityのヒエラルキーにGameMasterオブジェクトがいる必要がある。

        // 制御対象にアタッチされたスクリプトを取得。
        // 大文字、小文字を区別するので、player.csを作ったのなら「p」layer。
        targetScript = targetObject.GetComponent<Main>(); // Mainスクリプトがアタッチされている必要がある

        // 信号受信時に呼ばれる関数としてOnDataReceived関数を登録
        serialHandler.OnDataReceived += OnDataReceived;
    }

    void Update()
    {
        if (targetScript.motorCommand_[0, 0])
        {
            // モーター1：←
            targetScript.motorCommand_[0, 0] = false;
            serialHandler.Write("q");
        }
        if (targetScript.motorCommand_[0, 1])
        {
            // モーター1：→
            targetScript.motorCommand_[0, 1] = false;
            serialHandler.Write("e");
        }
        if (targetScript.motorCommand_[0, 2])
        {
            // モーター1：停止
            targetScript.motorCommand_[0, 2] = false;
            serialHandler.Write("w");
        }

        if (targetScript.motorCommand_[1, 0])
        {
            // モーター2：←
            targetScript.motorCommand_[1, 0] = false;
            serialHandler.Write("a");
        }
        if (targetScript.motorCommand_[1, 1])
        {
            // モーター2：→
            targetScript.motorCommand_[1, 1] = false;
            serialHandler.Write("d");
        }
        if (targetScript.motorCommand_[1, 2])
        {
            // モーター2：停止
            targetScript.motorCommand_[1, 2] = false;
            serialHandler.Write("s");
        }

        if (targetScript.motorCommand_[2, 0])
        {
            // モーター3：←
            targetScript.motorCommand_[2, 0] = false;
            serialHandler.Write("z");
        }
        if (targetScript.motorCommand_[2, 1])
        {
            // モーター3：→
            targetScript.motorCommand_[2, 1] = false;
            serialHandler.Write("c");
        }
        if (targetScript.motorCommand_[2, 2])
        {
            // モーター3：停止
            targetScript.motorCommand_[2, 2] = false;
            serialHandler.Write("x");
        }
    }

    //受信した信号(message)に対する処理
    void OnDataReceived(string message)
    {
        if (message == null)
            return;

        // ここでデコード処理等を記述
        message = message.TrimEnd('\r', '\n');
        if (CommandCheck(message))
        {
            // SxxEのときのみ実行
            // 現状、特に何もせず
            targetScript.debugText_.text = message;
        }
    }

    bool CommandCheck(string message)
    {
        // S11Eで長さは4になっている
        if (message.Length != 4)
            return false;

        if (message[0] == 'S' && message[3] == 'E')
        {
            // 正しいコマンド
            return true;
        }
        else
        {
            return false;

        }
    }
}