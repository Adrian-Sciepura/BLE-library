#ifndef CPP_BLE_INTERNAL_TYPES_H
#define CPP_BLE_INTERNAL_TYPES_H

#include "pch.h"
#include "ExportedTypes.h"

struct BLE_Characteristic_INT
{
	winrt::Windows::Devices::Bluetooth::GenericAttributeProfile::GattCharacteristic Characteristic{ nullptr };
};


struct BLE_Service_INT
{
	winrt::Windows::Devices::Bluetooth::GenericAttributeProfile::GattDeviceService Service{ nullptr };
	BLE_Characteristic_INT* Characteristics;
	int NumberOfCharacteristics;

	BLE_Service_INT();
	~BLE_Service_INT();
};


struct BLE_Device_INT
{
	winrt::Windows::Devices::Bluetooth::BluetoothLEDevice Device{ nullptr };
	BLE_Service_INT* Services;
	int NumberOfServices;

	BLE_Device_INT();
	~BLE_Device_INT();
};


struct BLE_DevicePair_INT
{
	BLE_Device_EXP exported;
	BLE_Device_INT internal;
};


enum class BLE_StructType_INT
{
	BLE_Device,
	BLE_Service,
	BLE_Characteristic
};

#endif