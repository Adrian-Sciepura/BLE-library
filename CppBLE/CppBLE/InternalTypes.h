#ifndef CPP_BLE_INTERNAL_TYPES_H
#define CPP_BLE_INTERNAL_TYPES_H

#include "pch.h"
#include "DebugLogger.h"
#include "ExportedTypes.h"

struct BLE_Characteristic_INT
{
	winrt::Windows::Devices::Bluetooth::GenericAttributeProfile::GattCharacteristic Characteristic { nullptr };
	std::list<OnCharacteristicNotify_EXP> NotifyCallbacks;

	~BLE_Characteristic_INT();
};


struct BLE_Service_INT
{
	winrt::Windows::Devices::Bluetooth::GenericAttributeProfile::GattDeviceService Service { nullptr };
	BLE_Array_EXP<BLE_Characteristic_INT*> Characteristics;

	~BLE_Service_INT();
};


struct BLE_Device_INT
{
	winrt::Windows::Devices::Bluetooth::BluetoothLEDevice Device { nullptr };
	BLE_Array_EXP<BLE_Service_INT*> Services;

	~BLE_Device_INT();
};


struct BLE_CharacteristicPair_INT
{
	BLE_Characteristic_EXP characteristic_exp;
	BLE_Characteristic_INT characteristic_int;
};


struct BLE_ServicePair_INT
{
	BLE_Service_EXP service_exp;
	BLE_Service_INT service_int;
	BLE_Array_EXP<BLE_CharacteristicPair_INT> characteristics;

	winrt::Windows::Foundation::IAsyncAction InitCharacteristics(winrt::Windows::Devices::Bluetooth::GenericAttributeProfile::GattDeviceService service);
};


struct BLE_DevicePair_INT
{
	BLE_Device_EXP device_exp;
	BLE_Device_INT device_int;
	BLE_Array_EXP<BLE_ServicePair_INT> services;

	void InitBase(winrt::Windows::Devices::Bluetooth::BluetoothLEDevice device);
	winrt::Windows::Foundation::IAsyncAction InitServices();
};


#define CREATE_OFFSET_VARIABLE(name, type, variable) constexpr static int name = reinterpret_cast<int>(&static_cast<type*>(nullptr)->variable);
#define CONVERT_MACRO_BASE(input, result, offset) reinterpret_cast<result*>(reinterpret_cast<uintptr_t>(input) - offset)

#pragma warning(push)
#pragma warning(disable: 4302)
struct BLE_PAIR_CONSTANTS
{
	CREATE_OFFSET_VARIABLE(BLE_DEVICE_PAIR_EXP_OFFSET, BLE_DevicePair_INT, device_exp);
	CREATE_OFFSET_VARIABLE(BLE_DEVICE_PAIR_INT_OFFSET, BLE_DevicePair_INT, device_int);

	CREATE_OFFSET_VARIABLE(BLE_Service_PAIR_EXP_OFFSET, BLE_ServicePair_INT, service_exp);
	CREATE_OFFSET_VARIABLE(BLE_Service_PAIR_INT_OFFSET, BLE_ServicePair_INT, service_int);

	CREATE_OFFSET_VARIABLE(BLE_CHARACTERISTIC_PAIR_EXP_OFFSET, BLE_CharacteristicPair_INT, characteristic_exp);
	CREATE_OFFSET_VARIABLE(BLE_CHARACTERISTIC_PAIR_INT_OFFSET, BLE_CharacteristicPair_INT, characteristic_int);
};

// DEVICE PAIR
#define EXP_DEVICE_TO_DEVICE_PAIR(device_exp) CONVERT_MACRO_BASE(device_exp, BLE_DevicePair_INT, BLE_PAIR_CONSTANTS::BLE_DEVICE_PAIR_EXP_OFFSET)
#define INT_DEVICE_TO_DEVICE_PAIR(device_int) CONVERT_MACRO_BASE(device_int, BLE_DevicePair_INT, BLE_PAIR_CONSTANTS::BLE_DEVICE_PAIR_INT_OFFSET)

// SERVICE PAIR
#define EXP_SERVICE_TO_SERVICE_PAIR(service_exp) CONVERT_MACRO_BASE(service_exp, BLE_ServicePair_INT, BLE_PAIR_CONSTANTS::BLE_SERVICE_PAIR_EXP_OFFSET)
#define EXP_SERVICE_TO_DEVICE_PAIR(service_exp) EXP_DEVICE_TO_DEVICE_PAIR(service_exp->Device)

#define INT_SERVICE_TO_SERVICE_PAIR(service_int) CONVERT_MACRO_BASE(service_int, BLE_ServicePair_INT, BLE_PAIR_CONSTANTS::BLE_SERVICE_PAIR_INT_OFFSET)
#define INT_SERVICE_TO_DEVICE_PAIR(service_int) INT_DEVICE_TO_DEVICE_PAIR(service_int->Device)

// CHARACTERISTIC PAIR
#define EXP_CHARACTERISTIC_TO_CHARACTERISTIC_PAIR(characteristic_exp) CONVERT_MACRO_BASE(characteristic_exp, BLE_CharacteristicPair_INT, BLE_PAIR_CONSTANTS::BLE_CHARACTERISTIC_PAIR_EXP_OFFSET)
#define EXP_CHARACTERISTIC_TO_SERVICE_PAIR(characteristic_exp) EXP_SERVICE_TO_SERVICE_PAIR(characteristic_exp->Service)
#define EXP_CHARACTERISTIC_TO_DEVICE_PAIR(characteristic_exp) EXP_DEVICE_TO_DEVICE_PAIR(characteristic_exp->Device)

#define INT_CHARACTERISTIC_TO_CHARACTERISTIC_PAIR(characteristic_int) CONVERT_MACRO_BASE(characteristic_int, BLE_CharacteristicPair_INT, BLE_PAIR_CONSTANTS::BLE_CHARACTERISTIC_PAIR_INT_OFFSET)
#define INT_CHARACTERISTIC_TO_SERVICE_PAIR(characteristic_int) INT_SERVICE_TO_SERVICE_PAIR(characteristic_int->Service)
#define INT_CHARACTERISTIC_TO_DEVICE_PAIR(characteristic_int) INT_DEVICE_TO_DEVICE_PAIR(characteristic_int->Device)

#pragma warning(pop)



#endif