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

	m_Devices.clear();
}


void BLEManager::AddOnDeviceFoundCallback(OnDeviceFoundCallback_EXP callback)
{
	m_OnDeviceFoundCallback = callback;
}


void BLEManager::GatherServiceInfo(BLE_Device_EXP* device_exp)
{
	EXP_DEVICE_TO_DEVICE_PAIR(device_exp)->InitServices().get();
}


void BLEManager::DisposeDevice(BLE_Device_EXP* device_exp)
{
	auto pair = EXP_DEVICE_TO_DEVICE_PAIR(device_exp);
	auto it = std::find(m_Devices.begin(), m_Devices.end(), pair);
	
	if(it != m_Devices.end())
		m_Devices.erase(it);

	delete pair;
}


void BLEManager::CharacteristicRead(BLE_Characteristic_EXP* characteristic_exp)
{
	auto characteristic_int = &EXP_CHARACTERISTIC_TO_CHARACTERISTIC_PAIR(characteristic_exp)->characteristic_int;	
	auto readResult = characteristic_int->Characteristic.ReadValueAsync().get();
	
	auto dataValue = readResult.Value();
	uint8_t* data = dataValue.data();
	auto size = dataValue.Length();
	
	if (size > BLE_DATA_BUFFER_SIZE)
		size = BLE_DATA_BUFFER_SIZE;

	characteristic_exp->DataBuffer.length = size;
	memcpy(&characteristic_exp->DataBuffer.data, data, static_cast<int>(size));
}

BLE_OneByteBool_EXP BLEManager::CharacteristicWrite(BLE_Characteristic_EXP* characteristic_exp, uint32_t newBufferSize, bool writeWithResponse)
{
	auto characteristic_int = &EXP_CHARACTERISTIC_TO_CHARACTERISTIC_PAIR(characteristic_exp)->characteristic_int;
	
	auto newSize = newBufferSize;
	
	if (newSize > BLE_DATA_BUFFER_SIZE)
	{
		newSize = BLE_DATA_BUFFER_SIZE;
		LOG_WARNING("Data buffer size is too big, truncating to: ", newSize);
	}

	characteristic_exp->DataBuffer.length = newBufferSize;
	auto data = characteristic_exp->DataBuffer.data;
	auto size = characteristic_exp->DataBuffer.length;
	auto writeType = writeWithResponse ? GenericAttributeProfile::GattWriteOption::WriteWithResponse : GenericAttributeProfile::GattWriteOption::WriteWithoutResponse;

	auto writer = Windows::Storage::Streams::DataWriter();
	writer.WriteBytes(array_view<uint8_t>(characteristic_exp->DataBuffer.data, size));
	auto writeStatus = characteristic_int->Characteristic.WriteValueWithResultAsync(writer.DetachBuffer(), writeType).get();
	return writeStatus.Status() == GenericAttributeProfile::GattCommunicationStatus::Success ? 1 : 0;
}


void BLEManager::CharacteristicNotify(BLE_Characteristic_EXP* characteristic_exp, BLE_OneByteBool_EXP state)
{
	if (characteristic_exp->IsNotifiable == 0 ||
		(characteristic_exp->IsNotifying && state == 1) ||
		(!characteristic_exp->IsNotifying && state == 0))
		return;

	LOG_MESSAGE("Switching notification status to: ", state == 0 ? "false" : "true");
	auto characteristic_int = &EXP_CHARACTERISTIC_TO_CHARACTERISTIC_PAIR(characteristic_exp)->characteristic_int;
	auto type = state == 0 ? GenericAttributeProfile::GattClientCharacteristicConfigurationDescriptorValue::None : GenericAttributeProfile::GattClientCharacteristicConfigurationDescriptorValue::Notify;

	if (auto gattCommunicationStatus = characteristic_int->Characteristic.WriteClientCharacteristicConfigurationDescriptorAsync(type).get();
		gattCommunicationStatus == GenericAttributeProfile::GattCommunicationStatus::Success)
	{
		characteristic_exp->IsNotifying = !characteristic_exp->IsNotifying;
		LOG_MESSAGE("Successfully changed status");
	}
	else
	{
		LOG_ERROR("Failed to change status");
	}

}

