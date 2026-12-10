# Use Visual Scripting with Unity Build Automation

At build time, Unity removes any code that isn't used by a project to reduce build size. This can cause problems with Visual Scripting because Unity can remove code that's necessary for Script Graphs to run in a project.

Visual Scripting generates an `AotStubs.cs` file, which stores the Unity APIs that graphs use. With the `AotStubs.cs` file, Unity doesn't remove any Unity APIs used in a graph from a build.

Visual Scripting generates the `AotStubs.cs` file at the start of every build, and deletes it when the build finishes. The file is in **Assets** &gt; **Unity.VisualScripting.Generated** &gt; **VisualScripting.Core**, but only while a build is in progress, so you can't find it after a local build completes.

Builds through Unity Build Automation can fail because Build Automation prevents domain reload between the prebuild and build phases of the project. Without a domain reload, the build doesn't include the generated `AotStubs.cs` file. For more information about domain reload, see [Domain Reloading](https://docs.unity3d.com/Manual/DomainReloading.html) in the Unity User Manual.

To make sure Build Automation includes the `AotStubs.cs` file, generate the file in the Unity Editor without a build, and add it to your source control system.

## Generate the AotStubs.cs file

To generate the `AotStubs.cs` file without a build, add an Editor script that runs the Visual Scripting AOT prebuild step from a menu item:

1. In the [Project window](https://docs.unity3d.com/Manual/ProjectView.html), create a folder named `Editor`, if your project doesn't already have one.

2. In the `Editor` folder, create a C# script named `GenerateAotStubs.cs`, and replace its contents with the following code:

    ```csharp
    using Unity.VisualScripting;
    using UnityEditor;

    public static class GenerateAotStubs
    {
        [MenuItem("Tools/Visual Scripting/Generate AOT Stubs")]
        public static void Generate()
        {
            // Makes sure Visual Scripting is initialized, even if you haven't opened a graph
            // in this Editor session. Otherwise, the next step does nothing.
            VSUsageUtility.isVisualScriptingUsed = true;

            // Runs the same step that Visual Scripting runs at the start of a build.
            // Unlike a build, this doesn't delete AotStubs.cs afterward.
            new AotPreBuilder().OnPreprocessBuild(null);
        }
    }
    ```

3. Save the script and return to the Unity Editor.

4. Go to **Tools** &gt; **Visual Scripting** &gt; **Generate AOT Stubs**.

    Visual Scripting searches your project settings, assets, and the scenes in your build settings for the Unity APIs that your graphs use, and writes them to **Assets** &gt; **Unity.VisualScripting.Generated** &gt; **VisualScripting.Core** &gt; `AotStubs.cs`.

5. Add the `AotStubs.cs` file to your source control system.

Your Build Automation settings might automatically trigger a new build of the project after you commit the `AotStubs.cs` file. For more information about version control systems and Build Automation, see the [Unity Build Automation](https://docs.unity.com/en-us/build-automation) documentation.

## Keep the AotStubs.cs file up to date

The `AotStubs.cs` file only includes the Unity APIs that your graphs use when you generate it. If you add nodes that use new Unity APIs to your graphs, repeat the steps in [Generate the AotStubs.cs file](#generate-the-aotstubscs-file) and commit the updated file.

> [!NOTE]
> When you build your project locally, Visual Scripting deletes the `AotStubs.cs` file after the build finishes. Don't commit this deletion to your source control system. Restore the file from source control, or generate it again.
