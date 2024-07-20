#include "pch.h"
#include "CppBLE.h"

void Initialize()
{
	bleManager = new BLEManager();
}

void Destroy()
{
	if(bleManager != nullptr)
	{
		delete bleManager;
		bleManager = nullptr;
	}
}

void StartSearching()
{
	bleManager->StartSearching();
}

void StopSearching()
{
	bleManager->StopSearching();
}

void AddOnDeviceFoundCallback(BLEManager::OnDeviceFoundCallback callback)
{
	bleManager->AddOnDeviceFoundCallback(callback);
}