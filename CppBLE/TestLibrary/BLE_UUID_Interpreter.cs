using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YamlDotNet.Serialization;

namespace TestLibrary
{
    internal class BLE_UUID_Interpreter
    {
        public Dictionary<UInt16, string> decodeServiceUUID = new Dictionary<UInt16, string>();
        public Dictionary<UInt16, string> decodeCharacteristicUUID = new Dictionary<UInt16, string>();

        public BLE_UUID_Interpreter()
        {
            string pathToServiceUUID = "service_uuids.yaml";
            string pathToCharacteristicUUID = "characteristic_uuids.yaml";

            if(File.Exists(pathToServiceUUID) && File.Exists(pathToCharacteristicUUID))
            {
                var fileContent = File.ReadAllText(pathToServiceUUID);
                var deserializer = new DeserializerBuilder().Build();
                var yamlObject = deserializer.Deserialize<YAML_ROOT>(fileContent);

                foreach(var item in yamlObject.uuids)
                    decodeServiceUUID.Add((ushort)item.uuid, item.name);

                fileContent = File.ReadAllText(pathToCharacteristicUUID);
                yamlObject = deserializer.Deserialize<YAML_ROOT>(fileContent);

                foreach(var item in yamlObject.uuids)
                    decodeCharacteristicUUID.Add((ushort)item.uuid, item.name);
            }
        }


        public class YAML_ITEM
        {
            public int uuid { get; set; }
            public string name { get; set; }
            public string id { get; set; }
        }

        public class YAML_ROOT
        {
            public List<YAML_ITEM> uuids { get; set; }
        }

    }
}
