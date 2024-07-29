#ifndef CPP_BLE_EXPORTED_TYPES_H
#define CPP_BLE_EXPORTED_TYPES_H

typedef uint64_t BLE_DeviceAddress_EXP;

enum BLE_DeviceStatus_EXP : uint8_t
{
	UNKNOWN = 0,
	BASIC_INFO = 1,
	EXTENDED_INFO = 2
};


struct BLE_String_EXP
{
	uint8_t* data;
	uint32_t length;
	uint32_t maxLength;

	BLE_String_EXP();
	~BLE_String_EXP();

	void SetData(const wchar_t* newData);
};


struct BLE_LongUUID_EXP
{
	uint8_t value[16];

	void SetData(const winrt::guid* winUUID);
};


struct BLE_ShortUUID_EXP
{
	uint16_t value;
};


struct BLE_Characteristic_EXP
{
	BLE_LongUUID_EXP UUID;
};


struct BLE_Service_EXP
{
	BLE_LongUUID_EXP UUID;

	BLE_Characteristic_EXP* Characteristics;
	int NumberOfCharacteristics;

	BLE_Service_EXP();
	~BLE_Service_EXP();
};


struct BLE_Device_EXP
{
	BLE_DeviceAddress_EXP Address;
	BLE_String_EXP Name;
	BLE_DeviceStatus_EXP Status;

	BLE_Service_EXP* Services;
	int NumberOfServices;

	BLE_Device_EXP();
	~BLE_Device_EXP();
};

typedef void (*OnDeviceFoundCallback_EXP)(BLE_Device_EXP* exp_device);

#endif