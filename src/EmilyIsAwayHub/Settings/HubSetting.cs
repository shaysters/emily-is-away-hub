namespace EmilyIsAwayHub
{
    // One mod setting: a name and a list of values to step through.
    public class HubSetting
    {
        public readonly string Key;
        public readonly string Name;
        public readonly string[] Values;
        public int Index;

        public HubSetting(string key, string name, int start, params string[] values)
        {
            Key = key; Name = name; Index = start; Values = values;
        }

        public bool On { get { return Index == 1; } }   // for on/off settings ("off", "on")
        public string Value { get { return Values[Index]; } }
        public void Step(int by) { Index = (Index + by + Values.Length) % Values.Length; }
    }
}
