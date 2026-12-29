using System;
using System.Collections.Generic;

namespace RaftarRush.Core
{
    /// <summary>
    /// Lightweight dependency registry so gameplay systems communicate through narrow
    /// interfaces without a monolithic GameManager.
    /// </summary>
    public sealed class ServiceRegistry
    {
        private readonly Dictionary<Type, object> _services = new Dictionary<Type, object>();

        public void Register<TInterface>(TInterface instance) where TInterface : class
        {
            if (instance == null)
            {
                throw new ArgumentNullException(nameof(instance));
            }

            _services[typeof(TInterface)] = instance;
        }

        public TInterface Resolve<TInterface>() where TInterface : class
        {
            if (_services.TryGetValue(typeof(TInterface), out var instance))
            {
                return (TInterface)instance;
            }

            throw new InvalidOperationException($"Service not registered: {typeof(TInterface).Name}");
        }

        public bool TryResolve<TInterface>(out TInterface instance) where TInterface : class
        {
            if (_services.TryGetValue(typeof(TInterface), out var raw))
            {
                instance = (TInterface)raw;
                return true;
            }

            instance = null;
            return false;
        }

        public void Clear()
        {
            _services.Clear();
        }
    }
}
