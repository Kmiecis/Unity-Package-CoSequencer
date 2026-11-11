using Common.Coroutines;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace CommonEditor.Coroutines
{
    [CustomPropertyDrawer(typeof(SelectableReferenceAttribute))]
    internal class SelectableReferenceDrawer : PropertyDrawer
    {
        private struct Naming
        {
            public string name;
            public string path;
            public int group;
        }

        private const int GroupSectionSize = 1000;

        private static readonly Dictionary<string, object> _references = new Dictionary<string, object>();
        private static readonly Dictionary<Type, Naming> _namings = new Dictionary<Type, Naming>();

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (IsDrawerValid())
            {
                FixDuplicates(property);

                var hierarchyMode = EditorGUIUtility.hierarchyMode;
                EditorGUIUtility.hierarchyMode = hierarchyMode || property.IsInArray();
                try
                {
                    DrawDropdown(position, property, label);

                    EditorGUI.PropertyField(position, property, GUIContent.none, true);
                }
                finally
                {
                    EditorGUIUtility.hierarchyMode = hierarchyMode;
                }
            }
            else
            {
                EditorGUI.PropertyField(position, property, label, true);
            }
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        private void DrawDropdown(Rect position, SerializedProperty property, GUIContent label)
        {
            var content = new GUIContent($"{label.text} ({GetLabelTypeName(property)})", label.tooltip);

            position.height = EditorGUIUtility.singleLineHeight;
            position.xMin += GetFoldoutInset(property);

            if (EditorGUI.DropdownButton(position, content, FocusType.Keyboard))
            {
                var fieldType = GetManagedType(property.managedReferenceFieldTypename);
                if (fieldType == null)
                    return;

                var menu = new GenericMenu();

                var section = 0;
                foreach (var subtype in GetSubTypes(fieldType))
                {
                    var current = GetSection(subtype);
                    if (menu.GetItemCount() > 0 && section != current)
                    {
                        menu.AddSeparator(string.Empty);
                    }
                    section = current;

                    menu.AddItem(new GUIContent(GetTypePath(subtype)), false, OnMenuAdd, subtype);
                }

                menu.ShowAsContext();
            }

            void OnMenuAdd(object type)
            {
                var instanceType = (Type)type;

                property.serializedObject.Update();

                var previous = property.managedReferenceValue;
                if (previous == null)
                {
                    property.managedReferenceValue = Activator.CreateInstance(instanceType);
                }
                else if (previous.GetType() != instanceType)
                {
                    var instance = Activator.CreateInstance(instanceType);
                    EditorUtility.CopySerializedManagedFieldsOnly(previous, instance);
                    property.managedReferenceValue = instance;
                }

                property.serializedObject.ApplyModifiedProperties();
            }
        }

        private bool IsDrawerValid()
        {
            var fieldType = GetElementType(fieldInfo.FieldType);
            if (fieldType.IsValueType)
            {
                Debug.LogWarning(Format("Requires reference type field"));
                return false;
            }

            if (fieldInfo.GetCustomAttribute<SerializeReference>() == null)
            {
                Debug.LogWarning(Format($"Requires {nameof(SerializeReference)} attribute"));
                return false;
            }

            return true;
        }

        private string Format(string message)
        {
            return $"{attribute} ({fieldInfo.Name}): {message}";
        }

        private static Type GetElementType(Type type)
        {
            if (type.IsArray)
            {
                return type.GetElementType();
            }
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
            {
                return type.GetGenericArguments()[0];
            }
            return type;
        }

        private static Type GetManagedType(string managedReferenceTypename)
        {
            var split = managedReferenceTypename.Split(' ');
            if (split.Length != 2)
                return null;
            return Type.GetType(split[1] + ", " + split[0]);
        }

        private static List<Type> GetSubTypes(Type fieldType)
        {
            var result = new List<Type>();

            foreach (var subtype in TypeCache.GetTypesDerivedFrom(fieldType))
            {
                if (IsTypeValid(subtype))
                {
                    result.Add(subtype);
                }
            }

            result.Sort(CompareTypes);

            return result;
        }

        private static int CompareTypes(Type l, Type r)
        {
            var bySection = GetSection(l).CompareTo(GetSection(r));
            if (bySection != 0)
                return bySection;

            var byGroup = GetNaming(l).group.CompareTo(GetNaming(r).group);
            if (byGroup != 0)
                return byGroup;

            return string.Compare(GetTypeName(l), GetTypeName(r), StringComparison.Ordinal);
        }

        private static int GetSection(Type type)
        {
            return GetNaming(type).group / GroupSectionSize;
        }

        private static bool IsTypeValid(Type type)
        {
            return (
                !type.IsInterface &&
                !type.IsAbstract &&
                !type.IsGenericTypeDefinition &&
                !typeof(UnityEngine.Object).IsAssignableFrom(type) &&
                type.GetCustomAttribute<ObsoleteAttribute>() == null
            );
        }

        private static string GetLabelTypeName(SerializedProperty property)
        {
            var type = GetManagedType(property.managedReferenceFullTypename);
            return type != null ? GetTypeName(type) : "null";
        }

        private static string GetTypeName(Type type)
        {
            return GetTypePath(type).Replace("/", " - ");
        }

        private static string GetTypePath(Type type)
        {
            var naming = GetNaming(type);
            return naming.path != null ? naming.path + '/' + naming.name : naming.name;
        }

        private static Naming GetNaming(Type type)
        {
            if (!_namings.TryGetValue(type, out var result))
            {
                result = new Naming { name = type.Name, group = CoSegmentGroup.Custom };

                foreach (var attribute in type.GetCustomAttributes(false))
                {
                    var attributeType = attribute.GetType();
                    if (attributeType.Name == nameof(NamedReferenceAttribute))
                    {
                        var name = attributeType.GetField("name")?.GetValue(attribute) as string;
                        var path = attributeType.GetField("path")?.GetValue(attribute) as string;

                        result.name = string.IsNullOrEmpty(name) ? type.Name : name;
                        result.path = string.IsNullOrEmpty(path) ? null : path;

                        if (attributeType.GetField("group")?.GetValue(attribute) is int group)
                        {
                            result.group = group;
                        }
                        break;
                    }
                }

                _namings[type] = result;
            }
            return result;
        }

        private static float GetFoldoutInset(SerializedProperty property)
        {
            if (EditorGUIUtility.hierarchyMode || !property.hasVisibleChildren)
            {
                return 0.0f;
            }
            return EditorStyles.foldout.padding.left - EditorStyles.label.padding.left;
        }

        private void FixDuplicates(SerializedProperty property)
        {
            var current = property.managedReferenceValue;
            if (current == null)
                return;

            var target = property.serializedObject.targetObject;
            var prefix = target.GetInstanceID() + ":";
            var key = prefix + property.propertyPath;

            if (_references.TryGetValue(key, out var known) && ReferenceEquals(known, current))
                return;

            if (HasDuplicate(property, prefix, key, current))
            {
                var recreated = Activator.CreateInstance(current.GetType());
                EditorUtility.CopySerializedManagedFieldsOnly(current, recreated);
                current = recreated;

                property.managedReferenceValue = current;
            }

            _references[key] = current;
        }

        private static bool HasDuplicate(SerializedProperty property, string prefix, string key, object value)
        {
            foreach (var entry in _references)
            {
                if (entry.Key != key && entry.Key.StartsWith(prefix) && ReferenceEquals(entry.Value, value))
                {
                    var path = entry.Key.Substring(prefix.Length);
                    var other = property.serializedObject.FindProperty(path);
                    if (other != null &&
                        other.propertyType == SerializedPropertyType.ManagedReference &&
                        ReferenceEquals(other.managedReferenceValue, value))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
