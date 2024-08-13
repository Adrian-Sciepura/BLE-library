using CppBLE.Core;
using CppBLE.DataTypes.Abstraction;

namespace CppBLE.DataTypes.CyclingPowerService
{
    public class CyclingPowerMeasurement : CharacteristicWrapper, ICharacteristicNotify<CyclingPowerMeasurement.Notify.Result>
    {
        public ICharacteristicNotify<Notify.Result>.OnNotificationReceived NotifyReceived { get; set; }

        public CyclingPowerMeasurement(BLE_Characteristic characteristic) : base(characteristic) => RegisterNotifyHandler<Notify.Result>();
        
        public Notify.Result GetNotificationResult() => new Notify.Result(_characteristic.Buffer);


        public class Notify
        {
            public struct WheelRevolutionData
            {
                public UInt32 CumulativeWheelRevolutions;
                public UInt16 LastWheelEventTime;
            }

            public struct CrankRevolutionData
            {
                public UInt16 CumulativeCrankRevolutions;
                public UInt16 LastCrankEventTime;
            }

            public struct ExtremeForceMagnitudes
            {

                public Int16 MaximumForceMagnitude;
                public Int16 MinimumForceMagnitude;
            }

            public struct ExtremeTorqueMagnitudes
            {
                public Int16 MaximumTorqueMagnitude;
                public Int16 MinimumTorqueMagnitude;
            }

            public struct ExtremeAngles
            {
                public UInt16 MaximumAngle;
                public UInt16 MinimumAngle;
            }

            public class Result
            {
                private UInt16 _flags;
                private Int16 _instantaneousPower;
                private byte _pedalPowerBalance;
                private UInt16 _accumulatedTorque;
                private WheelRevolutionData _wheelRevolutionData;
                private CrankRevolutionData _crankRevolutionData;
                private ExtremeForceMagnitudes _extremeForceMagnitudes;
                private ExtremeTorqueMagnitudes _extremeTorqueMagnitudes;
                private ExtremeAngles _extremeAngles;
                private UInt16 _topDeadSpotAngle;
                private UInt16 _bottomDeadSpotAngle;
                private UInt16 _accumulatedEnergy;

                public Result(BLE_DataBuffer dataBuffer)
                {
                    _flags = dataBuffer.GetUInt16_LE(0);
                    _instantaneousPower = dataBuffer.GetInt16_LE(2);

                    int offset = 4;

                    if (PedalPowerBalancePresent())
                    {
                        _pedalPowerBalance = dataBuffer.GetByte(offset);
                        offset += 1;
                    }
                    if (AccumulatedTorquePresent())
                    {
                        _accumulatedTorque = dataBuffer.GetUInt16_LE(offset);
                        offset += 2;
                    }
                    if (WheelRevolutionDataPresent())
                    {
                        _wheelRevolutionData.CumulativeWheelRevolutions = dataBuffer.GetUInt32_LE(offset);
                        _wheelRevolutionData.LastWheelEventTime = dataBuffer.GetUInt16_LE(offset);
                        offset += 6;
                    }
                    if (CrankRevolutionDataPresent())
                    {
                        _crankRevolutionData.CumulativeCrankRevolutions = dataBuffer.GetUInt16_LE(offset);
                        _crankRevolutionData.LastCrankEventTime = dataBuffer.GetUInt16_LE(offset);
                        offset += 4;
                    }
                    if (ExtremeForceMagnitudesPresent())
                    {
                        _extremeForceMagnitudes.MaximumForceMagnitude = dataBuffer.GetInt16_LE(offset);
                        _extremeForceMagnitudes.MinimumForceMagnitude = dataBuffer.GetInt16_LE(offset);
                        offset += 4;
                    }
                    if (ExtremeTorqueMagnitudesPresent())
                    {
                        _extremeTorqueMagnitudes.MaximumTorqueMagnitude = dataBuffer.GetInt16_LE(offset);
                        _extremeTorqueMagnitudes.MinimumTorqueMagnitude = dataBuffer.GetInt16_LE(offset);
                        offset += 4;
                    }
                    if (ExtremeAnglesPresent())
                    {
                        var data = dataBuffer.GetUInt24_BE(offset);
                        _extremeAngles.MinimumAngle = (UInt16)(data.Byte0 << 4 | data.Byte2 >> 4);
                        _extremeAngles.MaximumAngle = (UInt16)((data.Byte1 & 0x0F) << 8 | data.Byte2);
                        offset += 3;
                    }
                    if (TopDeadSpotAnglePresent())
                    {
                        _topDeadSpotAngle = dataBuffer.GetUInt16_LE(offset);
                        offset += 2;
                    }
                    if (BottomDeadSpotAnglePresent())
                    {
                        _bottomDeadSpotAngle = dataBuffer.GetUInt16_LE(offset);
                        offset += 2;
                    }
                    if (AccumulatedEnergyPresent())
                    {
                        _accumulatedEnergy = dataBuffer.GetUInt16_LE(offset);
                        offset += 2;
                    }
                }


                public bool PedalPowerBalancePresent()
                    => (_flags & 0b0000000000000001) != 0;

                public bool PedalPowerBalanceReference()
                    => (_flags & 0b0000000000000010) != 0;

                public bool AccumulatedTorquePresent()
                    => (_flags & 0b0000000000000100) != 0;

                public bool AccumulatedTorqueSource()
                    => (_flags & 0b0000000000001000) != 0;

                public bool WheelRevolutionDataPresent()
                    => (_flags & 0b0000000000010000) != 0;

                public bool CrankRevolutionDataPresent()
                    => (_flags & 0b0000000000100000) != 0;

                public bool ExtremeForceMagnitudesPresent()
                    => (_flags & 0b0000000001000000) != 0;

                public bool ExtremeTorqueMagnitudesPresent()
                    => (_flags & 0b0000000010000000) != 0;

                public bool ExtremeAnglesPresent()
                    => (_flags & 0b0000000100000000) != 0;

                public bool TopDeadSpotAnglePresent()
                    => (_flags & 0b0000001000000000) != 0;

                public bool BottomDeadSpotAnglePresent()
                    => (_flags & 0b0000010000000000) != 0;

                public bool AccumulatedEnergyPresent()
                    => (_flags & 0b0000100000000000) != 0;

                public bool OffsetCompensationIndicator()
                    => (_flags & 0b0001000000000000) != 0;




                public byte PedalPowerBalance()
                    => _pedalPowerBalance;

                public UInt16 AccumulatedTorque()
                    => _accumulatedTorque;

                public WheelRevolutionData WheelRevolutionData()
                    => _wheelRevolutionData;

                public CrankRevolutionData CrankRevolutionData()
                    => _crankRevolutionData;

                public ExtremeForceMagnitudes ExtremeForceMagnitudes()
                    => _extremeForceMagnitudes;

                public ExtremeTorqueMagnitudes ExtremeTorqueMagnitudes()
                    => _extremeTorqueMagnitudes;

                public ExtremeAngles ExtremeAngles()
                    => _extremeAngles;

                public UInt16 TopDeadSpotAngle()
                    => _topDeadSpotAngle;

                public UInt16 BottomDeadSpotAngle()
                    => _bottomDeadSpotAngle;

                public UInt16 AccumulatedEnergy()
                    => _accumulatedEnergy;
            }
        }
    }
}