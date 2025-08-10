using Server.Model;
using System.Text.Json;

namespace Server.Service
{
    public class JsonHandler
    {
        public static bool IsFilteredValue(string value, FilterItem filter)
        {
            return filter.Operator switch
            {
                "equals" => value == filter.Value,
                "not_equals" => value != filter.Value,
                "contains" => value.Contains(filter.Value),
                "not_contains" => !value.Contains(filter.Value),
                _ => false,
            };
        }

        public static bool Filtered(IEnumerable<KeyValuePair<string, string>> items, List<FilterItem> filters)
        {            
            return filters.All(x =>  
                items.Any(y => y.Key == x.Field && IsFilteredValue(y.Value, x))
            );
        }
        public static bool JsonValid(string str, List<FilterItem> filters) 
        {            
            try
            {
                var jsonDocument = JsonDocument.Parse(str);
                var items = from x in jsonDocument.RootElement.EnumerateObject()
                            where x.Value.ValueKind == JsonValueKind.String
                            select new KeyValuePair<string, string>(x.Name, x.Value.ToString());

                return Filtered(items, filters);
                                
            }
            catch (Exception)
            {
                
            }

            return false;
        }
    }
}
