// TEMPORARY NUnit gateway: Assembly-CSharp cannot be referenced by an asmdef, so everything goes through reflection.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Microsoft.Win32;

public class ClientTestGateway
{
    static Type Kit => Type.GetType("ClientTestKit, Assembly-CSharp");
    static Type Cases => Type.GetType("Cases, Assembly-CSharp");
    static string SavePath => Application.persistentDataPath + "/data.ss";
    static string BackupDir => Path.Combine(Application.dataPath, "..", "Library", "ClientTestBackup");
    const string RegKey = @"Software\SVPlanetOracleIsolation\CB-A01-20261010";

    [OneTimeSetUp]
    public void Backup()
    {
        Directory.CreateDirectory(BackupDir);
        if (File.Exists(SavePath) && !File.Exists(Path.Combine(BackupDir, "data.ss"))) File.Copy(SavePath, Path.Combine(BackupDir, "data.ss"));
    }

    public static IEnumerable<string> CaseNames()
    {
        var group = Environment.GetEnvironmentVariable("CT_GROUP") ?? "";
        var all = Cases.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(m => m.Name.StartsWith("TC_") && m.ReturnType == typeof(IEnumerator)).Select(m => m.Name).OrderBy(n => n, StringComparer.Ordinal);
        foreach (var n in all) if (group == "" || n == "TC_" + group || n.StartsWith("TC_" + group + "_")) yield return n;
    }

    [UnityTest, Timeout(1800000)]
    public IEnumerator Case([ValueSource(nameof(CaseNames))] string name)
    {
        LogAssert.ignoreFailingMessages = true;
        yield return (IEnumerator)Kit.GetMethod("RunCase").Invoke(null, new object[] { name, null });
    }

    // Env CT_PLAY="level:attempt:speed" e.g. "1:1:0" (0 = native game speed)
    [UnityTest, Timeout(1800000)]
    public IEnumerator PlayRun()
    {
        var spec = Environment.GetEnvironmentVariable("CT_PLAY");
        if (string.IsNullOrEmpty(spec)) { Assert.Ignore("CT_PLAY not set"); yield break; }
        LogAssert.ignoreFailingMessages = true;
        var p = spec.Split(':');
        yield return (IEnumerator)Cases.GetMethod("RunPlay").Invoke(null, new object[] { int.Parse(p[0]), int.Parse(p[1]), float.Parse(p[2], System.Globalization.CultureInfo.InvariantCulture) });
    }

    [UnityTest, Timeout(1800000)]
    public IEnumerator BossRun()
    {
        var spec = Environment.GetEnvironmentVariable("CT_BOSS");
        if (string.IsNullOrEmpty(spec)) { Assert.Ignore("CT_BOSS not set"); yield break; }
        LogAssert.ignoreFailingMessages = true;
        yield return (IEnumerator)Cases.GetMethod("RunBoss").Invoke(null, new object[] { int.Parse(spec) });
    }
}
