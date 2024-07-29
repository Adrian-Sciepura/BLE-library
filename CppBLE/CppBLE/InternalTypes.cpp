#include "pch.h"
#include "InternalTypes.h"

// ------ BLE_SERVICE_INT ------

BLE_Service_INT::BLE_Service_INT()
{
	Characteristics = nullptr;
	NumberOfCharacteristics = 0;
}

BLE_Service_INT::~BLE_Service_INT()
{
	if (Characteristics != nullptr)
		delete[] Characteristics;
}


// ------ BLE_DEVICE_INT ------

BLE_Device_INT::BLE_Device_INT()
{
	Services = nullptr;
	NumberOfServices = 0;
}

BLE_Device_INT::~BLE_Device_INT()
{
	if (Device != nullptr)
		Device.Close();

	if (Services != nullptr)
		delete[] Services;
}