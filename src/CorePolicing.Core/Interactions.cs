using System;
using System.Collections.Generic;

namespace CorePolicing.Framework.Interactions
{
    public sealed class InteractionRegistry
    {
        private readonly object _sync = new object();
        private readonly List<InteractionCommand> _commands = new List<InteractionCommand>();

        public void Register(InteractionCommand command)
        {
            if (command == null)
            {
                throw new ArgumentNullException("command");
            }

            lock (_sync)
            {
                _commands.Add(command);
            }
        }

        public IList<InteractionCommand> Query(string context, string search)
        {
            List<InteractionCommand> matches = new List<InteractionCommand>();
            string query = search == null ? string.Empty : search.Trim();

            lock (_sync)
            {
                for (int i = 0; i < _commands.Count; i++)
                {
                    InteractionCommand command = _commands[i];
                    if (command.SupportsContext(context) && command.Matches(query))
                    {
                        matches.Add(command);
                    }
                }
            }

            matches.Sort(delegate(InteractionCommand left, InteractionCommand right)
            {
                return right.Priority.CompareTo(left.Priority);
            });

            return matches.AsReadOnly();
        }
    }

    public sealed class InteractionCommand
    {
        public string Id;
        public string DisplayName;
        public string Category;
        public int Priority;
        public string[] Contexts;
        public Action Execute;

        public InteractionCommand(string id, string displayName, string category, int priority, string[] contexts, Action execute)
        {
            Id = id;
            DisplayName = displayName;
            Category = category;
            Priority = priority;
            Contexts = contexts;
            Execute = execute;
        }

        public bool SupportsContext(string context)
        {
            if (Contexts == null || Contexts.Length == 0)
            {
                return true;
            }

            for (int i = 0; i < Contexts.Length; i++)
            {
                if (StringComparer.OrdinalIgnoreCase.Equals(Contexts[i], context))
                {
                    return true;
                }
            }

            return false;
        }

        public bool Matches(string search)
        {
            if (string.IsNullOrEmpty(search))
            {
                return true;
            }

            return DisplayName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                   Category.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                   Id.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public void Invoke()
        {
            if (Execute != null)
            {
                Execute();
            }
        }
    }
}
