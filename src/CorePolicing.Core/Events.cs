using System;
using System.Collections.Generic;

namespace CorePolicing.Framework.Events
{
    public sealed class CoreEventBus
    {
        private readonly object _sync = new object();
        private readonly Dictionary<Type, List<Delegate>> _handlers = new Dictionary<Type, List<Delegate>>();

        public IDisposable Subscribe<TEvent>(Action<TEvent> handler)
        {
            if (handler == null)
            {
                throw new ArgumentNullException("handler");
            }

            lock (_sync)
            {
                Type type = typeof(TEvent);
                if (!_handlers.ContainsKey(type))
                {
                    _handlers[type] = new List<Delegate>();
                }

                _handlers[type].Add(handler);
            }

            return new Subscription(delegate { Unsubscribe(handler); });
        }

        public void Publish<TEvent>(TEvent item)
        {
            Delegate[] handlers;
            lock (_sync)
            {
                List<Delegate> registered;
                if (!_handlers.TryGetValue(typeof(TEvent), out registered))
                {
                    return;
                }

                handlers = registered.ToArray();
            }

            for (int i = 0; i < handlers.Length; i++)
            {
                ((Action<TEvent>)handlers[i])(item);
            }
        }

        private void Unsubscribe<TEvent>(Action<TEvent> handler)
        {
            lock (_sync)
            {
                List<Delegate> registered;
                if (_handlers.TryGetValue(typeof(TEvent), out registered))
                {
                    registered.Remove(handler);
                }
            }
        }

        private sealed class Subscription : IDisposable
        {
            private Action _dispose;

            public Subscription(Action dispose)
            {
                _dispose = dispose;
            }

            public void Dispose()
            {
                Action dispose = _dispose;
                _dispose = null;
                if (dispose != null)
                {
                    dispose();
                }
            }
        }
    }
}
