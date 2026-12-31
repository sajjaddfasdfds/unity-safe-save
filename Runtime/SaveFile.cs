using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace SafeSave
{
    /// <summary>
    /// Stores text with a checksum and keeps the previous good save as a backup.
    /// Has no Unity dependency.
    /// </summary>
    public static class SaveFile
    {
        const string BackupSuffix = ".bak";
        const string TempSuffix = ".tmp";

        public static void Write(string path, string content)
        {
            if (content == null) throw new ArgumentNullException("content");

            string folder = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);

            string temp = path + TempSuffix;
            using (var stream = new FileStream(temp, FileMode.Create, FileAccess.Write))
            {
                byte[] bytes = Encoding.UTF8.GetBytes(Checksum(content) + "\n" + content);
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush(true);
            }

            // Never replace a good backup with a damaged main file.
            string current;
            if (TryReadOne(path, out current)) File.Copy(path, path + BackupSuffix, true);

            // If the game stops between these two lines, the backup is still there.
            File.Delete(path);
            File.Move(temp, path);
        }

        /// <summary>Reads the main file, or the backup if the main file is missing or damaged.</summary>
        public static bool TryRead(string path, out string content)
        {
            return TryReadOne(path, out content) || TryReadOne(path + BackupSuffix, out content);
        }

        public static void Delete(string path)
        {
            // File.Delete throws if the folder does not exist yet.
            foreach (string file in new[] { path + TempSuffix, path + BackupSuffix, path })
            {
                if (File.Exists(file)) File.Delete(file);
            }
        }

        static bool TryReadOne(string path, out string content)
        {
            content = null;
            if (!File.Exists(path)) return false;

            string raw;
            try
            {
                raw = File.ReadAllText(path, Encoding.UTF8);
            }
            catch (IOException)
            {
                return false;
            }

            int split = raw.IndexOf('\n');
            if (split < 0) return false;

            string body = raw.Substring(split + 1);
            if (raw.Substring(0, split) != Checksum(body)) return false;

            content = body;
            return true;
        }

        static string Checksum(string text)
        {
            using (var sha = SHA256.Create())
            {
                return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(text)));
            }
        }
    }
}
