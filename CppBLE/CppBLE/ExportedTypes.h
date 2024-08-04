#ifndef CPP_BLE_EXPORTED_TYPES_H
#define CPP_BLE_EXPORTED_TYPES_H

#include "DebugLogger.h"

typedef uint64_t BLE_DeviceAddress_EXP;
typedef uint8_t BLE_OneByteBool_EXP;

constexpr static int BLE_DATA_BUFFER_SIZE = 128;


enum BLE_DeviceStatus_EXP : uint8_t
{
	UNKNOWN = 0,
	BASIC_INFO = 1,
	EXTENDED_INFO = 2
};

template<typename T>
struct BLE_Array_EXP
{
	T* data;
	uint32_t length;

	BLE_Array_EXP() : data{ nullptr }, length{ 0 } { }
	~BLE_Array_EXP()
	{
		if(data != nullptr)
			delete[] data;
	}

	void Resize(int newLength)
	{
		auto newData = new T[length];

		if (data != nullptr)
		{
			memcpy(newData, data, length * sizeof(T));
			delete[] data;
		}

		data = newData;
		length = newLength;
	}

	void ResizeAndDestroyPrevious(int newLength)
	{
		if(data != nullptr)
			delete[] data;

		data = new T[newLength];
		length = newLength;
	}
};


struct BLE_String_EXP
{
	uint8_t* data;
	uint32_t length;
	uint32_t maxLength;

	BLE_String_EXP();
	~BLE_String_EXP();

	void SetData(const wchar_t* newData);
	std::wstring GetWideString();
};


struct BLE_LongUUID_EXP
{
	uint8_t value[16];

	void SetData(const winrt::guid&& winUUID);
};


struct BLE_ShortUUID_EXP
{
	uint16_t value;
};


struct BLE_DataBuffer_EXP
{
	uint8_t data[BLE_DATA_BUFFER_SIZE];
	uint32_t length;
};


struct BLE_Characteristic_EXP
{
	BLE_LongUUID_EXP UUID;
	struct BLE_Service_EXP* Service;
	struct BLE_Device_EXP* Device;

	BLE_OneByteBool_EXP IsReadable;
	
	BLE_OneByteBool_EXP IsWritable;
	BLE_OneByteBool_EXP IsWriteableWithoutResponse;
	
	BLE_OneByteBool_EXP IsNotifiable;
	BLE_OneByteBool_EXP IsNotifying;

	BLE_OneByteBool_EXP IsIndicatable;
	BLE_OneByteBool_EXP IsIndicating;

	BLE_DataBuffer_EXP DataBuffer;
};


struct BLE_Service_EXP
{
	BLE_LongUUID_EXP UUID;
	struct BLE_Device_EXP* Device;
	
	BLE_Array_EXP<BLE_Characteristic_EXP*> Characteristics;
};


struct BLE_Device_EXP
{
	BLE_DeviceAddress_EXP Address;
	BLE_String_EXP Name;
	BLE_DeviceStatus_EXP Status;

	BLE_Array_EXP<BLE_Service_EXP*> Services;
};

typedef void (*OnDeviceFoundCallback_EXP)(BLE_Device_EXP* exp_device);
typedef void (*OnCharacteristicNotify_EXP)(BLE_Characteristic_EXP* characteristic_exp);

#endif