using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

internal sealed class Profile {
    internal bool Enabled;
    internal int Language;
    internal List<string> Apps = new List<string>();
    internal Dictionary<string,int> Targets = new Dictionary<string,int>();
    internal Dictionary<string,int[]> Restore = new Dictionary<string,int[]>();

    static string Digest(IEnumerable<string> rows) {
        using (var sha = SHA256.Create())
            return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(string.Join("\n", rows))));
    }

    internal string[] Encode(bool portable) {
        var rows = new List<string> { Enabled ? "on" : "off", "l|" + Language };
        rows.AddRange(Apps.Select(path => "g|" + path));
        rows.AddRange(Targets.Select(item => "t|" + item.Key + "|" + item.Value));
        if (!portable)
            rows.AddRange(Restore.Select(item => "r|" + item.Key + "|" + string.Join("|", item.Value)));
        rows.Insert(0, "PulseHz1|" + Digest(rows));
        return rows.ToArray();
    }

    static int Number(string value, int min, int max) {
        int n;
        if (!int.TryParse(value, out n) || n < min || n > max) throw new InvalidDataException();
        return n;
    }

    internal static Profile Read(string path, int language, bool portable) {
        if (new FileInfo(path).Length > 1048576) throw new InvalidDataException();
        var rows = File.ReadAllLines(path, new UTF8Encoding(false,true)).ToList();
        if (rows.Count > 0 && rows[0].StartsWith("PulseHz1|")) {
            if (rows[0] != "PulseHz1|" + Digest(rows.Skip(1))) throw new InvalidDataException();
            rows.RemoveAt(0);
        } else if (portable) throw new InvalidDataException();
        if (rows.Count == 0 || (rows[0] != "on" && rows[0] != "off")) throw new InvalidDataException();
        var result = new Profile { Enabled = rows[0] == "on", Language = language };
        foreach (string line in rows.Skip(1)) {
            var parts = line.Split('|');
            if (parts.Length < 2 || string.IsNullOrWhiteSpace(parts[1])) throw new InvalidDataException();
            string key = parts[1];
            if (parts[0] == "l" && parts.Length == 2)
                result.Language = Number(key, 0, 3);
            else if (parts[0] == "g" && parts.Length == 2 && key.EndsWith(".exe",StringComparison.OrdinalIgnoreCase)
                     && Path.IsPathRooted(key) && (!portable || (key.Length > 3 && key[1] == ':' && key[2] == '\\')))
                result.Apps.Add(key);
            else if (parts[0] == "t" && parts.Length == 3)
                result.Targets.Add(key, Number(parts[2],1,10000));
            else if (!portable && parts[0] == "r" && parts.Length == 6)
                result.Restore.Add(key, parts.Skip(2).Select(x => Number(x,1,100000)).ToArray());
            else throw new InvalidDataException();
        }
        return result;
    }

    internal static void Write(string path, string[] rows, string previous) {
        string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try {
            File.WriteAllLines(temp, rows);
            if (new FileInfo(temp).Length > 1048576) throw new InvalidDataException();
            if (File.Exists(path)) File.Replace(temp, path, previous);
            else File.Move(temp, path);
        } finally {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }

    internal void Save(string path) {
        var rows = Encode(false);
        Write(path, rows, path + ".previous");
        Write(path + ".bak", rows, null);
    }

    internal static Profile Load(string path, int language, out bool recovered) {
        recovered = false;
        foreach (string candidate in new[]{path, path+".bak", path+".previous"}) {
            if (!File.Exists(candidate)) continue;
            Profile profile;
            try { profile = Read(candidate,language,false); }
            catch (InvalidDataException) { continue; }
            catch (ArgumentException) { continue; }
            recovered = candidate != path;
            if (recovered) {
                Write(path,profile.Encode(false),path+".damaged");
            }
            if (recovered || !File.Exists(path+".bak"))
                Write(path+".bak",profile.Encode(false),null);
            return profile;
        }
        if (File.Exists(path) || File.Exists(path+".bak") || File.Exists(path+".previous"))
            throw new InvalidDataException();
        return new Profile { Language = language };
    }
}
