# Create a Custom Scripting Event node

You can create a Custom Scripting Event node with a C# script. With C#, you can customize all aspects of your Custom Scripting Event, unlike a Visual Scripting custom Event. For more information on the different types of custom Events, see [Custom Events](vs-custom-events.md).

## Create the node and add it to the fuzzy finder

To create a Custom Scripting Event node: 

1. [!include[vs-open-project-window](./snippets/vs-open-project-window.md)]

1. [!include[vs-right-click-project](./snippets/custom-events/vs-right-click-project.md)]

1. [!include[vs-create-c-script-project](./snippets/vs-create-c-script-project.md)]

1. Enter a name, such as `MyEventNode`, for the new script file.

1. Press Enter.

1. [!include[vs-open-new-external-code](./snippets/vs-open-new-external-code.md)]

1. In your external editor, copy and paste the following code into the C# script: 

    ```csharp
   using Unity.VisualScripting;
   using UnityEngine;
   
   //Register a string name for your Custom Scripting Event to hook it to an Event. You can save this class in a separate file and add multiple Events to it as public static strings.
   public static class EventNames
   {
      public static string MyCustomEvent = "MyCustomEvent";
   }
   
   [UnitTitle("On my Custom Event")]//The Custom Scripting Event node to receive the Event. Add "On" to the node title as an Event naming convention.
   [UnitCategory("Events\\MyEvents")]//Set the path to find the node in the fuzzy finder as Events > My Events.
   public class MyCustomEvent : EventUnit<int>
   {
      [DoNotSerialize]// No need to serialize ports.
      public ValueOutput result { get; private set; }// The Event output data to return when the Event is triggered.
      protected override bool register => true;
      
      // Add an EventHook with the name of the Event to the list of Visual Scripting Events.
      // This hook has no target, so the node responds to every global trigger of the Event.
      public override EventHook GetHook(GraphReference reference)
      {
          return new EventHook(EventNames.MyCustomEvent);
      }
      protected override void Definition()
      {
          base.Definition();
          // Setting the value on our port.
          result = ValueOutput<int>(nameof(result));
      }
      // Setting the value on our port.
      protected override void AssignArguments(Flow flow, int data)
      {
          flow.SetValue(result, data);
      }
   }
    ```
1. [!include[vs-save-script](./snippets/vs-save-script.md)] 

1. [!include[vs-return-unity](./snippets/vs-return-unity.md)]

1. [!include[vs-regen-node-library](./snippets/vs-regen-node-library.md)]

1. [Open a Script Graph](vs-open-graph-edit.md) where you want to add your new node.

1. [!include[vs-open-fuzzy-finder](./snippets/vs-open-fuzzy-finder.md)].

1. Go to **Events** &gt; **My Events**. 

1. Select your **On My Custom Event** node to add it to the graph.
  
     > [!NOTE]
     > If you change the `UnitTitle` or `UnitCategory` attributes for the node in your code, the node appears in the location in the fuzzy finder with the name that you specify. 

   ![An image of the Graph Editor with the On my Custom Event node. It has a Trigger Output port and an integer data output port called Result.](images/vs-custom-event-node.png)

After you regenerate your Node Library, the Custom Scripting Event node appears in the fuzzy finder. If you didn't change the `[UnitCategory]` or `[UnitTitle]` from the sample code, then the fuzzy finder displays the node under **Events** &gt; **MyEvents**, as the **On my Custom Event** node. For more information on the fuzzy finder, see [The interface](vs-interface-overview.md#the-fuzzy-finder).

## Make your Event node respond to a specific GameObject

The `EventHook` that `GetHook` returns decides which triggers your Custom Scripting Event node responds to. Visual Scripting only runs the node when the hook that sends the Event matches the hook that the node listens for, including its target.

The previous example creates a global Event:

- The hook, `new EventHook(EventNames.MyCustomEvent)`, has no target.
- Triggers without a target, such as `EventBus.Trigger(EventNames.MyCustomEvent, 2)`, run the node in every Script Graph in the scene that contains the node.
- Triggers with a target GameObject, such as `EventBus.Trigger(EventNames.MyCustomEvent, target, 2)`, don't run the node.

To create a targeted Event, which you send to one GameObject, use a targeted hook instead. Use one of the following methods:

