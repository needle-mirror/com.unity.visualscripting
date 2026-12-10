# Create a custom property drawer for a custom type

If you want to use a custom type from a custom class in Visual Scripting, and you don't have access to its source code, you must create a custom property drawer.

You can't assign a value to a custom type inside the Unity Editor or initialize the value for a variable with a custom type if it doesn't have a property drawer.

> [!NOTE]
> You can only create a custom property drawer for a class that has the `[Serializable]` attribute in its source code.

> [!IMPORTANT]
> Visual Scripting draws custom property drawers with Unity's Immediate Mode GUI (IMGUI) system. Your property drawer must override the [`OnGUI`](https://docs.unity3d.com/ScriptReference/PropertyDrawer.OnGUI.html) method. Visual Scripting doesn't display property drawers that only implement the UI Toolkit [`CreatePropertyGUI`](https://docs.unity3d.com/ScriptReference/PropertyDrawer.CreatePropertyGUI.html) method in the Graph Inspector or the Blackboard.

To create a custom property drawer:

1. [!include[vs-open-project-window](./snippets/vs-open-project-window.md)]

2. Open a folder named `Editor`, or create one if your project doesn't have one. Unity excludes scripts in `Editor` folders from builds.

3. [!include[vs-create-c-script-project](./snippets/vs-create-c-script-project.md)]

4. Enter a name, such as `CounterDrawer`, for the new script file, and press **Enter**.

5. [!include[vs-open-new-external-code](./snippets/vs-open-new-external-code.md)]

6. Remove the `Start` and `Update` methods and their comments from the script file.

7. Above the line that defines your new `public class`, add a `[CustomPropertyDrawer]` attribute.

8. In the parameters for the `[CustomPropertyDrawer]` attribute, specify a `typeof` parameter with the name of the type you want to assign to this property drawer, exactly as it appears in Unity.

9. Change the `MonoBehaviour` class at the end of your `public class` definition to `PropertyDrawer`.

10. Override the `OnGUI` method, and use the [`EditorGUI`](https://docs.unity3d.com/ScriptReference/EditorGUI.html) class to draw your type's fields inside the `position` rectangle that `OnGUI` receives. Don't use `EditorGUILayout`, because property drawers don't support automatic layout.

> [!NOTE]
> After you create a custom property drawer, you must generate the required property provider scripts. Go to **Edit** &gt; **Project Settings** &gt; **Visual Scripting**, and select **Generate**. For more information, refer to [Configure project settings](vs-configuration.md).

The following example uses a `Counter` type with three fields. Save the `Counter` class in its own script file, outside any `Editor` folder, so that it's available at runtime:

```csharp
using System;
using UnityEngine;

[Serializable]
public class Counter
{
    public int amount;
    public string unit;
    public string name;
}
```

The following example shows a finished property drawer script for the `Counter` type:

```csharp
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(Counter))]
public class CounterDrawer : PropertyDrawer
{
    // Draw the property inside the given rect
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        // Using BeginProperty / EndProperty on the parent property means that
        // prefab override logic works on the entire property.
        EditorGUI.BeginProperty(position, label, property);

        // Draw label
        position = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), label);

        // Don't indent child fields
        var indent = EditorGUI.indentLevel;
        EditorGUI.indentLevel = 0;

        // Calculate rects
        var amountRect = new Rect(position.x, position.y, 30, position.height);
        var unitRect = new Rect(position.x + 35, position.y, 50, position.height);
        var nameRect = new Rect(position.x + 90, position.y, position.width - 90, position.height);

        // Draw fields - pass GUIContent.none to each so they are drawn without labels
        EditorGUI.PropertyField(amountRect, property.FindPropertyRelative("amount"), GUIContent.none);
        EditorGUI.PropertyField(unitRect, property.FindPropertyRelative("unit"), GUIContent.none);
        EditorGUI.PropertyField(nameRect, property.FindPropertyRelative("name"), GUIContent.none);

        // Set indent back to what it was
        EditorGUI.indentLevel = indent;

        EditorGUI.EndProperty();
    }
}
```

For more information on how to create and design a custom property drawer, see the [`PropertyDrawer`](https://docs.unity3d.com/ScriptReference/PropertyDrawer.html) class and its related methods in the Unity Scripting API.

