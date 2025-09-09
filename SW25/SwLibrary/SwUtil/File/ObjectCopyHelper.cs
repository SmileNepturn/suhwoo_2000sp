using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

public static class ObjectCopyHelper
{
    public static void CopyPropertiesFrom<T>(this T target, T source) where T : class
    {
        if (source == null || target == null)
            return;

        var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.FlattenHierarchy)
                             .Where(p => p.CanRead && p.CanWrite);

        foreach (var prop in props)
        {
            try
            {
                var value = prop.GetValue(source, null);
                prop.SetValue(target, value, null);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Copy Error] {typeof(T).Name}.{prop.Name}: {ex.Message}");
            }
        }
    }

    public static void CopyFieldsAndPropertiesFrom<T>(this T target, T source) where T : class
    {
        if (source == null || target == null)
            return;

        // 1. 속성 복사
        var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.FlattenHierarchy)
                             .Where(p => p.CanRead && p.CanWrite);

        foreach (var prop in props)
        {
            try
            {
                var value = prop.GetValue(source);
                prop.SetValue(target, value);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Property Copy Error] {prop.Name}: {ex.Message}");
            }
        }

        // 2. 필드 복사 (public만)
        var fields = typeof(T).GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.FlattenHierarchy);

        foreach (var field in fields)
        {
            try
            {
                var value = field.GetValue(source);
                field.SetValue(target, value);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Field Copy Error] {field.Name}: {ex.Message}");
            }
        }
    }

    public static void CopyFrom<TKey, TValue>(this Dictionary<TKey, TValue> target, Dictionary<TKey, TValue> source)
    {
        target.Clear();
        foreach (var kv in source)
            target[kv.Key] = kv.Value;
    }

    public static void CopyFromDeep<TK, TV>(this Dictionary<TK, TV> target, Dictionary<TK, TV> source)
    where TV : class, new()
    {
        if (source == null || target == null)
            return;

        target.Clear();
        foreach (var kv in source)
        {
            var copy = new TV();
            copy.CopyFieldsAndPropertiesFrom(kv.Value); // 속성 기반 복사
            target[kv.Key] = copy;
        }
    }

    public static void CopyFrom<T>(this List<T> target, List<T> source)
    {
        if (source == null || target == null)
            return;

        target.Clear();
        target.AddRange(source); // 얕은 복사
    }

    public static void CopyFromDeep<T>(this List<T> target, List<T> source) where T : class, new()
    {
        if (source == null || target == null)
            return;

        target.Clear();
        foreach (var item in source)
        {
            if (item == null)
            {
                target.Add(null);
                continue;
            }

            var copy = new T();
            copy.CopyFieldsAndPropertiesFrom(item);
            target.Add(copy);
        }
    }
}
