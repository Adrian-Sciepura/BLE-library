#include "pch.h"
#include "InternalTypes.h"

BLE_Characteristic_INT::~BLE_Characteristic_INT()
{
	Characteristic = nullptr;
}

BLE_Service_INT::~BLE_Service_INT()
{
	Service = nullptr;
}

BLE_Device_INT::~BLE_Device_INT()
{
	if (Device != nullptr)
		Device.Close();

	Device = nullptr;
}

winrt::Windows::Foundation::IAsyncAction BLE_ServicePair_INT::InitCharacteristics(winrt::Windows::Devices::Bluetooth::GenericAttributeProfile::GattDeviceService service)
{
	LOG_MESSAGE("----> Initializing service characteristics");
	auto gatt = co_await service.GetCharacteristicsAsync();
	auto gattCharacteristics = gatt.Characteristics();
	auto numberOfCharacteristics = gattCharacteristics.Size();

	this->characteristics.ResizeAndDestroyPrevious(numberOfCharacteristics);
	service_exp.Characteristics.ResizeAndDestroyPrevious(numberOfCharacteristics);
	service_int.Characteristics.ResizeAndDestroyPrevious(numberOfCharacteristics);

	int i = 0;
	for(auto&& characteristic : gattCharacteristics)
	{
		auto pairCharacteristic = &characteristics.data[i];

		// Get GATT Characteristic pointers
		auto expCharacteristic = &pairCharacteristic->characteristic_exp;
		auto intCharacteristic = &pairCharacteristic->characteristic_int;

		// Assign pointers to internal and exported characteristic objects
		service_exp.Characteristics.data[i] = expCharacteristic;
		service_int.Characteristics.data[i] = intCharacteristic;

		// Assign specific characteristic values
		expCharacteristic->Service = &service_exp;
		expCharacteristic->Device = service_exp.Device;
		expCharacteristic->UUID.SetData(characteristic.Uuid());

		auto characteristicProperties = characteristic.CharacteristicProperties();
		auto readFlag = winrt::Windows::Devices::Bluetooth::GenericAttributeProfile::GattCharacteristicProperties::Read;

		auto writeFlag = winrt::Windows::Devices::Bluetooth::GenericAttributeProfile::GattCharacteristicProperties::Write;
		auto writeNoResponseFlag = winrt::Windows::Devices::Bluetooth::GenericAttributeProfile::GattCharacteristicProperties::WriteWithoutResponse;
		
		auto notifyFlag = winrt::Windows::Devices::Bluetooth::GenericAttributeProfile::GattCharacteristicProperties::Notify;
		auto indicateFlag = winrt::Windows::Devices::Bluetooth::GenericAttributeProfile::GattCharacteristicProperties::Indicate;

		expCharacteristic->IsReadable = (characteristicProperties & readFlag) == readFlag ? 1 : 0;
		expCharacteristic->IsWritable = (characteristicProperties & writeFlag) == writeFlag ? 1 : 0;
		expCharacteristic->IsWriteableWithoutResponse = (characteristicProperties & writeNoResponseFlag) == writeNoResponseFlag ? 1 : 0;
		expCharacteristic->IsNotifiable = (characteristicProperties & notifyFlag) == notifyFlag ? 1 : 0;
		expCharacteristic->IsIndicatable = (characteristicProperties & indicateFlag) == indicateFlag ? 1 : 0;
		expCharacteristic->IsNotifying = 0;
		expCharacteristic->IsIndicating = 0;

		intCharacteristic->Characteristic = characteristic;

		LOG_MESSAGE("--> Found characteristic: ", DebugLogger::hexBuffer { .data = expCharacteristic->UUID.value, .length = 16 } );
		
		// Setup notification event handler
		if (expCharacteristic->IsNotifiable || expCharacteristic->IsIndicatable)
			intCharacteristic->Characteristic.ValueChanged(
				[pairCharacteristic](
					winrt::Windows::Devices::Bluetooth::GenericAttributeProfile::GattCharacteristic sender,
					winrt::Windows::Devices::Bluetooth::GenericAttributeProfile::GattValueChangedEventArgs args) -> void
				{
					auto notificationResult = args.CharacteristicValue();
					auto notificationData = notificationResult.data();
					auto notificationDataLength = notificationResult.Length();

					if(notificationDataLength > BLE_DATA_BUFFER_SIZE)
						notificationDataLength = BLE_DATA_BUFFER_SIZE;

					auto dataBuffer = &pairCharacteristic->characteristic_exp.DataBuffer;
					dataBuffer->length = notificationDataLength;
					memcpy(&dataBuffer->data, notificationData, notificationDataLength);
				
					LOG_MESSAGE("Received new buffer from characteristic");
					LOG_MESSAGE("New buffer content: ", DebugLogger::hexBuffer{ .data = dataBuffer->data, .length = dataBuffer->length });
					LOG_MESSAGE("Invoking external callbacks ", "(number of registered callbacks: ", pairCharacteristic->characteristic_int.NotifyCallbacks.size(), ")");
					
					for (auto&& callback : pairCharacteristic->characteristic_int.NotifyCallbacks)
						callback(&pairCharacteristic->characteristic_exp);
				});

		i++;
	}
}


void BLE_DevicePair_INT::InitBase(winrt::Windows::Devices::Bluetooth::BluetoothLEDevice device)
{
	LOG_MESSAGE("Initializing device base info");
	device_exp.Address = device.BluetoothAddress();
	device_exp.Name.SetData(device.Name().c_str());
	device_exp.Status = BASIC_INFO;
	LOG_MESSAGE("Device name: ", device_exp.Name.GetWideString());

	device_int.Device = device;
}

winrt::Windows::Foundation::IAsyncAction BLE_DevicePair_INT::InitServices()
{
	if (device_exp.Status == EXTENDED_INFO || device_exp.Status == UNKNOWN)
		co_return;

	LOG_MESSAGE("--------> Initializing services of device: ", device_exp.Name.GetWideString());
	
	device_exp.Status = EXTENDED_INFO;

	auto gatt = co_await device_int.Device.GetGattServicesAsync();
	auto gattServices = gatt.Services();
	auto numberOfServices = gattServices.Size();
	
	this->services.ResizeAndDestroyPrevious(numberOfServices);
	device_exp.Services.ResizeAndDestroyPrevious(numberOfServices);
	device_int.Services.ResizeAndDestroyPrevious(numberOfServices);

	int i = 0;
	for (auto&& service : gattServices)
	{
		auto pairService = &services.data[i];

		// Get GATT Characteristics pointers
		auto expService = &pairService->service_exp;
		auto intService = &pairService->service_int;

		// Assign pointers to internal and exported service objects
		device_exp.Services.data[i] = expService;
		device_int.Services.data[i] = intService;

		// Assign specific service values
		expService->Device = &device_exp;
		expService->UUID.SetData(service.Uuid());
		intService->Service = service;
		
		LOG_MESSAGE("------> Found service: ", DebugLogger::hexBuffer { .data = expService->UUID.value, .length = 16} );

		// Init GATT Characteristics
		co_await pairService->InitCharacteristics(service);
		i++;
	}
}