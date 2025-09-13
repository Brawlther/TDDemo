using UnityEngine;

public class SimpleFactory
{
    public static T CreateInstance<T>() where T : Component
    {
        // Create new GameObject and add component of type T
        GameObject obj = new(typeof(T).Name);
        T target = obj.AddComponent<T>();
        return target;
    }
}
