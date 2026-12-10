# Listen to a Custom Scripting Event from a C# script

You can use a C# script to listen for or receive a Custom Scripting Event from a Script Graph. You can use an Event receiver script to execute additional logic in your application. 

> [!NOTE]
> Before you can create a listener for a Custom Scripting Event node, you must create a Custom Scripting Event node and its trigger. [!include[vs-tasks-note-end](./snippets/custom-events/vs-tasks-note-end.md)] and [Create a Custom Scripting Event Sender node](vs-create-own-custom-event-send-node.md).


To receive a Custom Scripting Event from a Script Graph: 

1. [!include[vs-open-project-window](./snippets/vs-open-project-window.md)]
 
1. [!include[vs-right-click-project](./snippets/custom-events/vs-right-click-project.md)]

1. [!include[vs-create-c-script-project](./snippets/vs-create-c-script-project.md)]

1. Enter a name, such as `EventReceiver`, for the new script file.

1. Press Enter. 

1. [!include[vs-open-new-external-code](./snippets/vs-open-new-external-code.md)] 

1. In your external editor, copy and paste the following code into your C# script: 

    ```csharp
   using System;
   using Unity.VisualScripting;
   using UnityEngine;

   public class EventReceiver : MonoBehaviour
   {
      EventHook hook;
      Action<int> handler;

      void Start()
      {
          // Keep the hook and handler so that OnDestroy can deregister them.
          hook = new EventHook(EventNames.MyCustomEvent);
          handler = i => Debug.Log("RECEIVED " + i);
          EventBus.Register(hook, handler);
      }

      void OnDestroy()
      {
          EventBus.Unregister(hook, handler);
      }
   }
    ```
1. [!include[vs-save-script](./snippets/vs-save-script.md)] 

1. [!include[vs-return-unity](./snippets/vs-return-unity.md)]

1. [!include[vs-open-hierarchy-window](./snippets/vs-open-hierarchy-window.md)]

1. Do one of the following in the Hierarchy window:
    - Select an existing GameObject where you want to attach the new script.
    - Select **Add New** (+) and in the menu, select a new GameObject to add to your scene from any of the available options. You can also right-click anywhere in the Hierarchy window and select the same options in the context menu.

1. [!include[vs-open-inspector-window](./snippets/vs-open-inspector-window.md)]

1. Select **Add Component**.

1. In the Component menu, enter the name of the script file. 

1. Select it to add it to the GameObject.

1. Select **Play** from [the Unity Editor's Toolbar](https://docs.unity3d.com/Manual/Toolbar.html) to enter Play mode. If you have [a Custom Scripting Event Sender node](vs-create-own-custom-event-send-node.md) or [a C# script to trigger your Event](vs-create-own-custom-event-node-trigger-code.md), you can trigger your Custom Scripting Event.

   The `EventReceiver` script logs the following message to the console every time the Event is triggered, as shown in the following image. 

   ![An image of the Console window. The Console contains a "RECEIVED 1" message from the EventReceiver script.](images/vs-custom-event-receiver-debug-log.png)

## Listen to the Event on a specific GameObject

The previous script listens for global Events, which have no target. It doesn't receive Events that you trigger with a target GameObject, such as `EventBus.Trigger(EventNames.MyCustomEvent, target, 2)`. For more information about global and targeted Events, refer to [Make your Event node respond to a specific GameObject](vs-create-own-custom-event-node.md#make-your-event-node-respond-to-a-specific-gameobject).

To receive Events sent to a specific GameObject, in the `Start` method of your `EventReceiver` script, replace the `hook` assignment with the following code:

```csharp
// Receive only the Events that target the GameObject this script is attached to.
hook = new EventHook(EventNames.MyCustomEvent, gameObject);
```

The `EventReceiver` script now logs a message only when you trigger the Event with its GameObject as the target.
 



