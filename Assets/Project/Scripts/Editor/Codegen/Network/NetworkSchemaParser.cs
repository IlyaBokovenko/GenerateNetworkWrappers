using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Project.Codegen.Attributes;
using Sirenix.Utilities;

namespace Project.Codegen.Editor.Network
{
    public class NetworkSchemaParser
    {
        private Policy _policy;

        private string _cachedEntityName;
        private Property[] _cachedProperties;
        private PackingEnum[] _cachedEnums;
        private Event[] _cachedEvents;
        private EventDelegate[] _cachedDelegates;
        private Command[] _cachedCommands;
        private string[] _cachedNamespaces;

        public NetworkSchemaParser(Policy policy)
        {
            _policy = policy;
        }

        public string GetEntityName()
        {
            return _cachedEntityName ??= CustomAttributeExtensions.GetCustomAttribute<Schema>(_policy.SchemaType).Entity;
        }

        public string[] GetNamespaces()
        {
            EnsureNamespaces();
            return _cachedNamespaces;
        }

        public Event[] GetEvents()
        {
            EnsureEvents();
            return _cachedEvents;
        }

        public EventDelegate[] GetEventDelegates()
        {
            EnsureEvents();
            return _cachedDelegates;
        }

        public Property[] GetProperties()
        {
            EnsureProperties();
            return _cachedProperties;
        }

        public PackingEnum[] GetPackingEnums()
        {
            EnsureProperties();
            return _cachedEnums;
        }

        public Command[] GetCommands()
        {
            EnsureCommands();
            return _cachedCommands;
        }

        private void EnsureCommands()
        {
            if(_cachedCommands != null)
                return;

            _cachedCommands = _policy.SchemaType
                .GetMethods()
                .Where(info => !info.IsSpecialName)
                .Select(info => new Command(info.Name, GetMethodArguments(info)))
                .ToArray();
                
            Argument[] GetMethodArguments(MethodInfo info)
            {
                return info
                    .GetParameters()
                    .Select(parameterInfo => new Argument(parameterInfo.ParameterType, parameterInfo.Name)).ToArray();
            }
        }

        private void EnsureProperties()
        {
            if(_cachedProperties != null)
                return;

            var props = new List<Property>();
            var enums = new Dictionary<string, PackingEnum>();
            foreach (var info in _policy.SchemaType.GetProperties())
            {
                var prop = new Property(info.Name, info.PropertyType);
                var defaultValue = info.GetCustomAttribute<DefaultValueAttribute>();
                prop.defaultValue = defaultValue?.Value;
                var packToEnums = info.GetCustomAttributes<PackToEnum>();
                if (packToEnums.Any())
                {
                    if (!typeof(bool).IsAssignableFrom(info.PropertyType))
                        throw new SchemaParsingException($"Property {info.Name} of schema {_policy.SchemaType}" +
                                                         $" marked with {nameof(PackToEnum)}, so it should be of bool type");
                    var attr = packToEnums.First();
                    if (!enums.TryGetValue(attr.Enum, out var packingEnum))
                    {
                        packingEnum = new PackingEnum($"{GetEntityName()}{attr.Enum}");
                        enums[attr.Enum] = packingEnum;
                    }

                    packingEnum.values.Add(info.Name);
                    prop.packingEnum = packingEnum;
                }
                props.Add(prop);
            }
            
            _cachedProperties = props.ToArray();
            _cachedEnums = enums.Values.ToArray();

            for (var i = 0; i < _cachedEnums.Length; i++)
            {

                if (_cachedEnums[i].values.Count <= 8)
                    _cachedEnums[i].type = new XType(typeof(byte));
                else if(_cachedEnums[i].values.Count <= 16)
                    _cachedEnums[i].type = new XType(typeof(ushort));
                else
                    _cachedEnums[i].type = new XType(typeof(uint));
            }
        }

        private void EnsureEvents()
        {
            if(_cachedEvents != null)
                return;

            var events = new List<Event>();
            var delegates = new Dictionary<string, EventDelegate>();
            foreach (var info in _policy.SchemaType.GetEvents())
            {
                var evt = new Event(info.Name, info.EventHandlerType, GetEventArguments(info));
                if (info.GetCustomAttribute<TeleportAttribute>() != null)
                    evt.isTeleport = true;
                events.Add(evt);
                
                if(!evt.handlerType.type.StartsWith("Action"))
                {
                    if (delegates.TryGetValue(evt.handlerType, out var evtDelegate))
                    {
                        if (!evtDelegate.args.SequenceEqual(evt.args))
                            throw new SchemaParsingException($"delegate for event {evt.name} has same name but different args with some other event");
                    }
                    else
                    {
                        delegates[evt.handlerType] = new EventDelegate(evt.handlerType, evt.args);
                    }
                }
            }

            _cachedEvents = events.ToArray();
            _cachedDelegates = delegates.Values.ToArray();
            
            Argument[] GetEventArguments(EventInfo info)
            {
                return info.EventHandlerType
                    .GetMethod("Invoke")
                    ?.GetParameters()
                    .Select(parameterInfo => new Argument(parameterInfo.ParameterType, parameterInfo.Name)).ToArray();
            }
        }

