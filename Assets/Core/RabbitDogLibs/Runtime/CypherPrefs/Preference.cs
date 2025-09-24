#define ENABLE_MEMORYPACK
using System;
using System.Collections.Generic;
using System.Text;

#if ENABLE_MEMORYPACK
using MemoryPack;
#else
using Unity.Plastic.Newtonsoft.Json;
#endif
using UnityEngine;

namespace RabbitDog.CypherPrefs
{
    public abstract class Preference
    {
        protected static byte[] Buffer = new byte[1024];
        protected static readonly byte[] ObfuscationKey = {
            0xA3, 0x7F, 0x52, 0xC8, 0x1B, 0xE4, 0x96, 0x3D,
            0x68, 0xF1, 0x25, 0x9C, 0x4E, 0xD7, 0x0A, 0xB3,
            0x5F, 0x84, 0x2C, 0xE9, 0x71, 0xD0, 0x38, 0xBF,
            0x46, 0x9A, 0x13, 0xCD, 0x7E, 0x02, 0xF8, 0x59
        };
        
        protected static void CheckBufferSize(ref byte[] buffer, int requiredSize)
        {
            if (buffer.Length < requiredSize)
            {
                var newSize = buffer.Length * 2;
                while (newSize < requiredSize)
                {
                    newSize *= 2;
                }
                
                Array.Resize(ref buffer, newSize);
            }
        }

        protected static void ObfuscateBytes(Span<byte> data)
        {
            for (var i = 0; i < data.Length; i++)
            {
                data[i] ^= ObfuscationKey[i % ObfuscationKey.Length];
            }
        }

        public abstract string PreferenceKey { get; }
        public abstract void Save();
        public abstract void Load();
        public abstract void Delete();
    }

#if ENABLE_MEMORYPACK
    [MemoryPackable]
    internal partial class PreferenceDict<TKey, TValue>
#else
    internal class PreferenceDict<TKey, TValue>
#endif
    {
        public Dictionary<TKey, TValue> datas = new ();
        public void Clear()
        {
            datas.Clear();
        }
    }

    public abstract class Preference<TKey, TValue> : Preference
    {
        private PreferenceDict<TKey, TValue> dict = new();

        private string encryptedKey;
        private string EncryptedKey => encryptedKey ??= Convert.ToBase64String(EncryptData(PreferenceKey));

        private bool isDirty = false;
        public void SetIsDirty(bool dirty)
        {
            isDirty = dirty;
        }

        private void Clear()
        {
            dict.Clear();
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

        private static string Serialize(PreferenceDict<TKey, TValue> target)
        {
    #if ENABLE_MEMORYPACK
            var bytes = MemoryPackSerializer.Serialize(target);
    #else
            var json = JsonConvert.SerializeObject(target);
            CheckBufferSize(ref Buffer, json.Length + 4);
            var bytesWritten = Encoding.UTF8.GetBytes(json, Buffer);
            var bytes = Buffer.AsSpan(0, bytesWritten);
    #endif
            ObfuscateBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
        
        private static bool Deserialize(string data, ref PreferenceDict<TKey, TValue> target)
        {
            if (string.IsNullOrEmpty(data))
                return false;
            
            try
            {
                var bytes = EncryptData(data);
#if ENABLE_MEMORYPACK
                MemoryPackSerializer.Deserialize(bytes, ref target);
#else
                data = Encoding.UTF8.GetString(bytes);
                target = JsonConvert.DeserializeObject<PreferenceDict<TKey, TValue>>(data);
#endif
            }
            catch (Exception e)
            {
                Debug.Log(e.Message);
                return false;
            }

            return true;
        }

        public void SetData(TKey key, TValue value)
        {
            dict.datas[key] = value;
            isDirty = true;
        }
        
        public TValue GetData(TKey key)
        {
            return dict.datas.GetValueOrDefault(key, default);
        }

        public override void Save()
        {
            if (!isDirty)
                return;

            var serialized = Serialize(dict);
            PlayerPrefs.SetString(EncryptedKey, serialized);
            isDirty = false;
        }

        public override void Load()
        {
            var serialized = PlayerPrefs.GetString(EncryptedKey, string.Empty);
            if (string.IsNullOrEmpty(serialized) || !Deserialize(serialized, ref dict))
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