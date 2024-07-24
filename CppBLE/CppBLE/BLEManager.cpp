#include "pch.h"
#include "BLEManager.h"

void BLEManager::StartSearching()
{
	m_Watcher.Start();
}

void BLEManager::StopSearching()
{
	m_Watcher.Stop();
}

void BLEManager::Cleanup()
{
	for (auto device : m_Devices)
		delete device;
}

void BLEManager::AddOnDeviceFoundCallback(OnDeviceFoundCallback callback)
{
	m_OnDeviceFoundCallback = callback;
}

void BLEManager::SetupWatcher()
{
	m_Watcher.ScanningMode(BluetoothLEScanningMode::Active);
	m_Watcher.Received({this, &BLEManager::WatcherReceivedEvent });
}

IAsyncAction BLEManager::GatherServices(BLE_Device* ext_device)
{
	auto int_device = GetInternalObject<BLE_Device_INTERNAL>(ext_device);

	if (int_device == nullptr)
		co_return;

	auto gattServicesResult = co_await int_device->Device.GetGattServicesAsync();
	auto gattServices = gattServicesResult.Services();
	int numberOfServices = gattServices.Size();

	int_device->Services = new BLE_Service_INTERNAL[numberOfServices];
	ext_device->Services = new BLE_Service[numberOfServices];
	int_device->NumberOfServices = numberOfServices;
	ext_device->NumberOfServices = numberOfServices;

	int i = 0;
	for(auto&& service : gattServices)
	{
		BLE_Service_INTERNAL* int_service = &int_device->Services[i];
		BLE_Service* ext_service = &ext_device->Services[i];

		int_service->Service = service;
		auto winrtServiceUUID = service.Uuid();
		winrt_UUID_to_BLE_Long_UUID(&winrtServiceUUID, &ext_service->UUID);

		auto gattCharacteristicsResult = co_await service.GetCharacteristicsAsync();
		auto gattCharacteristics = gattCharacteristicsResult.Characteristics();
		int numberOfCharacteristics = gattCharacteristics.Size();

		int_service->Characteristics = new BLE_Characteristic_INTERNAL[numberOfCharacteristics];
		ext_service->Characteristics = new BLE_Characteristic[numberOfCharacteristics];
		int_service->NumberOfCharacteristics = numberOfCharacteristics;
		ext_service->NumberOfCharacteristics = numberOfCharacteristics;

		int j = 0;
		for(auto&& characteristic : gattCharacteristics)
		{
			BLE_Characteristic_INTERNAL* int_characteristic = &int_service->Characteristics[j];
			BLE_Characteristic* ext_characteristic = &ext_service->Characteristics[j];

			int_characteristic->Characteristic = characteristic;
			auto winrtCharacteristicUUID = characteristic.Uuid();
			winrt_UUID_to_BLE_Long_UUID(&winrtCharacteristicUUID, &ext_characteristic->UUID);
			j++;
		}
		i++;
	}
}

IAsyncAction BLEManager::WatcherReceivedEvent(BluetoothLEAdvertisementWatcher sender, BluetoothLEAdvertisementReceivedEventArgs args)
{
	BluetoothLEDevice btDevice = co_await BluetoothLEDevice::FromBluetoothAddressAsync(args.BluetoothAddress());

	if (btDevice == nullptr)
		co_return;

	uint64_t adress = btDevice.BluetoothAddress();

	if (CheckIfDeviceExist(adress))
		co_return;

	BLE_Device_Pair* device = new BLE_Device_Pair();
	BLE_Device* ext_device = &device->external;
	ext_device->Address = adress;
	ext_device->Name.SetData(btDevice.Name().c_str());
	ext_device->Status = DISCONNECTED;

	BLE_Device_INTERNAL* int_device = &device->internal;
	int_device->Device = btDevice;


	m_Devices.push_back(device);
	m_ExternalToInternal.insert({ ext_device, {int_device, BLE_StructType::BLE_Device} });

	m_OnDeviceFoundCallback(ext_device);

}
