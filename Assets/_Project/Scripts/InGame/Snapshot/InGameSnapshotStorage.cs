using System;
using System.IO;
using MemoryPack;
using UnityEngine;

namespace WholeMart.InGame
{
    public static class InGameSnapshotStorage
    {
        private const string FolderName = "resume";

        private static string GetFolderPath()
        {
            return Path.Combine(Application.persistentDataPath, FolderName);
        }

        public static string GetSnapshotPath(int stageId)
        {
            return Path.Combine(GetFolderPath(), $"ingame_{stageId}.mpack");
        }

        public static bool Save(InGameSnapshot snapshot)
        {
            try
            {
                if (snapshot == null)
                    return false;

                var dir = GetFolderPath();
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                byte[] bytes = MemoryPackSerializer.Serialize(snapshot);
                File.WriteAllBytes(GetSnapshotPath(snapshot.stageId), bytes);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[InGameSnapshotStorage] Save failed: {e.Message}\n{e.StackTrace}");
                return false;
            }
        }

        public static bool TryLoad(int stageId, out InGameSnapshot snapshot)
        {
            snapshot = null;
            try
            {
                var path = GetSnapshotPath(stageId);
                if (!File.Exists(path))
                    return false;
                var bytes = File.ReadAllBytes(path);
                snapshot = MemoryPackSerializer.Deserialize<InGameSnapshot>(bytes);
                if (snapshot == null)
                    return false;

                // 버전 불일치 시 삭제 후 로드 실패 처리
                if (!string.Equals(snapshot.version, Application.version, StringComparison.Ordinal))
                {
                    Debug.Log($"[InGameSnapshotStorage] Version mismatch. Snapshot={snapshot.version}, App={Application.version}. Deleting {path}");
                    try { File.Delete(path); } catch { /* ignore */ }
                    snapshot = null;
                    return false;
                }

                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[InGameSnapshotStorage] Load failed: {e.Message}\n{e.StackTrace}");
                snapshot = null;
                return false;
            }
        }

        public static bool Exists(int stageId)
        {
            return File.Exists(GetSnapshotPath(stageId));
        }

        public static bool Delete(int stageId)
        {
            try
            {
                var path = GetSnapshotPath(stageId);
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[InGameSnapshotStorage] Delete failed: {e.Message}\n{e.StackTrace}");
                return false;
            }
        }
    }
}
