using System;
using System.Linq;
using System.Collections.Generic;
using Sirenix.OdinInspector;

public class EventsGroup : SerializedMonoBehaviour
{
    public List<SpecificEvent<Enum>> Events = new();

    public bool InvokeSpecificEvents(Enum value)
    {
        var events = Events.Where(x => x.Value == value)?.ToList();
        events?.ForEach(x => x.Event.Invoke());
        return events?.Any() ?? false;
    }
}
