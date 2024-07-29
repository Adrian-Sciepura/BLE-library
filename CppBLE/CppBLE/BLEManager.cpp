#include "pch.h"
#include "BLEManager.h"

BLEManager::BLEManager() : m_OnDeviceFoundCallback{ nullptr }
{
}

void BLEManager::StartSearching()
{
	m_Watcher.Start();
}

void BLEManager::StopSearching()
{
	m_Watcher.Stop();
}

void BLEManager::Setup()
{
	SetupWatcher();
}

void BLEManager::Cleanup()
{
	for (auto device : m_Devices)
		delete device;
}

void BLEManager::AddOnDeviceFoundCallback(OnDeviceFoundCallback_EXP callback)
{
	m_OnDeviceFoundCallback = callback;
}

void BLEManager::GatherServiceInfo(BLE_Device_EXP* exp_device)
{
	if(exp_device->Status == UNKNOWN || exp_device->Status == EXTENDED_INFO)
		return;

	BLE_DevicePair_INT* pair = EXPORTED_DEVICE_TO_PAIR(exp_device);
	GatherServices(pair).get();
	exp_device->Status = EXTENDED_INFO;
}

void BLEManager::DisposeDevice(BLE_Device_EXP* exp_device)
{
	m_ExternalToInternal.erase(exp_device);
	delete EXPORTED_DEVICE_TO_PAIR(exp_device);
}

void BLEManager::SetupWatcher()
{
	m_Watcher.ScanningMode(BluetoothLEScanningMode::Active);
	m_Watcher.Received({this, &BLEManager::WatcherReceivedEvent });
}

IAsyncAction BLEManager::GatherServices(BLE_DevicePair_INT* device)
{
	auto int_device = &device->internal;
	auto exp_device = &device->exported;

	auto gattServicesResult = co_await int_device->Device.GetGattServicesAsync();
	auto gattServices = gattServicesResult.Services();
	int numberOfServices = gattServices.Size();

	int_device->Services = new BLE_Service_INT[numberOfServices];
	exp_device->Services = new BLE_Service_EXP[numberOfServices];
	int_device->NumberOfServices = numberOfServices;
	exp_device->NumberOfServices = numberOfServices;

	int i = 0;
	for(auto&& service : gattServices)
	{
		BLE_Service_INT* int_service = &int_device->Services[i];
		BLE_Service_EXP* exp_service = &exp_device->Services[i];

		int_service->Service = service;
		auto winrtServiceUUID = service.Uuid();
		exp_service->UUID.SetData(&winrtServiceUUID);

		auto gattCharacteristicsResult = co_await service.GetCharacteristicsAsync();
		auto gattCharacteristics = gattCharacteristicsResult.Characteristics();
		int numberOfCharacteristics = gattCharacteristics.Size();

		int_service->Characteristics = new BLE_Characteristic_INT[numberOfCharacteristics];
		exp_service->Characteristics = new BLE_Characteristic_EXP[numberOfCharacteristics];
		int_service->NumberOfCharacteristics = numberOfCharacteristics;
		exp_service->NumberOfCharacteristics = numberOfCharacteristics;
		m_ExternalToInternal.insert({ exp_service, {int_service, BLE_StructType_INT::BLE_Service} });

		int j = 0;
		for(auto&& characteristic : gattCharacteristics)
		{
			BLE_Characteristic_INT* int_characteristic = &int_service->Characteristics[j];
			BLE_Characteristic_EXP* ext_characteristic = &exp_service->Characteristics[j];

			int_characteristic->Characteristic = characteristic;
			auto winrtCharacteristicUUID = characteristic.Uuid();
			ext_characteristic->UUID.SetData(&winrtCharacteristicUUID);
			m_ExternalToInternal.insert({ ext_characteristic, {int_characteristic, BLE_StructType_INT::BLE_Characteristic} });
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

	BLE_DevicePair_INT* device = new BLE_DevicePair_INT();
	BLE_Device_EXP* ext_device = &device->exported;
	ext_device->Address = adress;
	ext_device->Name.SetData(btDevice.Name().c_str());
	ext_device->Status = BASIC_INFO;

	BLE_Device_INT* int_device = &device->internal;
	int_device->Device = btDevice;


	m_Devices.push_back(device);
	m_ExternalToInternal.insert({ ext_device, {int_device, BLE_StructType_INT::BLE_Device} });

	m_OnDeviceFoundCallback(ext_device);
}

bool BLEManager::CheckIfDeviceExist(BLE_DeviceAddress_EXP address)
{
	auto it = std::find_if(m_Devices.begin(), m_Devices.end(), [address](BLE_DevicePair_INT* int_device) {
		return int_device->exported.Address == address;
		});

	return it != m_Devices.end();
}