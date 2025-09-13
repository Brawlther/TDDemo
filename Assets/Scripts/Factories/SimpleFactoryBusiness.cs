using UnityEngine;

public class SimpleFactoryBusiness
{
    public static SimpleFactoryBusiness Instance { get; private set; } = new SimpleFactoryBusiness();

    public T TryGetComponent<T>(Transform trans) where T : Component
    {
        return trans.GetComponentInChildren<T>() ?? SimpleFactory.CreateInstance<T>();
    }
}
