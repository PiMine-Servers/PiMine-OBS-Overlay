using BepInEx;
using Photon.Pun;
using System;
using System.IO;
using UnityEngine;

namespace PiMineOBS
{
    [BepInPlugin("com.pimine.gtagobs", "PiMine OBS Overlay", "2.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private const string AuthorTag = "Created by PiMine / PiMine Servers (YouTube)";
        private const string FolderName = "PiMineOBS";

        private string outputDir = "";
        private string lastRoom = "";
        private string lastPrivacy = "";
        private string lastPlayers = "";
        private string lastGameMode = "";
        private float lastPingUpdate = 0f;
        private float roomJoinTime = 0f;
        private bool wasInRoom = false;

        void Awake()
        {
            outputDir = Path.Combine(Paths.GameRootPath, FolderName);
            Directory.CreateDirectory(outputDir);

            Logger.LogInfo("========================================");
            Logger.LogInfo(" PiMine OBS Overlay v2.0.0 Loaded!");
            Logger.LogInfo($" {AuthorTag}");
            Logger.LogInfo($" Saving OBS files to: {outputDir}");
            Logger.LogInfo("========================================");

            WriteFile("watermark.txt", "Made by PiMine / PiMine Servers");
            ResetFiles();
        }

        void Update()
        {
            if (PhotonNetwork.InRoom && PhotonNetwork.CurrentRoom != null)
            {
                if (!wasInRoom)
                {
                    wasInRoom = true;
                    roomJoinTime = Time.time;
                }

                string currentRoom = PhotonNetwork.CurrentRoom.Name;
                if (currentRoom != lastRoom)
                {
                    lastRoom = currentRoom;
                    WriteFile("roomcode.txt", currentRoom);
                }

                string currentPrivacy = PhotonNetwork.CurrentRoom.IsVisible ? "PUBLIC" : "PRIVATE";
                if (currentPrivacy != lastPrivacy)
                {
                    lastPrivacy = currentPrivacy;
                    WriteFile("privacy.txt", currentPrivacy);
                }

                int count = PhotonNetwork.CurrentRoom.PlayerCount;
                int max = PhotonNetwork.CurrentRoom.MaxPlayers;
                string currentPlayers = $"{count}/{max}";
                if (currentPlayers != lastPlayers)
                {
                    lastPlayers = currentPlayers;
                    WriteFile("players.txt", currentPlayers);
                }

                string currentMode = "UNKNOWN";
                if (PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue("gameMode", out object modeObj))
                {
                    currentMode = ParseGameMode(modeObj.ToString());
                }
                if (currentMode != lastGameMode)
                {
                    lastGameMode = currentMode;
                    WriteFile("gamemode.txt", currentMode);
                }

                if (Time.time - lastPingUpdate >= 1f)
                {
                    lastPingUpdate = Time.time;
                    WriteFile("ping.txt", $"{PhotonNetwork.GetPing()} ms");

                    TimeSpan elapsed = TimeSpan.FromSeconds(Time.time - roomJoinTime);
                    WriteFile("session_time.txt", elapsed.ToString(@"hh\:mm\:ss"));
                }
            }
            else if (wasInRoom)
            {
                wasInRoom = false;
                ResetFiles();
            }
        }

        private string ParseGameMode(string raw)
        {
            raw = raw.ToUpper();
            if (raw.Contains("SUPERINFECTION")) return "SUPER INFECTION";
            if (raw.Contains("INFECTION")) return "INFECTION";
            if (raw.Contains("CASUAL")) return "CASUAL";
            if (raw.Contains("HUNT")) return "HUNT";
            if (raw.Contains("PAINTBRAWL") || raw.Contains("BATTLE")) return "PAINTBRAWL";
            return raw;
        }

        private void ResetFiles()
        {
            lastRoom = "NOT IN ROOM";
            lastPrivacy = "OFFLINE";
            lastPlayers = "0/0";
            lastGameMode = "NONE";

            WriteFile("roomcode.txt", "NOT IN ROOM");
            WriteFile("privacy.txt", "OFFLINE");
            WriteFile("players.txt", "0/0");
            WriteFile("gamemode.txt", "NONE");
            WriteFile("ping.txt", "0 ms");
            WriteFile("session_time.txt", "00:00:00");
        }

        private void WriteFile(string fileName, string content)
        {
            try
            {
                string fullPath = Path.Combine(outputDir, fileName);
                File.WriteAllText(fullPath, content);
            }
            catch (Exception e)
            {
                Logger.LogError($"[{AuthorTag}] Failed to write {fileName}: {e.Message}");
            }
        }
    }
}