using UnityEngine;

public static class Require
{
    public static bool Field(Object owner, Object value, string fieldName)
    {
        if (value != null)
        {
            return true;
        }
        Debug.LogError($"{owner.name} ({owner.GetType().Name}) : le champ « {fieldName} » est vide dans l'Inspector.", owner);
        return false;
    }

    public static bool NotEmpty<T>(Object owner, T[] values, string fieldName) where T : Object
    {
        if (values == null || values.Length == 0)
        {
            Debug.LogError($"{owner.name} ({owner.GetType().Name}) : la liste « {fieldName} » est vide dans l'Inspector.", owner);
            return false;
        }
        for (int i = 0; i < values.Length; i++)
        {
            if (values[i] == null)
            {
                Debug.LogError($"{owner.name} ({owner.GetType().Name}) : l'élément {i} de « {fieldName} » est vide dans l'Inspector.", owner);
                return false;
            }
        }
        return true;
    }
}
