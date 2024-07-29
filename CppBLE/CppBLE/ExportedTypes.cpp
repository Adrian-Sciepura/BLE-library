#include "pch.h"
#include "ExportedTypes.h"

// ------ BLE_STRING_EXP ------

BLE_String_EXP::BLE_String_EXP()
{
	data = nullptr;
	length = 0;
	maxLength = 0;
}

BLE_String_EXP::~BLE_String_EXP()
{
	if (data != nullptr)
		delete[] data;
}

void BLE_String_EXP::SetData(const wchar_t* newData)
{
	int noOfElements = wcslen(newData) + 1;
	size_t size = noOfElements * sizeof(wchar_t);

	if (size > maxLength)
	{
		if (data != nullptr)
			delete[] data;

		data = new uint8_t[size];
		maxLength = size;
		length = size;
	}

	wcscpy_s(reinterpret_cast<wchar_t*>(data), noOfElements, newData);
}


// ------ BLE_LONG_UUID_EXP ------

void BLE_LongUUID_EXP::SetData(const winrt::guid* winUUID)
{
	uint8_t* data = value;
	reinterpret_cast<uint32_t*>(data)[0] = winUUID->Data1;		// AA AA AA AA 00 00 00 00 00 00 00 00 00 00 00 00
	reinterpret_cast<uint16_t*>(data + 4)[0] = winUUID->Data2;	// AA AA AA AA BB BB 00 00 00 00 00 00 00 00 00 00
	reinterpret_cast<uint16_t*>(data + 6)[0] = winUUID->Data3;	// AA AA AA AA BB BB CC CC 00 00 00 00 00 00 00 00
	memcpy(data + 8, winUUID->Data4, 8);				// AA AA AA AA BB BB CC CC DD DD DD DD DD DD DD DD	
}

void BLE_LongUUID_EXP::SetData(const winrt::guid&& winUUID)
{
	uint8_t* data = value;
	reinterpret_cast<uint32_t*>(data)[0] = winUUID.Data1;		// AA AA AA AA 00 00 00 00 00 00 00 00 00 00 00 00
	reinterpret_cast<uint16_t*>(data + 4)[0] = winUUID.Data2;	// AA AA AA AA BB BB 00 00 00 00 00 00 00 00 00 00
	reinterpret_cast<uint16_t*>(data + 6)[0] = winUUID.Data3;	// AA AA AA AA BB BB CC CC 00 00 00 00 00 00 00 00
	memcpy(data + 8, winUUID.Data4, 8);				// AA AA AA AA BB BB CC CC DD DD DD DD DD DD DD DD	
}
