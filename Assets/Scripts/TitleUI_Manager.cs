using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public class TitleUI_Manager : MonoBehaviour {

    public GameObject[] stageButtons;

    void Awake() {

        // いったん消す
        foreach (GameObject obj in stageButtons)
            obj.SetActive(false);

        // Scenes in Buildに含まれているシーンを検索
        int sceneCount = UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings;
        string[] scenes = new string[sceneCount];
        for (int i = 0; i < sceneCount; i++)
        {
            scenes[i] = System.IO.Path.GetFileNameWithoutExtension(UnityEngine.SceneManagement.SceneUtility.GetScenePathByBuildIndex(i));
            for (int j = 0; j < 4; j++)
            {
                // ステージファイルが見つかったらボタンをアクティベート
                if (scenes[i] ==  "GPT.stage0" + (j + 1).ToString())
                {
                    stageButtons[j].SetActive(true);
                }
            }
        }

        WriteLaunchLog();
    }

    private void WriteLaunchLog()
    {
        string packageFolder = Directory.GetParent(Application.dataPath).FullName;

        // exeと同じ階層に ReportLogs フォルダを作る
        string logDir = Path.Combine(packageFolder, "ReportLogs");
        Directory.CreateDirectory(logDir);

        string logPath = Path.Combine(logDir, "launch_log.txt");


        string message =
            $"LaunchTime: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n" +
            $"UTC: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}\n" +
            $"Product: {Application.productName}\n" +
            $"Unity: {Application.unityVersion}\n" +
            $"DataPath: {Application.dataPath}\n" +
            $"PersistentDataPath: {Application.persistentDataPath}\n" +
            "----\n";

        File.AppendAllText(logPath, message, Encoding.UTF8);

        UnityEngine.Debug.Log($"Launch log written: {logPath}");
    }


}
