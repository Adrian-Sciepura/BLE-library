#include "pch.h"
#include "DebugLogger.h"

DebugLogger* DebugLogger::s_Instance = nullptr;

DebugLogger* DebugLogger::GetInstance()
{
	if (s_Instance == nullptr)
		s_Instance = new DebugLogger();

	return s_Instance;
}

DebugLogger::DebugLogger()
{
	auto timeNow = std::chrono::system_clock::now();
	auto timeNowAsTimeT = std::chrono::system_clock::to_time_t(timeNow);
	auto localTime = std::localtime(&timeNowAsTimeT);

	std::stringstream fileName;
	fileName << "log_" << localTime->tm_mon + 1 << "-" << localTime->tm_mday << "_" << localTime->tm_hour << "-" << localTime->tm_min << "-" << localTime->tm_sec << ".txt";
	m_LogFile.open(fileName.str());
}

DebugLogger::~DebugLogger()
{
	m_LogFile.close();
}