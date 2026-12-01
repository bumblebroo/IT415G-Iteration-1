using System;
using UnityEngine;

public class BuiltInSort : Sorter {
    public override Entity[] Sort(Entity[] input) {
        Array.Sort(input);
        return input;
    }
}
