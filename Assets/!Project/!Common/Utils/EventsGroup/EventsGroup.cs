using System;
using System.Linq;
using System.Collections.Generic;

[Serializable]
public class EventsGroup
{
    public List<SpecificEvent<Enum>> Events = new();

    public bool InvokeSpecificEvents(Enum value)
    {
        var events = Events.Where(x => x.Value == value)?.ToList();
        events?.ForEach(x => x.Event.Invoke());
        return events?.Any() ?? false;
    }
}