        private void EnsureNamespaces()
        {
            if(_cachedNamespaces != null)
                return;
            
            EnsureEvents();
            EnsureProperties();
            EnsureCommands();

            var namespaces = new HashSet<string>();
            
            namespaces.AddRange(_cachedProperties.SelectMany(property => property.type.GetNamespaces()));
            namespaces.AddRange(_cachedEvents.Select(e => e.handlerType.ns));
            namespaces.AddRange(_cachedEvents.SelectMany(e => e.args.Select(a => a.type.ns)));
            namespaces.AddRange(_cachedDelegates.SelectMany(d => d.args.Select(a => a.type.ns)));
            namespaces.AddRange(_cachedCommands.SelectMany(c => c.args.Select(a => a.type.ns)));

            namespaces.Remove(_policy.SchemaType.Namespace);
            namespaces.Remove(null);
            
            _cachedNamespaces = namespaces.ToArray();
        }

        public struct Policy
        {
            public readonly Type SchemaType;
            public string SchemaAssemblyName => SchemaType.Assembly.FullName;
            public string SchemaTypeName => SchemaType.FullName;

            public Policy(Type schemaType)
            {
                SchemaType = schemaType;
            }

            public Policy(string assemblyName, string schemaTypeName)
            {
                SchemaType = Assembly.Load(assemblyName).GetType(schemaTypeName);
            }
        }

        public class XType
        {
            public readonly string type;
            public readonly string underlyingType;
            public readonly string ns;

            public readonly bool isDictionary;
            public readonly XType dictionaryKeyType;
            public readonly XType dictionaryValueType;

            public readonly bool isArray;
            public readonly XType arrayElementType;
            
            public bool HasUnderlyingType => underlyingType != null;

            public IEnumerable<string> GetNamespaces()
            {
                yield return ns;
                if (isDictionary)
                {
                    yield return dictionaryKeyType.ns;
                    yield return dictionaryValueType.ns;
                    yield return "System.Linq";
                    yield return "Project.Codegen.Data";
                }
            }

            public XType(Type type, bool isSimple = false)
            {
                var niceName = type.GetNiceName();
                if (isSimple)
                {
                    niceName = niceName.Substring(niceName.LastIndexOf('.') + 1);
                }
                this.type = niceName;
                
                this.ns = type.Namespace;
                isDictionary = false;
                dictionaryKeyType = null;
                dictionaryValueType = null;
                isArray = false;
                arrayElementType = null;
                underlyingType = null;
                
                if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Dictionary<,>))
                {
                    isDictionary = true;
                    dictionaryKeyType = new XType(type.GetGenericArguments()[0]);
                    dictionaryValueType = new XType(type.GetGenericArguments()[1]);
                }
                else if (type.IsArray)
                {
                    isArray = true;
                    arrayElementType = new XType(type.GetElementType());
                }
                else if (type.IsEnum)
                {
                    underlyingType = Enum.GetUnderlyingType(type).GetNiceName();
                }
            }
            
            public static implicit operator string(XType t) => t.type;

            public override string ToString()
            {
                return type;
            }

            public bool Equals(XType other)
            {
                return type == other.type;
            }

            public override bool Equals(object obj)
            {
                return obj is XType other && Equals(other);
            }

            public override int GetHashCode()
            {
                return (type != null ? type.GetHashCode() : 0);
            }
        }

        public struct Argument
        {
            public readonly XType type;
            public readonly string name;

            public Argument(Type type, string name)
            {
                this.type = new XType(type);
                this.name = name;
            }

            public bool Equals(Argument other)
            {
                return type.Equals(other.type) && name == other.name;
            }

            public override bool Equals(object obj)
            {
                return obj is Argument other && Equals(other);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    return (type.GetHashCode()  * 397) ^ (name != null ? name.GetHashCode() : 0);
                }
            }
        }

        public struct Event
        {
            public readonly string name;
            public readonly XType handlerType;
            public readonly Argument[] args;
            public bool isTeleport;

            public Event(string name, Type handlerType, Argument[] args)
            {
                this.name = name;
                this.handlerType = new XType(handlerType, isSimple: true);
                this.args = args;
                this.isTeleport = false;
            }
        }

        public struct EventDelegate
        {
            public readonly string name;
            public readonly Argument[] args;

            public EventDelegate(string name, Argument[] args)
            {
                this.name = name;
                this.args = args;
            }
        }

        public struct Property
        {
            public readonly string name;
            public readonly XType type;
            public object defaultValue;
            public PackingEnum? packingEnum;
            public bool IsPacked => packingEnum.HasValue;

            public Property(string name, Type type)
            {
                this.name = name;
                this.type = new XType(type);
                this.packingEnum = null;
                this.defaultValue = null;
            }
        }
        
        public struct PackingEnum
        {
            public XType type;
            public readonly string name;
            public List<string> values;

            public PackingEnum(string name)
            {
                this.type = new XType(typeof(uint));
                this.name = name;
                this.values = new List<string>();
            }
        }

        public struct Command
        {
            public readonly string name;
            public Argument[] args;

            public Command(string name, Argument[] args)
            {
                this.name = name;
                this.args = args;
            }
        }
    }
}