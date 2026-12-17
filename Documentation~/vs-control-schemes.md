# Choose a control scheme

Switch between the Default and Alternate control schemes to change how you interact with graphs in the Graph Editor.

## Change the control scheme

To change your control scheme:

1. Go to **Edit** > **Preferences** (macOS: **Unity** > **Settings**).
1. Select **Visual Scripting**.
1. Set **Control Scheme** to **Default** or **Alternate**.

The Graph Editor now uses the controls for the scheme you selected.

For more information about the other Visual Scripting preferences, refer to [Configure your preferences](vs-set-preferences.md).

## Controls for each control scheme

The following table lists the controls for each control scheme.

|**Action** |**Default control scheme** |**Alternate control scheme** |
|:---|:---|:---|
|[**Pan**](#pan)| Middle-click and drag | Middle-click and drag <br/>**Alt**+click and drag (macOS: **Option**+click and drag) |
|[**Pan vertically**](#pan-vertically) | Scroll | N/A |
|[**Zoom in and out**](#zoom-in-and-out) | **Ctrl**+scroll (macOS: **Cmd**+scroll) | Scroll |
|[**Frame selected**](#frame-selected) | **Home**, with one or more items selected | **Home**, with one or more items selected |
|[**Frame all**](#frame-all) | **Home**, with no items selected | **Home**, with no items selected |
|[**Create selection**](#create-selection) | Click and drag | Click and drag |
|[**Select all**](#select-all) | **Ctrl**+**A** (macOS: **Cmd**+**A**) | **Ctrl**+**A** (macOS: **Cmd**+**A**) |
|[**Open context menu**](#open-context-menu)| Right-click (macOS: **Ctrl**+click) <br/>**Ctrl**+**E** (macOS: **Cmd**+**E**) | Right-click (macOS: **Ctrl**+click) <br/>**Ctrl**+**E** (macOS: **Cmd**+**E**) |
|[**Create node group**](#create-node-group)| **Ctrl**+click (macOS: **Cmd**+click) and drag | **Ctrl**+click (macOS: **Cmd**+click) and drag |
|[**Copy selection**](#copy-selection)| **Ctrl**+**C** (macOS: **Cmd**+**C**) | **Ctrl**+**C** (macOS: **Cmd**+**C**) |
|[**Paste selection**](#paste-selection)| **Ctrl**+**V** (macOS: **Cmd**+**V**) | **Ctrl**+**V** (macOS: **Cmd**+**V**) |
|[**Cut selection**](#cut-selection)| **Ctrl**+**X** (macOS: **Cmd**+**X**) | **Ctrl**+**X** (macOS: **Cmd**+**X**) |
|[**Duplicate selection**](#duplicate-selection)| **Ctrl**+**D** (macOS: **Cmd**+**D**) | **Ctrl**+**D** (macOS: **Cmd**+**D**) |
|[**Delete selection**](#delete-selection)| **Del** | **Del** |
|[**Maximize Graph window**](#maximize-graph-window)| **Shift**+**Spacebar** <br/>Double-click | **Shift**+**Spacebar** <br/>Double-click |
|[**Move group without child nodes**](#move-group-without-child-nodes)| **Alt**+click (macOS: **Option**+click) and drag the group's title bar | **Ctrl**+click (macOS: **Cmd**+click) and drag the group's title bar |
|[**Move node on one axis**](#move-node-on-one-axis)| **Shift**+click and drag vertically or horizontally | **Shift**+click and drag vertically or horizontally |

## Pan

Pan to move the viewable area in the Graph Editor to any part of your graph.

## Pan vertically

With the **Default** control scheme, pan the view in the Graph Editor vertically with the scroll wheel on your mouse.

## Zoom in and out

Change the zoom level in the Graph window to control how much of your graph is visible in the Graph Editor.

You can also set your zoom level with the toolbar in the Graph window. For more information, refer to [The interface](vs-interface-overview.md#the-graph-toolbar).

## Frame selected

After you select a node or another item in your graph, press **Home** to center your selected item in the Graph Editor.

![The Graph window, with a Set Variable node selected and framed in the center of the Graph Editor.](images/vs-frame-selected.png)

## Frame all

With no nodes or items selected, press **Home** to center your entire graph in the Graph Editor. Your zoom level automatically adjusts to accommodate the size of your graph.

![The Graph window, with an entire script graph displayed in the Graph Editor at a zoom level of 0.4x.](images/vs-frame-all.png)

## Create selection

Click and drag to create a selection box around any nodes or items in your graph that you want to select.

![The Graph window, with a selection box around four nodes in the Graph Editor.](images/vs-create-selection.png)

When you have multiple items selected, click and drag a single item to move the entire selection.

## Select all

Press **Ctrl**+**A** (macOS: **Cmd**+**A**) to select all items in your current graph.

## Open context menu

Open the context menu to perform certain actions on state graphs or to manipulate a selection in a script graph. In a state graph, you can create states and add transitions.

![The Graph window, with the context menu open and displaying the options for a selection in a script graph.](images/vs-context-menu.png)

## Create node group

Create a group of nodes to keep related sections of your graph together or to move multiple nodes at a time. For more information on node groups, refer to [Create node groups](vs-groups.md).

![The Graph window, with a node group named "Variable Input" around three nodes.](images/vs-node-group.png)

## Copy selection

Copy your current selection to move it to another graph or to another location in your current graph.

## Paste selection

Paste the contents of a copied or cut selection into your graph.

## Cut selection

Cut your current selection to move it to another graph or to another location in your current graph.

## Duplicate selection

Duplicate a selection to instantly create a copy of your current selection to use elsewhere in your current graph.

![The Graph window, with three duplicated nodes on top of the original selected nodes.](images/vs-duplicate-selection.png)

## Delete selection

Delete your current selection to remove it from your graph.

## Maximize Graph window

After you dock the Graph window in the Unity Editor, press **Shift**+**Spacebar** or double-click to maximize your Graph window so that it fills the Unity Editor.

## Move group without child nodes

You can move a group in your graph without any of the nodes contained inside that group.

![The Graph window, with a node group moved to another location without its child nodes.](images/vs-move-group.png)

## Move node on one axis

**Shift**+click and drag to move a node in only one direction at a time in the Graph Editor. The node can move either vertically or horizontally.