void BLEManager::CharacteristicIndicate(BLE_Characteristic_EXP* characteristic_exp, BLE_OneByteBool_EXP state)
{
	if(characteristic_exp->IsIndicatable == 0 ||
		(characteristic_exp->IsIndicating && state == 1) ||
		(!characteristic_exp->IsIndicating && state == 0))
		return;

	LOG_MESSAGE("Switching indicate status to: ", state == 0 ? "false" : "true");
	auto characteristic_int = &EXP_CHARACTERISTIC_TO_CHARACTERISTIC_PAIR(characteristic_exp)->characteristic_int;
	auto type = state == 0 ? GenericAttributeProfile::GattClientCharacteristicConfigurationDescriptorValue::None : GenericAttributeProfile::GattClientCharacteristicConfigurationDescriptorValue::Indicate;

	if (auto gattCommunicationStatus = characteristic_int->Characteristic.WriteClientCharacteristicConfigurationDescriptorAsync(type).get();
		gattCommunicationStatus == GenericAttributeProfile::GattCommunicationStatus::Success)
	{
		characteristic_exp->IsIndicating = !characteristic_exp->IsIndicating;
		LOG_MESSAGE("Successfully changed status");
	}
	else
	{
		LOG_ERROR("Failed to change status");
	}
}


void BLEManager::CharacteristicSubscribe(BLE_Characteristic_EXP * characteristic_exp, OnCharacteristicNotify_EXP callback)
{
	auto characteristic_int = &EXP_CHARACTERISTIC_TO_CHARACTERISTIC_PAIR(characteristic_exp)->characteristic_int;
	auto notifyCallbacks = &characteristic_int->NotifyCallbacks;

	if (ranges::find(*notifyCallbacks, callback) != notifyCallbacks->end())
	{
		LOG_ERROR("Callback already exists");
		return;
	}

	LOG_MESSAGE("Adding new callback");
	notifyCallbacks->push_back(callback);
}


void BLEManager::CharacteristicUnsubscribe(BLE_Characteristic_EXP* characteristic_exp, OnCharacteristicNotify_EXP callback)
{
	auto characteristic_int = &EXP_CHARACTERISTIC_TO_CHARACTERISTIC_PAIR(characteristic_exp)->characteristic_int;
	auto notifyCallbacks = &characteristic_int->NotifyCallbacks;

	if (auto it = ranges::find(*notifyCallbacks, callback); it != notifyCallbacks->end())
	{
		notifyCallbacks->erase(it);
		LOG_MESSAGE("Callback removed");
	}

	LOG_ERROR("Callback not found");
}


void BLEManager::CharacteristicUnsubscribeAll(BLE_Characteristic_EXP* characteristic_exp)
{
	auto characteristic_int = &EXP_CHARACTERISTIC_TO_CHARACTERISTIC_PAIR(characteristic_exp)->characteristic_int;
	auto notifyCallbacks = &characteristic_int->NotifyCallbacks;

	notifyCallbacks->clear();
	LOG_MESSAGE("All callbacks removed");
}


void BLEManager::SetupWatcher()
{
	m_Watcher.ScanningMode(BluetoothLEScanningMode::Active);
	m_Watcher.Received({this, &BLEManager::WatcherReceivedEvent });
}


IAsyncAction BLEManager::WatcherReceivedEvent(BluetoothLEAdvertisementWatcher sender, BluetoothLEAdvertisementReceivedEventArgs args)
{
	BluetoothLEDevice btDevice = co_await BluetoothLEDevice::FromBluetoothAddressAsync(args.BluetoothAddress());

	if (btDevice == nullptr)
		co_return;

	if (const uint64_t address = btDevice.BluetoothAddress(); CheckIfDeviceExist(address))
		co_return;

	LOG_MESSAGE("Found new unique device");

	const auto device = new BLE_DevicePair_INT();
	device->InitBase(btDevice);
	m_Devices.push_back(device);

	LOG_MESSAGE("Invoking ext callback");
	m_OnDeviceFoundCallback(&device->device_exp);
}


bool BLEManager::CheckIfDeviceExist(BLE_DeviceAddress_EXP address)
{
	return ranges::find_if(m_Devices, [address](const BLE_DevicePair_INT* device) -> bool {
			return device->device_exp.Address == address;
		}) != m_Devices.end();
}