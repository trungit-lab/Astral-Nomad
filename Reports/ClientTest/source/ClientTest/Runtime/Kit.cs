// TEMPORARY client-test kit (lives in Assembly-CSharp so it can use game types directly). Delete after the run; copy kept in Reports/ClientTest/source/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using Solar;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public class TcResult
{
    public string id;
    public string status = "Không test được";
    public string actual = "";
    public string evidence = "";
}

public class Ctx
{
    public string Id;
    public TcResult Result = new TcResult();
    public List<string> Notes = new List<string>();
    public List<string> Shots = new List<string>();
    public bool Decided;

    public void Pass(string actual) { Result.status = "Đạt"; Result.actual = actual; Decided = true; }
    public void Fail(string actual) { Result.status = "Không đạt"; Result.actual = actual; Decided = true; }
    public void Blocked(string actual) { Result.status = "Bị chặn"; Result.actual = actual; Decided = true; }
    public void Untestable(string actual) { Result.status = "Không test được"; Result.actual = actual; Decided = true; }
    public void Check(bool ok, string actualIfOk, string actualIfBad) { if (ok) Pass(actualIfOk); else Fail(actualIfBad); }
    public void Note(string s) { Notes.Add(s); Debug.Log("[CT " + Id + "] " + s); }
}

public static class R
{
    const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy;
    public static T Get<T>(object target, string name)
    {
        var type = target as Type ?? target.GetType();
        var inst = target is Type ? null : target;
        for (var t = type; t != null; t = t.BaseType)
        {
            var f = t.GetField(name, All | BindingFlags.DeclaredOnly);
            if (f != null) return (T)f.GetValue(inst);
            var p = t.GetProperty(name, All | BindingFlags.DeclaredOnly);
            if (p != null) return (T)p.GetValue(inst);
        }
        throw new Exception("Member not found: " + type.Name + "." + name);
    }
    public static void Set(object target, string name, object value)
    {
        var type = target as Type ?? target.GetType();
        var inst = target is Type ? null : target;
        for (var t = type; t != null; t = t.BaseType)
        {
            var f = t.GetField(name, All | BindingFlags.DeclaredOnly);
            if (f != null) { f.SetValue(inst, value); return; }
            var p = t.GetProperty(name, All | BindingFlags.DeclaredOnly);
            if (p != null && p.CanWrite) { p.SetValue(inst, value); return; }
        }
        throw new Exception("Member not found: " + type.Name + "." + name);
    }
    public static object Call(object target, string name, params object[] args)
    {
        var type = target as Type ?? target.GetType();
        var inst = target is Type ? null : target;
        for (var t = type; t != null; t = t.BaseType)
        {
            var m = t.GetMethods(All | BindingFlags.DeclaredOnly).FirstOrDefault(x => x.Name == name && x.GetParameters().Length == args.Length);
            if (m != null) return m.Invoke(inst, args);
        }
        throw new Exception("Method not found: " + type.Name + "." + name);
    }
}

public static class Co
{
    // Flatten nested IEnumerators so only plain yields reach the test runner; exceptions end the case.
    public static IEnumerator Run(IEnumerator root, Action<Exception> onFail)
    {
        var stack = new Stack<IEnumerator>();
        stack.Push(root);
        while (stack.Count > 0)
        {
            var top = stack.Peek();
            bool more;
            try { more = top.MoveNext(); }
            catch (Exception e) { onFail(e); yield break; }
            if (!more) { stack.Pop(); continue; }
            if (top.Current is IEnumerator inner) { stack.Push(inner); continue; }
            yield return top.Current;
        }
    }

    public static IEnumerator WaitReal(float seconds)
    {
        float end = Time.realtimeSinceStartup + seconds;
        while (Time.realtimeSinceStartup < end) yield return null;
    }

    public static IEnumerator WaitFrames(int n) { for (int i = 0; i < n; i++) yield return null; }

    // Waits until cond() or real timeout; returns via ref holder.
    public static IEnumerator Until(Func<bool> cond, float realTimeout, Action<bool> done = null)
    {
        float end = Time.realtimeSinceStartup + realTimeout;
        while (Time.realtimeSinceStartup < end)
        {
            if (cond()) { done?.Invoke(true); yield break; }
            yield return null;
        }
        done?.Invoke(cond());
    }
}

public static class Kit
{
    public static string ProjectRoot => Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
    public static string OutRoot => Path.Combine(ProjectRoot, "Reports", "ClientTest");
    public static readonly List<string> Exceptions = new List<string>();
    public static readonly List<string> Errors = new List<string>();
    static bool hooked;
    public static string SavePath => Application.persistentDataPath + "/data.ss";

    public static void Hook()
    {
        if (hooked) return;
        hooked = true;
        Application.logMessageReceived += (cond, stack, type) =>
        {
            if (type == LogType.Exception || type == LogType.Assert)
                Exceptions.Add(cond + " | " + (stack ?? "").Split('\n').FirstOrDefault());
            else if (type == LogType.Error)
                Errors.Add(cond);
        };
    }

