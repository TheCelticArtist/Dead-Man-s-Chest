using UnityEditor;
using UnityEngine;

// Draws a cutscene step in the Inspector: the Type, a short description,
// and only the fields that type uses.
[CustomPropertyDrawer(typeof(CutsceneStep))]
public class CutsceneStepDrawer : PropertyDrawer
{
    private static readonly string[] None = new string[0];

    // Description of each type, and the fields it uses
    private static string Describe(StepType type, out string[] fields)
    {
        switch (type)
        {
            case StepType.LockPlayer:
                fields = None;
                return "The player can't move or look around";
            case StepType.UnlockPlayer:
                fields = None;
                return "The player can move again (also done at the end of every cutscene)";
            case StepType.FadeOut:
                fields = new[] { "color", "duration" };
                return "The screen goes to Color in Duration seconds (0 = at once)";
            case StepType.FadeIn:
                fields = new[] { "duration" };
                return "The screen comes back from the fade in Duration seconds";
            case StepType.Flash:
                fields = new[] { "color", "duration" };
                return "The screen becomes Color at once, then clears in Duration seconds";
            case StepType.Line:
                fields = new[] { "text", "sound", "volume", "duration" };
                return "Subtitle, with an optional voice in Sound (Volume = its volume). Duration 0 = automatic";
            case StepType.Wait:
                fields = new[] { "duration" };
                return "Waits Duration seconds";
            case StepType.Sound:
                fields = new[] { "sound", "volume", "target" };
                return "Plays Sound at Volume. With a Target (GameObject with an AudioSource) it plays from there, without Sound it plays the Target's clip";
            case StepType.Page:
                fields = new[] { "text", "sound", "volume" };
                return "Shows a page (diary, report) until the player presses the interact key. Sound = optional voice reading it (stops when the page closes)";
            case StepType.Show:
                fields = new[] { "target" };
                return "Activates Target";
            case StepType.Hide:
                fields = new[] { "target" };
                return "Deactivates Target (an AudioSource stops playing)";
            case StepType.MoveCamera:
                fields = new[] { "target", "duration" };
                return "Moves the camera to Target (an empty GameObject) in Duration seconds";
            case StepType.ReturnCamera:
                fields = new[] { "duration" };
                return "Brings the camera back to the player's head in Duration seconds";
            case StepType.Volume:
                fields = new[] { "target", "value", "duration" };
                return "Brings the Weight of Target's Volume to Value (0-1) in Duration seconds";
        }

        fields = None;
        return "";
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        string[] fields;
        string description = Describe(TypeOf(property), out fields);

        float spacing = EditorGUIUtility.standardVerticalSpacing;
        float height = EditorGUIUtility.singleLineHeight + spacing;
        height += DescriptionHeight(description) + spacing;

        foreach (string name in fields)
            height += EditorGUI.GetPropertyHeight(property.FindPropertyRelative(name), true) + spacing;

        return height;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        string[] fields;
        string description = Describe(TypeOf(property), out fields);

        float spacing = EditorGUIUtility.standardVerticalSpacing;
        Rect line = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);

        // Type
        EditorGUI.PropertyField(line, property.FindPropertyRelative("type"), label);
        line.y += line.height + spacing;

        EditorGUI.indentLevel++;

        // Description
        line.height = DescriptionHeight(description);
        EditorGUI.LabelField(line, description, EditorStyles.wordWrappedMiniLabel);
        line.y += line.height + spacing;

        // Fields used by this type
        foreach (string name in fields)
        {
            SerializedProperty field = property.FindPropertyRelative(name);
            line.height = EditorGUI.GetPropertyHeight(field, true);
            EditorGUI.PropertyField(line, field, true);
            line.y += line.height + spacing;
        }

        EditorGUI.indentLevel--;
    }

    private static StepType TypeOf(SerializedProperty property)
    {
        return (StepType)property.FindPropertyRelative("type").enumValueIndex;
    }

    private static float DescriptionHeight(string description)
    {
        float width = EditorGUIUtility.currentViewWidth - 80f;
        return EditorStyles.wordWrappedMiniLabel.CalcHeight(new GUIContent(description), width);
    }
}
