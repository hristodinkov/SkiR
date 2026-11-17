using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

public class VariableCsvExporter : EditorWindow
{
    private enum Delimiter { Comma, Semicolon }

    [SerializeField] private string targetId;
    [SerializeField] private List<string> selectedNames = new List<string>();
    [SerializeField] private float interval = 0.1f;
    [SerializeField] private Delimiter delimiter = Delimiter.Comma;

    private Component target;
    private readonly List<MemberInfo> members = new List<MemberInfo>();
    private Vector2 scroll;
    private string message;

    private StreamWriter writer;
    private bool recording;
    private float nextSample;

    private string Sep => delimiter == Delimiter.Comma ? "," : ";";

    [MenuItem("Tools/Variable CSV Exporter")]
    private static void Open()
    {
        GetWindow<VariableCsvExporter>("Variable CSV Exporter");
    }

    #region Lifecycle

    private void OnEnable()
    {
        EditorApplication.update += OnEditorUpdate;
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
        ResolveTarget();
    }

    private void OnDisable()
    {
        EditorApplication.update -= OnEditorUpdate;
        EditorApplication.playModeStateChanged -= OnPlayModeChanged;
        StopRecording();
    }

    private void OnInspectorUpdate()
    {
        if (Application.isPlaying) Repaint(); // keeps the live values moving
    }