    // ---------------------------------------------------------------- results
    public static void WriteResult(Ctx c)
    {
        var dir = Path.Combine(OutRoot, "results");
        Directory.CreateDirectory(dir);
        c.Result.id = c.Id;
        c.Result.evidence = string.Join("; ", c.Shots.Select(s => "Reports/ClientTest/" + c.Id + "/" + s).Concat(new[] { "Reports/ClientTest/logs/" + LogName }));
        if (c.Notes.Count > 0) c.Result.actual += (c.Result.actual.Length > 0 ? " | " : "") + string.Join(" ; ", c.Notes);
        File.WriteAllText(Path.Combine(dir, c.Id + ".json"), JsonUtility.ToJson(c.Result, true));
    }
    public static string LogName = "unity-playmode.log";

    public static IEnumerator Shot(Ctx c, string name)
    {
        yield return null;
        try
        {
            var dir = Path.Combine(OutRoot, c.Id);
            Directory.CreateDirectory(dir);
            ScreenCapture.CaptureScreenshot(Path.Combine(dir, name + ".png"));
            c.Shots.Add(name + ".png");
        }
        catch (Exception e) { c.Note("screenshot failed: " + e.Message); }
        yield return null; yield return null; yield return null;
    }

    // ---------------------------------------------------------------- save / prefs
    public static SaveState ReadSaveFromDisk()
    {
        try
        {
            using (var f = new FileStream(SavePath, FileMode.Open, FileAccess.Read))
                return (SaveState)new BinaryFormatter().Deserialize(f);
        }
        catch { return null; }
    }
    public static void WriteSaveToDisk(SaveState s)
    {
        using (var f = new FileStream(SavePath, FileMode.Create, FileAccess.Write))
            new BinaryFormatter().Serialize(f, s);
    }
    public static void DeleteSave() { try { if (File.Exists(SavePath)) File.Delete(SavePath); } catch { } }
    public static void ClearPrefs()
    {
        foreach (var k in new[] { "__CurrentTutorialStep", "musicOn", "sfxOn" }) PlayerPrefs.DeleteKey(k);
        PlayerPrefs.Save();
    }

    // ---------------------------------------------------------------- scene
    public static IEnumerator LoadMain(bool fresh = false, Action<SaveState> prepare = null, bool tutorialDone = true)
    {
        Time.timeScale = 1f;
        if (fresh) { DeleteSave(); ClearPrefs(); }
        if (tutorialDone && !PlayerPrefs.HasKey("__CurrentTutorialStep")) { PlayerPrefs.SetInt("__CurrentTutorialStep", -1); PlayerPrefs.Save(); }
        if (prepare != null)
        {
            var s = ReadSaveFromDisk() ?? new SaveState();
            prepare(s);
            WriteSaveToDisk(s);
        }
        GameData.InGame = false;
        GameData.selectedLvIndex = 0;
        GameData.selectedMapIndex = 0;
        SceneManager.LoadScene("Main", LoadSceneMode.Single);
        yield return null;
        for (int i = 0; i < 40; i++) yield return null;
        yield return Co.Until(() => GameManager.instance != null && HUDSystem.Instance != null && SaveManager.Instance != null && StageSystem.instance != null, 10f);
        yield return Co.WaitReal(0.5f);
    }

    // ---------------------------------------------------------------- UI
    public static bool Click(Component c)
    {
        if (c == null) return false;
        var go = c.gameObject;
        if (!go.activeInHierarchy) return false;
        var btn = go.GetComponent<Button>();
        if (btn != null && !btn.IsInteractable()) return false;
        var ped = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left, clickCount = 1 };
        ExecuteEvents.Execute(go, ped, ExecuteEvents.pointerClickHandler);
        return true;
    }

    public static T Panel<T>() where T : Solar.Panel
    {
        var p = HUDSystem.Instance.GetActivePanel<T>();
        if (p != null && p.gameObject.activeInHierarchy) return p;
        // the start-up OpenPanel is placed in the scene and is not registered in HUDSystem.panels until another panel is shown
        foreach (var q in UnityEngine.Object.FindObjectsByType<T>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            if (q.gameObject.activeInHierarchy) return q;
        return null;
    }

    public static Button FindButtonUnder(Component root, string nameContains)
    {
        return root.GetComponentsInChildren<Button>(true).FirstOrDefault(b => b.name.IndexOf(nameContains, StringComparison.OrdinalIgnoreCase) >= 0);
    }

    // Press Play on OpenPanel, then the level item. Returns MapPanel level item list.
    public static IEnumerator OpenMap(Ctx c)
    {
        var open = Panel<OpenPanel>();
        if (open == null) { c.Note("OpenPanel not active"); yield break; }
        var play = R.Get<Button>(open, "playBtn");
        Click(play);
        yield return Co.Until(() => Panel<MapPanel>() != null, 5f);
        yield return Co.WaitFrames(5);
    }

    public static IEnumerator StartLevel(Ctx c, int levelIndex)
    {
        yield return OpenMap(c);
        var map = Panel<MapPanel>();
        if (map == null) { c.Note("MapPanel missing"); yield break; }
        var item = map.levelItems[levelIndex];
        var btn = R.Get<Button>(item, "playBtn");
        if (!btn.IsInteractable()) { c.Note("level " + (levelIndex + 1) + " locked"); yield break; }
        Click(btn);
        // Start() of GameManager reads GameData; the level item sets selectedLvIndex then MapPanel.StartGame -> GameManager.StartGame.
        yield return Co.Until(() => GameManager.instance.gameCurrentState == GameState.InGame && StageSystem.isGameRunning, 5f);
        yield return Co.WaitFrames(10);
    }

    public static float Dist(Vector3 a, Vector3 b) => Vector2.Distance(a, b);
}