- To make the node always listen on the GameObject that runs its Script Graph, [add `reference.self` to the hook](#use-the-gameobject-that-runs-the-graph-as-the-target). This method changes one line of your existing node.
- To let graph authors choose the GameObject in the Graph Editor, [add a Target port to your node](#add-a-target-port-to-your-node).

### Use the GameObject that runs the graph as the target

To make your node respond only to Events sent to the GameObject that runs its Script Graph, replace the `GetHook` method in your `MyEventNode` script with the following code:

```csharp
public override EventHook GetHook(GraphReference reference)
{
    // Listen only for Events that target the GameObject that runs this graph.
    return new EventHook(EventNames.MyCustomEvent, reference.self);
}
```

To trigger the node, pass that GameObject as the target:

```csharp
EventBus.Trigger(EventNames.MyCustomEvent, target, 2);
```

The node now runs only when the Event targets the GameObject that runs its Script Graph. Global triggers without a target no longer run the node.

### Add a Target port to your node

`GameObjectEventUnit<TArgs>` is a variant of `EventUnit<TArgs>` for Events that target a GameObject. It adds a **Target** port to the node, and the built-in **Custom Event** node uses it.

To create a Custom Scripting Event node with a **Target** port:

1. Create a new C# script, such as `MyTargetedEventNode`, in the same way as in [Create the node and add it to the fuzzy finder](#create-the-node-and-add-it-to-the-fuzzy-finder). Keep your `MyEventNode` script, because this script uses its `EventNames` class.

1. Copy and paste the following code into the new script:

    ```csharp
    using System;
    using Unity.VisualScripting;

    [UnitTitle("On my Targeted Event")]
    [UnitCategory("Events\\MyEvents")]
    public class MyTargetedEvent : GameObjectEventUnit<int>
    {
        [DoNotSerialize]
        public ValueOutput result { get; private set; }

        // A Custom Scripting Event doesn't need a Unity message listener component on the target.
        public override Type MessageListenerType => null;

        // The name of the Event. GameObjectEventUnit adds the value of the Target port to the hook.
        protected override string hookName => EventNames.MyCustomEvent;

        protected override void Definition()
        {
            // Call the base method to add the Trigger output and Target input ports.
            base.Definition();
            result = ValueOutput<int>(nameof(result));
        }

        protected override void AssignArguments(Flow flow, int data)
        {
            flow.SetValue(result, data);
        }
    }
    ```

1. [!include[vs-save-script](./snippets/vs-save-script.md)]

1. [!include[vs-return-unity](./snippets/vs-return-unity.md)]

1. [!include[vs-regen-node-library](./snippets/vs-regen-node-library.md)]

The fuzzy finder displays the node under **Events** &gt; **MyEvents**, as the **On my Targeted Event** node. The node has a **Target** port. If you don't connect a GameObject to the port, the node uses the GameObject that runs the graph.

To trigger the node, call `EventBus.Trigger(EventNames.MyCustomEvent, target, 2)`, where `target` is the GameObject that the **Target** port provides.

> [!NOTE]
> The node reads the **Target** port when it starts to listen for the Event, for example when the Script Graph is enabled. If the value of the port changes later, the node keeps listening on the original GameObject.

## Pass more than one value to your Event

`EventUnit<TArgs>` and `GameObjectEventUnit<TArgs>` take one type argument, which is the type of the data that the Event sends. There's no `EventUnit<T1, T2>` type. To send more than one value, use a struct or class that holds the values as `TArgs`, and add one output port for each value.

To create a Custom Scripting Event node that passes more than one value:

1. Create a new C# script, such as `MyDamageEventNode`, in the same way as in [Create the node and add it to the fuzzy finder](#create-the-node-and-add-it-to-the-fuzzy-finder).

1. Copy and paste the following code into the new script:

    ```csharp
    using Unity.VisualScripting;

    // Holds the values that the Event sends.
    public struct MyDamageEventArgs
    {
        public string attackerName;
        public int amount;

        public MyDamageEventArgs(string attackerName, int amount)
        {
            this.attackerName = attackerName;
            this.amount = amount;
        }
    }

    [UnitTitle("On my Damage Event")]
    [UnitCategory("Events\\MyEvents")]
    public class MyDamageEvent : EventUnit<MyDamageEventArgs>
    {
        public static readonly string EventName = "MyDamageEvent";

        [DoNotSerialize]
        public ValueOutput attackerName { get; private set; }

        [DoNotSerialize]
        public ValueOutput amount { get; private set; }

        protected override bool register => true;

        public override EventHook GetHook(GraphReference reference)
        {
            return new EventHook(EventName);
        }

        protected override void Definition()
        {
            base.Definition();

            // Add one output port for each value in MyDamageEventArgs.
            attackerName = ValueOutput<string>(nameof(attackerName));
            amount = ValueOutput<int>(nameof(amount));
        }

        protected override void AssignArguments(Flow flow, MyDamageEventArgs data)
        {
            flow.SetValue(attackerName, data.attackerName);
            flow.SetValue(amount, data.amount);
        }
    }
    ```

1. [!include[vs-save-script](./snippets/vs-save-script.md)]

1. [!include[vs-return-unity](./snippets/vs-return-unity.md)]

1. [!include[vs-regen-node-library](./snippets/vs-regen-node-library.md)]

The fuzzy finder displays the node under **Events** &gt; **MyEvents**, as the **On my Damage Event** node. The node has an **Attacker Name** and an **Amount** output port.

To trigger the Event, create an instance of the struct with the values to send:

```csharp
EventBus.Trigger(MyDamageEvent.EventName, new MyDamageEventArgs("Goblin", 10));
```

When the Event triggers, the node outputs `Goblin` from **Attacker Name** and `10` from **Amount**.

## Next steps 

After you create your Custom Scripting Event node, you can [create a Custom Scripting Event Sender node](vs-create-own-custom-event-send-node.md) to trigger your Event from another Script Graph or location in the same Script Graph. You can also [create a script to trigger your Event from code](vs-create-own-custom-event-node-trigger-code.md) or [create a script to listen to your Event](vs-create-own-custom-event-listen-code.md).
