using System;
using System.Text;
using MemoryPack;
using RabbitDog.CypherPrefs;
using UnityEngine;
using WholeMart;

namespace WholeMart
{
    public interface IPurgePendingData
    {
        void PurgeAllPendingDataWithoutNotify();
        void PurgeAllNotifyPendingData();
        bool PurgeNotifyPendingData(ContentsType contents);
        bool PurgeNotifyPendingData(ContentsType contents, AssetType assetType);
    }

    public interface ILockContentsData
    {
        void InitLockContents();
        bool GetIsUnlocked();
    }

    public abstract class UserDataContainerBase : Preference
    {
        public abstract void InitData();
    }
    
    public abstract class UserDataContainerBase<T> : UserDataContainerBase where T : class, new()
    {
        protected T data;

        private string encryptedKey;
        private string EncryptedKey => encryptedKey ??= Convert.ToBase64String(EncryptData(PreferenceKey));

        protected bool isDirty = false;
        
        public void SetIsDirty(bool dirty)
        {
            isDirty = dirty;
        }

        private void Clear()
        {
            data = null;
            isDirty = true;
        }

        private static Span<byte> EncryptData(string data)
        {
            CheckBufferSize(ref Buffer, data.Length + 4);
            Span<byte> bytes;
            if (Convert.TryFromBase64String(data, Buffer, out var bytesWritten))
            {
                bytes = Buffer.AsSpan(0, bytesWritten);
            }
            else
            {
                // sring to bytes
                bytesWritten = Encoding.UTF8.GetBytes(data, Buffer);
                bytes = Buffer.AsSpan(0, bytesWritten);
            }

            ObfuscateBytes(bytes);
            return bytes;
        }

        private static string Serialize(T target)
        {
            var bytes = MemoryPackSerializer.Serialize(target);
            ObfuscateBytes(bytes);
            return Convert.ToBase64String(bytes);
        }

        private static bool Deserialize(string data, ref T target)
        {
            if (string.IsNullOrEmpty(data))
                return false;

            try
            {
                var bytes = EncryptData(data);
                MemoryPackSerializer.Deserialize(bytes, ref target);
            }
            catch (Exception e)
            {
                Debug.Log(e.Message);
                return false;
            }

            return true;
        }

        public override void Save()
        {
            if (!isDirty)
                return;

            var serialized = Serialize(data);
            PlayerPrefs.SetString(EncryptedKey, serialized);
            isDirty = false;
        }

        public override void Load()
        {
            var serialized = PlayerPrefs.GetString(EncryptedKey, string.Empty);
            if (string.IsNullOrEmpty(serialized) || !Deserialize(serialized, ref data))
            {
                Clear();
            }
        }

        public override void Delete()
        {
            Clear();
            PlayerPrefs.DeleteKey(EncryptedKey);
            isDirty = false;
        }
    }
}