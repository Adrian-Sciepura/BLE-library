using CppBLE.Core;
using CppBLE.DataTypes.CyclingPowerService;

namespace TestLibrary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var program = new TestProgram();
            program.Start();
        }
    }

    internal class TestProgram
    {
        private BLE_Manager manager;

        private bool running = true;
        private int menuStage = 0;
        private BLE_Device selectedDevice;
        private BLE_Service selectedService;
        private BLE_Characteristic selectedCharacteristic;

        private delegate void StringFormatFunction(string text);
        private static int _menuWidth = 110;
        private static int _menuWidthHalf = _menuWidth / 2;
        private static int _offset = 15;
        private static string _separator = new string('-', _menuWidth);

        public TestProgram()
        {
            manager = new BLE_Manager();
        }

        public void Start()
        {
            manager.Setup();
            manager.DeviceFound += OnDeviceFound;

            manager.StartSearching();
            DrawCenteredMenu("CppBLE DEMO", true, "=> ", PrintCentered, "", "Press any key to stop searching...");
            Console.ReadKey();
            manager.StopSearching();

            while (running)
            {
                Console.Clear();
                DrawMenu();
                HandleInput();
            }

            manager.Cleanup();
        }

        private void OnDeviceFound(BLE_Device device)
        {
            PrintCenteredToLeft($"=> [INFO] Device Found {device.Name}");
        }

        private void DrawMenu()
        { 
            switch(menuStage)
            {
                case 0:
                    DrawCenteredMenu("Main Menu", false, string.Empty, PrintCenteredToLeft, "", "View available devices", "Select Device", "Get device service info", "Exit");
                    break;
                case 1:
                    var devices = manager.FoundDevices.Select(x => x.Name).ToArray();
                    DrawCenteredMenu("Available Devices", false, string.Empty, PrintCenteredToLeft, "Enter any value to continue", devices);
                    break;
                case 2:
                    var devices2 = manager.FoundDevices.Select(x => x.Name).ToArray();
                    DrawCenteredMenu("Select Device", false, string.Empty, PrintCenteredToLeft, "Enter device number or press ENTER to return", devices2);
                    break;
                case 3:
                    var devices3 = manager.FoundDevices.Select(x => x.Name).ToArray();
                    DrawCenteredMenu("Get Device Service Info", false, string.Empty, PrintCenteredToLeft, "Enter device number or press ENTER to return", devices3);
                    break;
                case 4:
                    List<string> args = new List<string>();
                    int i = 1;
                    foreach(var serv in selectedDevice.Services)
                    {
                        args.Add($"{i}. ========= Service - Name: {serv.Name} - UUID: {serv.UUID} =========");
                        foreach (var ch in serv.Characteristics)
                            args.Add($"\tCharacteristic - Name: {ch.Name} - UUID: {ch.UUID}");
                        i++;
                    }

                    _offset = 30;
                    DrawCenteredMenu("Select Service", true, string.Empty, PrintCenteredToLeft, "Enter service number or press ENTER to return", args.ToArray());
                    _offset = 15;
                    break;
                case 5:
                    var characteristics = selectedService.Characteristics.Select(x => $"Characteristic - Name: {x.Name} - UUID: {x.UUID} - OPT: {x.IsReadable} {x.IsWritable} {x.IsNotifiable}").ToArray();
                    _offset = 0;
                    DrawCenteredMenu("Select Characteristic", false, string.Empty, PrintCenteredToLeft, "Enter characteristic number or press ENTER to return", characteristics);
                    _offset = 15;
                    break;
                case 6:
                    DrawCenteredMenu("Characteristic Info", true, "=> ", PrintCenteredToLeft, "1 - READ, 2 - WRITE, 3 - NOTIFY, 4 - INDICATE or press ENTER to return", $"Name: {selectedCharacteristic.Name}" ,$"UUID: {selectedCharacteristic.UUID}", $"IsReadable: {selectedCharacteristic.IsReadable}", $"IsWritable: {selectedCharacteristic.IsWritable}", $"IsWritableWithoutResponse: {selectedCharacteristic.IsWritableWithoutResponse}", $"IsNotifiable: {selectedCharacteristic.IsNotifiable}", $"IsIndicatable: {selectedCharacteristic.IsIndicatable}");
                    break;
            }
        }

        private void DrawCenteredMenu(string header, bool customIndent, string indent, StringFormatFunction func, string footer, params string[] options)
        {
            Console.WriteLine(_separator);
            PrintCentered(header);
            Console.WriteLine(_separator);

            if(!customIndent)
            {
                for (int i = 0; i < options.Length; i++)
                {
                    var str = $"{i+1}. {options[i]}";
                    func(str);
                }
            }
            else
            {
                for (int i = 0; i < options.Length; i++)
                {
                    var str = $"{indent}{options[i]}";
                    func(str);
                }
            }

            Console.WriteLine(_separator);

            if(footer == string.Empty)
                return;

            PrintCentered(footer);
            Console.WriteLine(_separator);
        }

        private void PrintCentered(string text)
        {
            Console.WriteLine(String.Format("{0, " + (_menuWidthHalf + (text.Length / 2)).ToString() + "}", text));
        }

        private void PrintCenteredToLeft(string text)
        {
            Console.WriteLine($"{new string(' ', _menuWidthHalf-_offset)}{text}");
        }

        private void HandleInput()
        {
            int choice = -1;
            var input = Console.ReadLine();

            try
            {
                choice = int.Parse(input);
            }
            catch
            {
                choice = -1;
            }


            switch(menuStage)
            {
                // MAIN MENU
                case 0:
                    switch(choice)
                    {
                        case 1:
                            menuStage = 1;
                            break;

                        case 2:
                            menuStage = 2;
                            break;

                        case 3:
                            menuStage = 3;
                            break;

                        case 4:
                            running = false;
                            break;
                    }
                    break;
                // AVAILABLE DEVICES
                case 1:
                    menuStage = 0;
                    break;
                // DEVICE SELECT
                case 2:
                    if(choice == -1)
                    {
                        menuStage = 0;
                    }
                    else if(choice <= manager.FoundDevices.Count)
                    {
                        selectedDevice = manager.FoundDevices[choice-1];
                        menuStage = 4;
                    }
                    break;
                // GET DEVICE SERVICE INFO
                case 3:
                    if(choice == -1)
                    {
                        menuStage = 0;
                    }
                    else if(choice <= manager.FoundDevices.Count)
                    {
                        selectedDevice = manager.FoundDevices[choice-1];
                        selectedDevice.GetServiceInfo();
                        menuStage = 0;
                    }
                    break;
                // SERVICE SELECT
                case 4:
                    if(choice == -1)
                    {
                        menuStage = 2;
                    }
                    else if(choice <= selectedDevice.Services.Length)
                    {
                        selectedService = selectedDevice.Services[choice-1];
                        menuStage = 5;
                    }
                    break;
                // CHARACTERISTIC SELECT
                case 5:
                    if(choice == -1)
                    {
                        menuStage = 4;
                    }
                    else if(choice <= selectedService.Characteristics.Length)
                    {
                        selectedCharacteristic = selectedService.Characteristics[choice-1];
                        menuStage = 6;
                    }
                    break;
                // CHARACTERISTIC ACTIONS
                case 6:
                    if(choice == -1)
                    {
                        menuStage = 5;
                        break;
                    }
                    
                    if(choice == 1 && selectedCharacteristic.IsReadable)
                    {
                        var readResult = selectedCharacteristic.Read();
                        Console.WriteLine($"[ACTION] Read result: {readResult.DataHex}");
                        Console.WriteLine("[INFO] Press any key to continue...");
                        Console.ReadKey();
                    }
                    else if(choice == 2 && selectedCharacteristic.IsWritable)
                    {
                        Console.Write("[INFO] Enter value in hex: ");
                        string hexValue = Console.ReadLine();

                        if (hexValue.Length % 2 != 0)
                            return;

                        byte[] data = new byte[hexValue.Length / 2];
                        for(int i = 0; i < data.Length; i++)
                            data[i] = Convert.ToByte(hexValue.Substring(i * 2, 2), 16);

                        selectedCharacteristic.Buffer.WriteArrayToBuffer(data, 0);

                        Console.WriteLine("[INFO] Data send to service characteristic with status: " + (selectedCharacteristic.WriteWithResponse(data.Length) ? "SUCCESS" : "FAILED"));
                        Console.WriteLine(selectedCharacteristic.IsIndicatable ? "[INFO] Waiting for response" : "[INFO] Press any key to continue");
                        Console.ReadKey();
                    }
                    else if(choice == 3 && selectedCharacteristic.IsNotifiable)
                    {
                        selectedCharacteristic.BufferUpdate += OnCharacteristicBufferValueChanged;
                        selectedCharacteristic.Notify(true);
                        Console.WriteLine("[INFO] Notification enabled. Press any key to stop...");
                        Console.ReadKey();
                        selectedCharacteristic.Notify(false);
                        selectedCharacteristic.BufferUpdate -= OnCharacteristicBufferValueChanged;
                    }
                    else if(choice == 4 && selectedCharacteristic.IsIndicatable)
                    {
                        if(selectedCharacteristic.IsIndicating)
                        {
                            Console.WriteLine("[INFO] Indication already enabled => Turning off");
                            selectedCharacteristic.Indicate(false);
                            selectedCharacteristic.BufferUpdate -= OnCharacteristicBufferValueChanged;
                            Console.WriteLine("[INFO] Indication disabled");
                        }
                        else
                        {
                            Console.WriteLine("[INFO] Enabling indication");
                            selectedCharacteristic.BufferUpdate += OnCharacteristicBufferValueChanged;
                            selectedCharacteristic.Indicate(true);
                            Console.WriteLine("[INFO] Indication enabled");
                        }
                        Console.WriteLine("[INFO] Press any key to continue...");
                        Console.ReadKey();
                    }
                    break;
            }
        }

        private void OnCharacteristicBufferValueChanged(BLE_Characteristic sender, BLE_DataBuffer buffer)
        {
            Console.Write($"\r[ACTION] Received new buffer from device: {buffer.DataHex}");
        }
    }
}
