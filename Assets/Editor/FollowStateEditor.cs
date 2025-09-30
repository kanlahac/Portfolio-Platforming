using UnityEditor;
using Characters.Npc.States;

[CustomEditor(typeof(FollowState))]
public class FollowStateEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
    }
}