    private void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingPlayMode) StopRecording();
        if (state == PlayModeStateChange.EnteredPlayMode || state == PlayModeStateChange.EnteredEditMode)
        {
            ResolveTarget();
            Repaint();
        }
    }

    #endregion

    #region Target handling

    private void SetTarget(Component c)
    {
        target = c;
        targetId = c != null ? GlobalObjectId.GetGlobalObjectIdSlow(c).ToString() : "";
        selectedNames.Clear();
        RefreshMembers();
    }

    // Finds the same component again after entering/leaving Play mode
    private void ResolveTarget()
    {
        target = null;
        if (!string.IsNullOrEmpty(targetId) && GlobalObjectId.TryParse(targetId, out GlobalObjectId id))
            target = GlobalObjectId.GlobalObjectIdentifierToObjectSlow(id) as Component;
        RefreshMembers();
    }

    private void HandleDrop(UnityEngine.Object dropped)
    {
        message = null;
        switch (dropped)
        {
            case Component c:
                SetTarget(c);
                break;
            case GameObject go:
                Component first = go.GetComponent<MonoBehaviour>();
                SetTarget(first != null ? first : go.transform);
                break;
            case MonoScript script:
                Type type = script.GetClass();
                Component found = type != null && typeof(Component).IsAssignableFrom(type)
                    ? FindFirstObjectByType(type) as Component
                    : null;
                if (found != null) SetTarget(found);
                else message = "No instance of that script was found in the open scene.";
                break;
            default:
                SetTarget(null);
                break;
        }
    }

    #endregion

    #region Reflection

    private static bool IsSupported(Type t)
    {
        return t.IsPrimitive || t.IsEnum || t == typeof(string)
            || t == typeof(Vector2) || t == typeof(Vector3) || t == typeof(Quaternion);
    }

    private static bool IsBaseUnityType(Type t)
    {
        return t == typeof(MonoBehaviour) || t == typeof(Behaviour)
            || t == typeof(Component) || t == typeof(UnityEngine.Object);
    }

    private void RefreshMembers()
    {
        members.Clear();
        if (target == null) return;

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        Type type = target.GetType();

        foreach (FieldInfo f in type.GetFields(flags))
        {
            if (f.Name.Contains("<")) continue; // compiler-generated backing fields
            if (!IsSupported(f.FieldType) || IsBaseUnityType(f.DeclaringType)) continue;
            members.Add(f);
        }

        foreach (PropertyInfo p in type.GetProperties(flags))
        {
            if (!p.CanRead || p.GetIndexParameters().Length > 0) continue;
            if (p.GetGetMethod(false) == null) continue; // public getters only
            if (!IsSupported(p.PropertyType) || IsBaseUnityType(p.DeclaringType)) continue;
            if (p.IsDefined(typeof(ObsoleteAttribute), true)) continue;
            members.Add(p);
        }
    }

    private object GetValue(MemberInfo m)
    {
        try
        {
            if (m is FieldInfo f) return f.GetValue(target);
            return ((PropertyInfo)m).GetValue(target);
        }
        catch
        {
            return null;
        }
    }

    private static string Str(object v)
    {
        return v == null ? "" : Convert.ToString(v, CultureInfo.InvariantCulture);
    }

    private static KeyValuePair<string, string> KV(string key, object value)
    {
        return new KeyValuePair<string, string>(key, Str(value));
    }

    // One member can become several columns (a Vector3 becomes x, y, z)
    private List<KeyValuePair<string, string>> Flatten(MemberInfo m)
    {
        var list = new List<KeyValuePair<string, string>>();
        object v = GetValue(m);
        string n = m.Name;

        switch (v)
        {
            case Vector2 a:
                list.Add(KV(n + ".x", a.x));
                list.Add(KV(n + ".y", a.y));
                break;
            case Vector3 a:
                list.Add(KV(n + ".x", a.x));
                list.Add(KV(n + ".y", a.y));
                list.Add(KV(n + ".z", a.z));
                break;
            case Quaternion q:
                Vector3 e = q.eulerAngles;
                list.Add(KV(n + ".eulerX", e.x));
                list.Add(KV(n + ".eulerY", e.y));
                list.Add(KV(n + ".eulerZ", e.z));
                break;
            default:
                list.Add(KV(n, v));
                break;
        }
        return list;
    }

    private List<MemberInfo> Selected()
    {
        return members.Where(m => selectedNames.Contains(m.Name)).ToList();
    }

    private static string TypeName(MemberInfo m)
    {
        Type t = m is FieldInfo f ? f.FieldType : ((PropertyInfo)m).PropertyType;
        return t.Name;
    }

    #endregion

    #region CSV

    private string Escape(string s)
    {
        if (s.IndexOfAny(new[] { ',', ';', '"', '\n', '\r' }) < 0) return s;
        return "\"" + s.Replace("\"", "\"\"") + "\"";
    }

    private void ExportSnapshot()
    {
        string path = EditorUtility.SaveFilePanel("Export snapshot", "", target.GetType().Name + "_snapshot", "csv");
        if (string.IsNullOrEmpty(path)) return;

        using (var w = new StreamWriter(path, false, new UTF8Encoding(true)))
        {
            w.WriteLine("Name" + Sep + "Value");
            foreach (MemberInfo m in Selected())
                foreach (var kv in Flatten(m))
                    w.WriteLine(Escape(kv.Key) + Sep + Escape(kv.Value));
        }
        EditorUtility.RevealInFinder(path);
    }

    private void StartRecording()
    {
        string path = EditorUtility.SaveFilePanel("Record CSV", "", target.GetType().Name + "_log", "csv");
        if (string.IsNullOrEmpty(path)) return;

        writer = new StreamWriter(path, false, new UTF8Encoding(true)) { AutoFlush = true };

        var header = new List<string> { "Time" };
        foreach (MemberInfo m in Selected())
            foreach (var kv in Flatten(m))
                header.Add(Escape(kv.Key));
        writer.WriteLine(string.Join(Sep, header));

        nextSample = Time.fixedTime;
        recording = true;
    }

    private void StopRecording()
    {
        recording = false;
        if (writer != null)
        {
            writer.Dispose();
            writer = null;
        }
    }

    private void OnEditorUpdate()
    {
        if (!recording) return;
        if (target == null) { StopRecording(); return; }
        if (Time.fixedTime < nextSample) return;
        nextSample = Time.fixedTime + interval;

        var cells = new List<string> { Str(Time.fixedTime) };
        foreach (MemberInfo m in Selected())
            foreach (var kv in Flatten(m))
                cells.Add(Escape(kv.Value));
        writer.WriteLine(string.Join(Sep, cells));
    }

    #endregion

    #region GUI

    private void OnGUI()
    {
        EditorGUI.BeginChangeCheck();
        UnityEngine.Object dropped = EditorGUILayout.ObjectField("Script / object", target, typeof(UnityEngine.Object), true);
        if (EditorGUI.EndChangeCheck()) HandleDrop(dropped);

        if (!string.IsNullOrEmpty(message))
            EditorGUILayout.HelpBox(message, MessageType.Info);

        if (target == null)
        {
            EditorGUILayout.HelpBox("Drag a script, a GameObject or a component here.", MessageType.None);
            return;
        }

        // Switch between components on the same GameObject
        Component[] comps = target.GetComponents<Component>();
        int idx = Array.IndexOf(comps, target);
        int newIdx = EditorGUILayout.Popup("Component", idx, comps.Select(c => c.GetType().Name).ToArray());
        if (newIdx != idx && newIdx >= 0) SetTarget(comps[newIdx]);

        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Select all"))
                selectedNames = members.Select(m => m.Name).Distinct().ToList();
            if (GUILayout.Button("Select none"))
                selectedNames.Clear();
        }

        scroll = EditorGUILayout.BeginScrollView(scroll);
        foreach (MemberInfo m in members)
        {
            bool on = selectedNames.Contains(m.Name);
            using (new EditorGUILayout.HorizontalScope())
            {
                bool now = EditorGUILayout.ToggleLeft(m.Name + "  (" + TypeName(m) + ")", on);
                if (Application.isPlaying)
                    EditorGUILayout.LabelField(string.Join(" | ", Flatten(m).Select(kv => kv.Value)), GUILayout.Width(170));

                if (now != on)
                {
                    if (now) selectedNames.Add(m.Name);
                    else selectedNames.Remove(m.Name);
                }
            }
        }
        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space();
        interval = Mathf.Max(0f, EditorGUILayout.FloatField("Record interval (s)", interval));
        delimiter = (Delimiter)EditorGUILayout.EnumPopup("Delimiter", delimiter);

        using (new EditorGUI.DisabledScope(selectedNames.Count == 0))
        {
            if (GUILayout.Button("Export snapshot (Name, Value)"))
                ExportSnapshot();

            using (new EditorGUI.DisabledScope(!Application.isPlaying && !recording))
            {
                if (!recording)
                {
                    if (GUILayout.Button("Start recording (Play mode)"))
                        StartRecording();
                }
                else if (GUILayout.Button("Stop recording"))
                {
                    StopRecording();
                }
            }
        }

        if (recording)
            EditorGUILayout.HelpBox("Recording...", MessageType.Warning);
    }

    #endregion
}