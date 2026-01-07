using System.Collections.Generic;
using UnityEngine;

public class Sphere : MonoBehaviour
{
    private NodeRoot _root;
    private Transform _sphere;
    
    private List<Transform> _waypoints = new();
    
    public Transform Spehre => _sphere;
    public List<Transform> Waypoints => _waypoints;

    private void OnEnable()
    {
        _sphere = this.transform;

        foreach (var waypoint in GameObject.FindGameObjectsWithTag("Waypoint"))
        {
            _waypoints.Add(waypoint.transform);
        }
    }

    private void Start()
    {
        // Add first node to root node
        _root = new NodeRoot();
        NodeSelector selector = new NodeSelector();
        _root.SetChild(selector);

        // Part on Chase
        NodeSequence a = new NodeSequence();
        selector.AddChild(a);
        NodeLeaf aa = new IsPlayerVisible();
        NodeLeaf ab = new Chase();
        a.AddChild(aa);
        a.AddChild(ab);

        // Part on Patrol
        NodeLeaf bb = new Patrol();
        selector.AddChild(bb);

        // _root -> selector -> a -> aa
        //                        -> qb
        //                   -> bb
    }

    private void Update()
    {
        _root.Execute();
    }
}