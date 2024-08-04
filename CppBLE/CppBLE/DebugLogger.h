#ifndef BLE_DEBUG_LOGGER_H
#define BLE_DEBUG_LOGGER_H

#include <chrono>
#include <fstream>

class DebugLogger
{
public:
	struct hexBuffer
	{
		uint8_t* data;
		uint32_t length;
	};

	enum class LogLevel
	{
		LOG_INFO,
		LOG_WARNING,
		LOG_ERROR
	};

public:
	static DebugLogger* GetInstance();

	template<typename... Args>
	void Log(std::source_location sender, LogLevel logType, Args&&... args)
	{
		m_LogFile << std::left
			<< std::setw(10) << LogLevelToText[static_cast<int>(logType)]
			<< " [SENDER]: " << std::setw(320) << sender.function_name()
			<< " [MESSAGE]: ";

		(MessageWriter(args), ...);
		m_LogFile << std::endl;
	}

private:
	static DebugLogger* s_Instance;
	constexpr static const char* LogLevelToText[] = {"[INFO]", "[WARNING]", "[ERROR]"};

	std::ofstream m_LogFile;

	template<typename T>
	void MessageWriter(T& obj)
	{
		m_LogFile << obj;
	}

	template<>
	void MessageWriter<hexBuffer>(hexBuffer& obj)
	{
		m_LogFile << std::setfill('0');
		for (int i = 0; i < obj.length; i++)
			m_LogFile << std::hex << std::setw(2) << static_cast<int>(obj.data[i]) << ' ';
		m_LogFile << std::setfill(' ');
	}

	template<>
	void MessageWriter<std::wstring>(std::wstring& obj)
	{
		std::string str(obj.size(), '\0');
		std::ranges::transform(obj, str.begin(), [](wchar_t c) {
			return static_cast<char>(c);
			});

		m_LogFile << str;
	}


	DebugLogger();
	~DebugLogger();
};

#ifdef DEBUG_LOGGING
	#define __DEBUG_LOGGER_LOG(type, ...)		DebugLogger::GetInstance()->Log(std::source_location::current(), DebugLogger::type, __VA_ARGS__)
	#define LOG_MESSAGE(...)					__DEBUG_LOGGER_LOG(LogLevel::LOG_INFO, __VA_ARGS__)
	#define LOG_WARNING(...)					__DEBUG_LOGGER_LOG(LogLevel::LOG_WARNING, __VA_ARGS__)
	#define LOG_ERROR(...)						__DEBUG_LOGGER_LOG(LogLevel::LOG_ERROR, __VA_ARGS__)
#else
	#define LOG_MESSAGE(message, sender)
	#define LOG_WARNING(message, sender)
	#define LOG_ERROR(message, sender)
#endif

#endif