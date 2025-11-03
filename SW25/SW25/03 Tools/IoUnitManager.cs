using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SW25
{
    public enum EPump
    {
        IDLE,
        RUN,
        FLOW_LOW,
        TEMP_HIGH,
        OVERLOAD,
    }

    public static class IoUnitManager
    {
        private static Dictionary<EIoUnitID, IoUnit> _map = new Dictionary<EIoUnitID, IoUnit>();
        public static List<EIoUnitID> Keys => _map.Keys.ToList();

        // Pump의 상태
        public static string[] _sPumpState = new string[2];         // State


        public static void Initialize()
        {

            // InRail 부분

            // In Rail Plate Vacuum
            _map[EIoUnitID.INRAIL_VACUUM] = new IoUnit(EIoUnitID.INRAIL_VACUUM);
            _map[EIoUnitID.INRAIL_VACUUM].Name = "InRail Plate Vacuum";
            _map[EIoUnitID.INRAIL_VACUUM].dicInOn[EIo.X_INRAIL_AIR] = true;
            _map[EIoUnitID.INRAIL_VACUUM].dicInOn[EIo.X_INRAIL_VACUUM] = true;
            _map[EIoUnitID.INRAIL_VACUUM].dicInOn[EIo.X_INRAIL_VACBREAK] = false;
            _map[EIoUnitID.INRAIL_VACUUM].dicInOff[EIo.X_INRAIL_VACUUM] = false;

            _map[EIoUnitID.INRAIL_VACUUM].dicOutOn[EIo.Y_INRAIL_AIR_ON] = true;
            _map[EIoUnitID.INRAIL_VACUUM].dicOutOn[EIo.Y_INRAIL_PLATE_VACUUM_ON] = true;
            _map[EIoUnitID.INRAIL_VACUUM].dicOutOn[EIo.Y_INRAIL_PLATE_VACUUM_BREAK] = false;
            _map[EIoUnitID.INRAIL_VACUUM].dicOutOff[EIo.Y_INRAIL_PLATE_VACUUM_ON] = false;

            _map[EIoUnitID.INRAIL_VACUUM]._OnError = EErr.IN_RAIL_LIFTER_VACUUM_ON_ERROR;           // On 실패시 Alarm Code
            _map[EIoUnitID.INRAIL_VACUUM]._OffError = EErr.IN_RAIL_LIFTER_VACUUM_OFF_ERROR;         // Off 실패시 Alarm Code
            _map[EIoUnitID.INRAIL_VACUUM].Set(false);


            // In Rail Plate Vacuum break and Eject
            _map[EIoUnitID.INRAIL_EJECT] = new IoUnit(EIoUnitID.INRAIL_EJECT);
            _map[EIoUnitID.INRAIL_EJECT].Name = "InRail Plate Eject";
            _map[EIoUnitID.INRAIL_EJECT].dicInOn[EIo.X_INRAIL_VACBREAK] = true;
            _map[EIoUnitID.INRAIL_EJECT].dicInOn[EIo.X_INRAIL_VACUUM] = false;
            _map[EIoUnitID.INRAIL_EJECT].dicInOff[EIo.X_INRAIL_VACBREAK] = false;
            _map[EIoUnitID.INRAIL_EJECT].dicInOff[EIo.X_INRAIL_VACUUM] = false;
                  
            _map[EIoUnitID.INRAIL_EJECT].dicOutOn[EIo.Y_INRAIL_AIR_ON] = true;
            _map[EIoUnitID.INRAIL_EJECT].dicOutOn[EIo.Y_INRAIL_PLATE_VACUUM_ON] = false;
            _map[EIoUnitID.INRAIL_EJECT].dicOutOn[EIo.Y_INRAIL_PLATE_VACUUM_BREAK] = true;
            _map[EIoUnitID.INRAIL_EJECT].dicOutOff[EIo.Y_INRAIL_PLATE_VACUUM_ON] = false;
            _map[EIoUnitID.INRAIL_EJECT].dicOutOff[EIo.Y_INRAIL_PLATE_VACUUM_BREAK] = false;

            _map[EIoUnitID.INRAIL_EJECT]._OnError = EErr.IN_RAIL_LIFTER_VACUUM_OFF_ERROR;       
            _map[EIoUnitID.INRAIL_EJECT]._OffError = EErr.IN_RAIL_LIFTER_VACUUM_OFF_ERROR;      
            _map[EIoUnitID.INRAIL_EJECT].Set(false);


            // In Rail Gripper cylinder
            _map[EIoUnitID.INRAIL_GRIPPER] = new IoUnit(EIoUnitID.INRAIL_GRIPPER);
            _map[EIoUnitID.INRAIL_GRIPPER].Name = "InRail Gripper Clamp";
            _map[EIoUnitID.INRAIL_GRIPPER].dicInOn[EIo.X_INRAIL_GRIP_LCLAMP_ON] = true;
            _map[EIoUnitID.INRAIL_GRIPPER].dicInOn[EIo.X_INRAIL_GRIP_LCLAMP_OFF] = false;
            _map[EIoUnitID.INRAIL_GRIPPER].dicInOn[EIo.X_INRAIL_GRIP_RCLAMP_ON] = true;
            _map[EIoUnitID.INRAIL_GRIPPER].dicInOn[EIo.X_INRAIL_GRIP_RCLAMP_OFF] = false;
            _map[EIoUnitID.INRAIL_GRIPPER].dicInOff[EIo.X_INRAIL_GRIP_LCLAMP_ON] = false;
            _map[EIoUnitID.INRAIL_GRIPPER].dicInOff[EIo.X_INRAIL_GRIP_LCLAMP_OFF] = true;
            _map[EIoUnitID.INRAIL_GRIPPER].dicInOff[EIo.X_INRAIL_GRIP_RCLAMP_ON] = false;
            _map[EIoUnitID.INRAIL_GRIPPER].dicInOff[EIo.X_INRAIL_GRIP_RCLAMP_OFF] = true;

            _map[EIoUnitID.INRAIL_GRIPPER].dicOutOn[EIo.Y_INRAIL_GRIP_CYLINDER_ON] = true;
            _map[EIoUnitID.INRAIL_GRIPPER].dicOutOn[EIo.Y_INRAIL_GRIP_CYLINDER_OFF] = false;
            _map[EIoUnitID.INRAIL_GRIPPER].dicOutOff[EIo.Y_INRAIL_GRIP_CYLINDER_ON] = false;
            _map[EIoUnitID.INRAIL_GRIPPER].dicOutOff[EIo.Y_INRAIL_GRIP_CYLINDER_OFF] = true;

            _map[EIoUnitID.INRAIL_GRIPPER]._OnError = EErr.IN_RAIL_GRIPPER_CLAMP_ERROR;            // In Rail의 Gripper Clamp 동작 실패;
            _map[EIoUnitID.INRAIL_GRIPPER]._OffError = EErr.IN_RAIL_GRIPPER_UNCLAMP_ERROR;          // In Rail의 Gripper UnClamp 동작 실패
            _map[EIoUnitID.INRAIL_GRIPPER].Set(false);


            // In Rail Clean Suction
            _map[EIoUnitID.INRAIL_CLEAN] = new IoUnit(EIoUnitID.INRAIL_CLEAN);
            _map[EIoUnitID.INRAIL_CLEAN].Name = "InRail Clean Scution";
            _map[EIoUnitID.INRAIL_CLEAN].dicInOn[EIo.X_INRAIL_AIR] = true;
            _map[EIoUnitID.INRAIL_CLEAN].dicInOn[EIo.Y_INRAIL_PLATE_SUCTION_ON] = true;
            _map[EIoUnitID.INRAIL_CLEAN].dicInOff[EIo.Y_INRAIL_PLATE_SUCTION_ON] = false;

            _map[EIoUnitID.INRAIL_CLEAN].dicOutOn[EIo.X_INRAIL_AIR] = true;
            _map[EIoUnitID.INRAIL_CLEAN].dicOutOn[EIo.Y_INRAIL_PLATE_SUCTION_ON] = true;
            _map[EIoUnitID.INRAIL_CLEAN].dicOutOff[EIo.Y_INRAIL_PLATE_SUCTION_ON] = false;

            _map[EIoUnitID.INRAIL_CLEAN]._OnError = EErr.IN_RAIL_CLEANER_ERROR;                  // In Rail의 Suction Cleaner 동작 실패
            _map[EIoUnitID.INRAIL_CLEAN]._OffError = EErr.IN_RAIL_CLEANER_ERROR;
            _map[EIoUnitID.INRAIL_CLEAN].Set(false);


            // Picker 1 Vacuum
            _map[EIoUnitID.PICKER1_VACUUM] = new IoUnit(EIoUnitID.PICKER1_VACUUM);
            _map[EIoUnitID.PICKER1_VACUUM].Name = "Picker 1 Vacuum";
            _map[EIoUnitID.PICKER1_VACUUM].dicInOn[EIo.X_PICKER1_AIR] = true;
            _map[EIoUnitID.PICKER1_VACUUM].dicInOn[EIo.X_PICKER1_VACUUM] = true;
            _map[EIoUnitID.PICKER1_VACUUM].dicInOff[EIo.X_PICKER1_VACUUM] = false;
                    
            _map[EIoUnitID.PICKER1_VACUUM].dicOutOn[EIo.Y_PICKER1_VAC_PUMP_AIR_ON] = true;
            _map[EIoUnitID.PICKER1_VACUUM].dicOutOn[EIo.Y_PICKER1_VACUMM_ON] = true;
            _map[EIoUnitID.PICKER1_VACUUM].dicOutOn[EIo.Y_PICKER1_VACUUM_BREAK] = false;
            _map[EIoUnitID.PICKER1_VACUUM].dicOutOff[EIo.Y_PICKER1_VACUMM_ON] = false;

            _map[EIoUnitID.PICKER1_VACUUM]._OnError = EErr.PICKER1_VACUUM_ON_ERROR;             // Picker 1 진공 흡착 실패
            _map[EIoUnitID.PICKER1_VACUUM]._OffError = EErr.PICKER1_VACUUM_OFF_ERROR;           // Picker 1 진공 파기 실패
            _map[EIoUnitID.PICKER1_VACUUM].Set(false);


            // Picker 1 Vacuum break eject
            _map[EIoUnitID.PICKER1_EJECT] = new IoUnit(EIoUnitID.PICKER1_EJECT);
            _map[EIoUnitID.PICKER1_EJECT].Name = "Picker 1 Eject";
            _map[EIoUnitID.PICKER1_EJECT].dicInOn[EIo.X_PICKER1_AIR] = true;
            _map[EIoUnitID.PICKER1_EJECT].dicInOn[EIo.X_PICKER1_VACUUM] = false;
            _map[EIoUnitID.PICKER1_EJECT].dicInOff[EIo.X_PICKER1_VACUUM] = false;

            _map[EIoUnitID.PICKER1_EJECT].dicOutOn[EIo.Y_PICKER1_VAC_PUMP_AIR_ON] = true;
            _map[EIoUnitID.PICKER1_EJECT].dicOutOn[EIo.Y_PICKER1_VACUMM_ON] = false;
            _map[EIoUnitID.PICKER1_EJECT].dicOutOn[EIo.Y_PICKER1_VACUUM_BREAK] = true;
            _map[EIoUnitID.PICKER1_EJECT].dicOutOff[EIo.Y_PICKER1_VACUMM_ON] = false;
            _map[EIoUnitID.PICKER1_EJECT].dicOutOff[EIo.Y_PICKER1_VACUUM_BREAK] = false;

            _map[EIoUnitID.PICKER1_EJECT]._OnError = EErr.PICKER1_VACUUM_OFF_ERROR;             // Picker 1 진공 파기 실패
            _map[EIoUnitID.PICKER1_EJECT]._OffError = EErr.PICKER1_VACUUM_OFF_ERROR;            // Picker 1 진공 파기 실패
            _map[EIoUnitID.PICKER1_EJECT].Set(false);



            // Picker 2 Vacuum
            _map[EIoUnitID.PICKER2_VACUUM] = new IoUnit(EIoUnitID.PICKER2_VACUUM);
            _map[EIoUnitID.PICKER2_VACUUM].Name = "Picker 2 Vacuum";
            _map[EIoUnitID.PICKER2_VACUUM].dicInOn[EIo.X_PICKER2_AIR] = true;
            _map[EIoUnitID.PICKER2_VACUUM].dicInOn[EIo.X_PICKER2_VACUUM] = true;
            _map[EIoUnitID.PICKER2_VACUUM].dicInOff[EIo.X_PICKER2_VACUUM] = false;
                              
            _map[EIoUnitID.PICKER2_VACUUM].dicOutOn[EIo.Y_PICKER2_VAC_PUMP_AIR_ON] = true;
            _map[EIoUnitID.PICKER2_VACUUM].dicOutOn[EIo.Y_PICKER2_VACUMM_ON] = true;
            _map[EIoUnitID.PICKER2_VACUUM].dicOutOn[EIo.Y_PICKER2_VACUUM_BREAK] = false;
            _map[EIoUnitID.PICKER2_VACUUM].dicOutOff[EIo.Y_PICKER2_VACUMM_ON] = false;

            _map[EIoUnitID.PICKER2_VACUUM]._OnError = EErr.PICKER2_VACUUM_ON_ERROR;             // Picker 2 진공 흡착 실패
            _map[EIoUnitID.PICKER2_VACUUM]._OffError = EErr.PICKER2_VACUUM_OFF_ERROR;           // Picker 2 진공 파기 실패
            _map[EIoUnitID.PICKER2_VACUUM].Set(false);


            // Picker 1 Vacuum break eject
            _map[EIoUnitID.PICKER2_EJECT] = new IoUnit(EIoUnitID.PICKER2_EJECT);
            _map[EIoUnitID.PICKER2_EJECT].Name = "Picker 2 Eject";
            _map[EIoUnitID.PICKER2_EJECT].dicInOn[EIo.X_PICKER2_AIR] = true;
            _map[EIoUnitID.PICKER2_EJECT].dicInOn[EIo.X_PICKER2_VACUUM] = false;
            _map[EIoUnitID.PICKER2_EJECT].dicInOff[EIo.X_PICKER2_VACUUM] = false;
                                 
            _map[EIoUnitID.PICKER2_EJECT].dicOutOn[EIo.Y_PICKER2_VAC_PUMP_AIR_ON] = true;
            _map[EIoUnitID.PICKER2_EJECT].dicOutOn[EIo.Y_PICKER2_VACUMM_ON] = false;
            _map[EIoUnitID.PICKER2_EJECT].dicOutOn[EIo.Y_PICKER2_VACUUM_BREAK] = true;
            _map[EIoUnitID.PICKER2_EJECT].dicOutOff[EIo.Y_PICKER2_VACUMM_ON] = false;
            _map[EIoUnitID.PICKER2_EJECT].dicOutOff[EIo.Y_PICKER2_VACUUM_BREAK] = false;

            _map[EIoUnitID.PICKER2_EJECT]._OnError = EErr.PICKER2_VACUUM_OFF_ERROR;             // Picker 2 진공 파기 실패
            _map[EIoUnitID.PICKER2_EJECT]._OffError = EErr.PICKER2_VACUUM_OFF_ERROR;            // Picker 2 진공 파기 실패
            _map[EIoUnitID.PICKER2_EJECT].Set(false);



            // Picker 2 Bottom Cleaning Air
            _map[EIoUnitID.PICKER2_BTM_AIR] = new IoUnit(EIoUnitID.PICKER2_BTM_AIR);
            _map[EIoUnitID.PICKER2_BTM_AIR].Name = "Picker 2 Bottom Clean Air Blower";
            _map[EIoUnitID.PICKER2_BTM_AIR].dicInOn[EIo.Y_DRY_BTM_CLEANER_BLOWER] = true;
            _map[EIoUnitID.PICKER2_BTM_AIR].dicInOff[EIo.Y_DRY_BTM_CLEANER_BLOWER] = false;
                    
            _map[EIoUnitID.PICKER2_BTM_AIR].dicOutOn[EIo.Y_DRY_BTM_CLEANER_BLOWER] = true;
            _map[EIoUnitID.PICKER2_BTM_AIR].dicOutOff[EIo.Y_DRY_BTM_CLEANER_BLOWER] = false;
            _map[EIoUnitID.PICKER2_BTM_AIR].Set(false);


            // Picker 2 Bottom Clean Sponge Water
            _map[EIoUnitID.PICKER2_BTM_SPONGE] = new IoUnit(EIoUnitID.PICKER2_BTM_SPONGE);
            _map[EIoUnitID.PICKER2_BTM_SPONGE].Name = "Picker 2 Bottom Clean Sponge Water";
            _map[EIoUnitID.PICKER2_BTM_SPONGE].dicInOn[EIo.Y_DRY_BTM_CLEANER_SPONGE] = true;
            _map[EIoUnitID.PICKER2_BTM_SPONGE].dicInOff[EIo.Y_DRY_BTM_CLEANER_SPONGE] = false;
                       
            _map[EIoUnitID.PICKER2_BTM_SPONGE].dicOutOn[EIo.Y_DRY_BTM_CLEANER_SPONGE] = true;
            _map[EIoUnitID.PICKER2_BTM_SPONGE].dicOutOff[EIo.Y_DRY_BTM_CLEANER_SPONGE] = false;
            _map[EIoUnitID.PICKER2_BTM_SPONGE].Set(false);


            // Picker 2 Bottom Cleaner Swing
            // Bottom Clean swing 은 별도의 위치 감지 센서없이 시간으로 스위칭 한다.
            _map[EIoUnitID.PICKER2_BTM_SWING] = new IoUnit(EIoUnitID.PICKER2_BTM_SWING);
            _map[EIoUnitID.PICKER2_BTM_SWING].Name = "Picker 2 Bottom Clean Swing Cylinder";
            _map[EIoUnitID.PICKER2_BTM_SWING].dicInOn[EIo.Y_DRY_BTM_CLEANER_SWING_ON] = true;
            _map[EIoUnitID.PICKER2_BTM_SWING].dicInOn[EIo.Y_DRY_BTM_CLEANER_SWING_OFF] = false;
            _map[EIoUnitID.PICKER2_BTM_SWING].dicInOff[EIo.Y_DRY_BTM_CLEANER_SWING_ON] = false;
            _map[EIoUnitID.PICKER2_BTM_SWING].dicInOff[EIo.Y_DRY_BTM_CLEANER_SWING_OFF] = true;

            _map[EIoUnitID.PICKER2_BTM_SWING].dicOutOn[EIo.Y_DRY_BTM_CLEANER_SWING_ON] = true;
            _map[EIoUnitID.PICKER2_BTM_SWING].dicOutOn[EIo.Y_DRY_BTM_CLEANER_SWING_OFF] = false;
            _map[EIoUnitID.PICKER2_BTM_SWING].dicOutOff[EIo.Y_DRY_BTM_CLEANER_SWING_ON] = false;
            _map[EIoUnitID.PICKER2_BTM_SWING].dicOutOff[EIo.Y_DRY_BTM_CLEANER_SWING_OFF] = true;
            _map[EIoUnitID.PICKER2_BTM_SWING].Set(false);


            // Picker 2 Bottom Cleaning Swing Water
            _map[EIoUnitID.PICKER2_BTM_WATER] = new IoUnit(EIoUnitID.PICKER2_BTM_WATER);
            _map[EIoUnitID.PICKER2_BTM_WATER].Name = "Picker 2 Bottom Clean Swing Water";
            _map[EIoUnitID.PICKER2_BTM_WATER].dicInOn[EIo.Y_DRY_BTM_CLEANER_WATER] = true;
            _map[EIoUnitID.PICKER2_BTM_WATER].dicInOff[EIo.Y_DRY_BTM_CLEANER_WATER] = false;
                          
            _map[EIoUnitID.PICKER2_BTM_WATER].dicOutOn[EIo.Y_DRY_BTM_CLEANER_WATER] = true;
            _map[EIoUnitID.PICKER2_BTM_WATER].dicOutOff[EIo.Y_DRY_BTM_CLEANER_WATER] = false;
            _map[EIoUnitID.PICKER2_BTM_WATER].Set(false);


            
            // Dryer Swing Blower
            _map[EIoUnitID.DRYER_SWING_BLOWER] = new IoUnit(EIoUnitID.DRYER_SWING_BLOWER);
            _map[EIoUnitID.DRYER_SWING_BLOWER].Name = "Dryer Swing Blower";
            _map[EIoUnitID.DRYER_SWING_BLOWER].dicInOn[EIo.Y_DRY_SWING_BLOWER_ON] = true;
            _map[EIoUnitID.DRYER_SWING_BLOWER].dicInOn[EIo.Y_DRY_SWING_BLOWER_OFF] = false;
            _map[EIoUnitID.DRYER_SWING_BLOWER].dicInOff[EIo.Y_DRY_SWING_BLOWER_ON] = false;
            _map[EIoUnitID.DRYER_SWING_BLOWER].dicInOff[EIo.Y_DRY_SWING_BLOWER_OFF] = true;

            _map[EIoUnitID.DRYER_SWING_BLOWER].dicOutOn[EIo.Y_DRY_SWING_BLOWER_ON] = true;
            _map[EIoUnitID.DRYER_SWING_BLOWER].dicOutOn[EIo.Y_DRY_SWING_BLOWER_OFF] = false;
            _map[EIoUnitID.DRYER_SWING_BLOWER].dicOutOff[EIo.Y_DRY_SWING_BLOWER_ON] = false;
            _map[EIoUnitID.DRYER_SWING_BLOWER].dicOutOff[EIo.Y_DRY_SWING_BLOWER_OFF] = true;
            _map[EIoUnitID.DRYER_SWING_BLOWER].Set(false);


            // Dryer Swing Water
            // Water Flow sensor는 없다.
            _map[EIoUnitID.DRYER_SWING_WATER] = new IoUnit(EIoUnitID.DRYER_SWING_WATER);
            _map[EIoUnitID.DRYER_SWING_WATER].Name = "Dryer Swing Water";
            _map[EIoUnitID.DRYER_SWING_WATER].dicInOn[EIo.Y_DRY_SWING_WATER_ON] = true;
            _map[EIoUnitID.DRYER_SWING_WATER].dicInOff[EIo.Y_DRY_SWING_WATER_ON] = false;
                  
            _map[EIoUnitID.DRYER_SWING_WATER].dicOutOn[EIo.Y_DRY_SWING_WATER_ON] = true;
            _map[EIoUnitID.DRYER_SWING_WATER].dicOutOff[EIo.Y_DRY_SWING_WATER_ON] = false;
            _map[EIoUnitID.DRYER_SWING_WATER].Set(false);


            // Dryer Bottom Blower
            _map[EIoUnitID.DRYER_BTM_BLOWER] = new IoUnit(EIoUnitID.DRYER_BTM_BLOWER);
            _map[EIoUnitID.DRYER_BTM_BLOWER].Name = "Dryer Bottom Blower";
            _map[EIoUnitID.DRYER_BTM_BLOWER].dicInOn[EIo.Y_DRY_BTM_AIR_CLEANING_ON] = true;
            _map[EIoUnitID.DRYER_BTM_BLOWER].dicInOn[EIo.Y_DRY_BTM_AIR_CLEANING_OFF] = false;
            _map[EIoUnitID.DRYER_BTM_BLOWER].dicInOff[EIo.Y_DRY_BTM_AIR_CLEANING_ON] = false;
            _map[EIoUnitID.DRYER_BTM_BLOWER].dicInOff[EIo.Y_DRY_BTM_AIR_CLEANING_OFF] = true;

            _map[EIoUnitID.DRYER_BTM_BLOWER].dicOutOn[EIo.Y_DRY_BTM_AIR_CLEANING_ON] = true;
            _map[EIoUnitID.DRYER_BTM_BLOWER].dicOutOn[EIo.Y_DRY_BTM_AIR_CLEANING_OFF] = false;
            _map[EIoUnitID.DRYER_BTM_BLOWER].dicOutOff[EIo.Y_DRY_BTM_AIR_CLEANING_ON] = false;
            _map[EIoUnitID.DRYER_BTM_BLOWER].dicOutOff[EIo.Y_DRY_BTM_AIR_CLEANING_OFF] = true;
            _map[EIoUnitID.DRYER_BTM_BLOWER].Set(false);


            // Dryer Pickup Guide 
            _map[EIoUnitID.DRYER_GUIDE] = new IoUnit(EIoUnitID.DRYER_GUIDE);
            _map[EIoUnitID.DRYER_GUIDE].Name = "Dryer Pickup Guide Open";
            _map[EIoUnitID.DRYER_GUIDE].dicInOn[EIo.X_DRY_GUIDE_L_OPEN] = true;
            _map[EIoUnitID.DRYER_GUIDE].dicInOn[EIo.X_DRY_GUIDE_L_CLOSE] = false;
            _map[EIoUnitID.DRYER_GUIDE].dicInOn[EIo.X_DRY_GUIDE_R_OPEN] = true;
            _map[EIoUnitID.DRYER_GUIDE].dicInOn[EIo.X_DRY_GUIDE_R_CLOSE] = false;
            _map[EIoUnitID.DRYER_GUIDE].dicInOff[EIo.X_DRY_GUIDE_L_OPEN] = false;
            _map[EIoUnitID.DRYER_GUIDE].dicInOff[EIo.X_DRY_GUIDE_L_CLOSE] = true;
            _map[EIoUnitID.DRYER_GUIDE].dicInOff[EIo.X_DRY_GUIDE_R_OPEN] = false;
            _map[EIoUnitID.DRYER_GUIDE].dicInOff[EIo.X_DRY_GUIDE_R_CLOSE] = true;

            _map[EIoUnitID.DRYER_GUIDE].dicOutOn[EIo.Y_DRY_PICKUP_GUIDE_ON] = true;
            _map[EIoUnitID.DRYER_GUIDE].dicOutOn[EIo.Y_DRY_PICKUP_GUIDE_OFF] = false;
            _map[EIoUnitID.DRYER_GUIDE].dicOutOff[EIo.Y_DRY_PICKUP_GUIDE_ON] = false;
            _map[EIoUnitID.DRYER_GUIDE].dicOutOff[EIo.Y_DRY_PICKUP_GUIDE_OFF] = true;


            _map[EIoUnitID.DRYER_GUIDE].Set(false);


            // Dryer Shutter Close/ Open
            _map[EIoUnitID.DRYER_SHUTTER] = new IoUnit(EIoUnitID.DRYER_SHUTTER);
            _map[EIoUnitID.DRYER_SHUTTER].Name = "Dryer Pickup Guide Open";
            _map[EIoUnitID.DRYER_SHUTTER].dicInOn[EIo.X_DRY_SHUTTER_L_OPEN] = true;
            _map[EIoUnitID.DRYER_SHUTTER].dicInOn[EIo.X_DRY_SHUTTER_L_CLOSE] = false;
            _map[EIoUnitID.DRYER_SHUTTER].dicInOn[EIo.X_DRY_SHUTTER_R_OPEN] = true;
            _map[EIoUnitID.DRYER_SHUTTER].dicInOn[EIo.X_DRY_SHUTTER_R_CLOSE] = false;
            _map[EIoUnitID.DRYER_SHUTTER].dicInOff[EIo.X_DRY_SHUTTER_L_OPEN] = false;
            _map[EIoUnitID.DRYER_SHUTTER].dicInOff[EIo.X_DRY_SHUTTER_L_CLOSE] = true;
            _map[EIoUnitID.DRYER_SHUTTER].dicInOff[EIo.X_DRY_SHUTTER_R_OPEN] = false;
            _map[EIoUnitID.DRYER_SHUTTER].dicInOff[EIo.X_DRY_SHUTTER_R_CLOSE] = true;

            _map[EIoUnitID.DRYER_SHUTTER].dicOutOn[EIo.Y_DRY_SHUTTER_L_ON] = true;
            _map[EIoUnitID.DRYER_SHUTTER].dicOutOn[EIo.Y_DRY_SHUTTER_L_OFF] = false;
            _map[EIoUnitID.DRYER_SHUTTER].dicOutOn[EIo.Y_DRY_SHUTTER_R_ON] = true;
            _map[EIoUnitID.DRYER_SHUTTER].dicOutOn[EIo.Y_DRY_SHUTTER_R_OFF] = false;
            _map[EIoUnitID.DRYER_SHUTTER].dicOutOff[EIo.Y_DRY_SHUTTER_L_ON] = false;
            _map[EIoUnitID.DRYER_SHUTTER].dicOutOff[EIo.Y_DRY_SHUTTER_L_OFF] = true;
            _map[EIoUnitID.DRYER_SHUTTER].dicOutOff[EIo.Y_DRY_SHUTTER_R_ON] = false;
            _map[EIoUnitID.DRYER_SHUTTER].dicOutOff[EIo.Y_DRY_SHUTTER_R_OFF] = true;

            _map[EIoUnitID.DRYER_SHUTTER]._OnError = EErr.DRYER_SHUTTER_OPEN_ERROR;           // Dryer Shutter Open 실패
            _map[EIoUnitID.DRYER_SHUTTER]._OffError = EErr.DRYER_SHUTTER_CLOSE_ERROR;          // Dryer Shutter Close 실패
            _map[EIoUnitID.DRYER_SHUTTER].Set(false);


            // Stage 1 탑크리너 다운
            _map[EIoUnitID.TCLEANER1_DOWN] = new IoUnit(EIoUnitID.TCLEANER1_DOWN);
            _map[EIoUnitID.TCLEANER1_DOWN].Name = "Stage 1 Top Cleaner Down";
            _map[EIoUnitID.TCLEANER1_DOWN].dicInOn[EIo.X_STAGE1_TOP_CLEANER_DOWN] = true;
            _map[EIoUnitID.TCLEANER1_DOWN].dicInOn[EIo.X_STAGE1_TOP_CLEANER_UP] = false;
            _map[EIoUnitID.TCLEANER1_DOWN].dicInOff[EIo.X_STAGE1_TOP_CLEANER_DOWN] = false;
            _map[EIoUnitID.TCLEANER1_DOWN].dicInOff[EIo.X_STAGE1_TOP_CLEANER_UP] = true;
            _map[EIoUnitID.TCLEANER1_DOWN].dicOutOn[EIo.Y_STAGE1_TOP_CLEAN_DOWN] = true;
            _map[EIoUnitID.TCLEANER1_DOWN].dicOutOn[EIo.Y_STAGE1_TOP_CLEAN_UP] = false;
            _map[EIoUnitID.TCLEANER1_DOWN].dicOutOff[EIo.Y_STAGE1_TOP_CLEAN_DOWN] = false;
            _map[EIoUnitID.TCLEANER1_DOWN].dicOutOff[EIo.Y_STAGE1_TOP_CLEAN_UP] = true;
            _map[EIoUnitID.TCLEANER1_DOWN]._OnError = EErr.STAGE1_TOPCLEANER_ERROR;           // Stage 1 Top Cleaner Down Error
            _map[EIoUnitID.TCLEANER1_DOWN]._OffError = EErr.STAGE1_TOPCLEANER_ERROR;          // Stage 1 Top Cleaner Up Error
            _map[EIoUnitID.TCLEANER1_DOWN].Set(false);


            // Stage 2 탑크리너 다운
            _map[EIoUnitID.TCLEANER2_DOWN] = new IoUnit(EIoUnitID.TCLEANER2_DOWN);
            _map[EIoUnitID.TCLEANER2_DOWN].Name = "Stage 2 Top Cleaner Down";
            _map[EIoUnitID.TCLEANER2_DOWN].dicInOn[EIo.X_STAGE2_TOP_CLEANER_DOWN] = true;
            _map[EIoUnitID.TCLEANER2_DOWN].dicInOn[EIo.X_STAGE2_TOP_CLEANER_UP] = false;
            _map[EIoUnitID.TCLEANER2_DOWN].dicInOff[EIo.X_STAGE2_TOP_CLEANER_DOWN] = false;
            _map[EIoUnitID.TCLEANER2_DOWN].dicInOff[EIo.X_STAGE2_TOP_CLEANER_UP] = true;
            _map[EIoUnitID.TCLEANER2_DOWN].dicOutOn[EIo.Y_STAGE2_TOP_CLEAN_DOWN] = true;
            _map[EIoUnitID.TCLEANER2_DOWN].dicOutOn[EIo.Y_STAGE2_TOP_CLEAN_UP] = false;
            _map[EIoUnitID.TCLEANER2_DOWN].dicOutOff[EIo.Y_STAGE2_TOP_CLEAN_DOWN] = false;
            _map[EIoUnitID.TCLEANER2_DOWN].dicOutOff[EIo.Y_STAGE2_TOP_CLEAN_UP] = true;
            _map[EIoUnitID.TCLEANER2_DOWN]._OnError = EErr.STAGE2_TOPCLEANER_ERROR;           // Stage 1 Top Cleaner Down Error
            _map[EIoUnitID.TCLEANER2_DOWN]._OffError = EErr.STAGE2_TOPCLEANER_ERROR;          // Stage 1 Top Cleaner Up Error
            _map[EIoUnitID.TCLEANER2_DOWN].Set(false);


            // Stage 1 탑크리너 스폰지 워터
            _map[EIoUnitID.TCLEANER1_SPONGE] = new IoUnit(EIoUnitID.TCLEANER1_SPONGE);
            _map[EIoUnitID.TCLEANER1_SPONGE].Name = "Stage 1 Top Cleaner Sponge Water";
            _map[EIoUnitID.TCLEANER1_SPONGE].dicInOn[EIo.X_STAGE1_TOP_CLEANER_FLOW] = true;
            _map[EIoUnitID.TCLEANER1_SPONGE].dicInOff[EIo.X_STAGE1_TOP_CLEANER_FLOW] = false;
            _map[EIoUnitID.TCLEANER1_SPONGE].dicOutOn[EIo.Y_STAGE1_TOP_CLEAN_SPONGE1] = true;
            _map[EIoUnitID.TCLEANER1_SPONGE].dicOutOff[EIo.Y_STAGE1_TOP_CLEAN_SPONGE1] = false;
            _map[EIoUnitID.TCLEANER1_SPONGE].Set(false);

            // Stage 2 탑크리너 스폰지 워터
            _map[EIoUnitID.TCLEANER2_SPONGE] = new IoUnit(EIoUnitID.TCLEANER2_SPONGE);
            _map[EIoUnitID.TCLEANER2_SPONGE].Name = "Stage 2 Top Cleaner Sponge Water";
            _map[EIoUnitID.TCLEANER2_SPONGE].dicInOn[EIo.X_STAGE2_TOP_CLEANER_FLOW] = true;
            _map[EIoUnitID.TCLEANER2_SPONGE].dicInOff[EIo.X_STAGE2_TOP_CLEANER_FLOW] = false;
            _map[EIoUnitID.TCLEANER2_SPONGE].dicOutOn[EIo.Y_STAGE2_TOP_CLEAN_SPONGE1] = true;
            _map[EIoUnitID.TCLEANER2_SPONGE].dicOutOff[EIo.Y_STAGE2_TOP_CLEAN_SPONGE1] = false;
            _map[EIoUnitID.TCLEANER2_SPONGE].Set(false);


            // Stage 1 탑크리너 워터 나이프
            _map[EIoUnitID.TCLEANER1_WKNIFE] = new IoUnit(EIoUnitID.TCLEANER1_WKNIFE);
            _map[EIoUnitID.TCLEANER1_WKNIFE].Name = "Stage 1 Top Cleaner Water Knife";
            _map[EIoUnitID.TCLEANER1_WKNIFE].dicInOn[EIo.X_STAGE1_TOP_CLEANER_FLOW] = true;
            _map[EIoUnitID.TCLEANER1_WKNIFE].dicInOff[EIo.X_STAGE1_TOP_CLEANER_FLOW] = false;
            _map[EIoUnitID.TCLEANER1_WKNIFE].dicOutOn[EIo.Y_STAGE1_TOP_CLEAN_NOZZLE1] = true;
            _map[EIoUnitID.TCLEANER1_WKNIFE].dicOutOff[EIo.Y_STAGE1_TOP_CLEAN_NOZZLE1] = false;
            _map[EIoUnitID.TCLEANER1_WKNIFE].Set(false);


            // Stage 2 탑크리너 워터 나이프
            _map[EIoUnitID.TCLEANER2_WKNIFE] = new IoUnit(EIoUnitID.TCLEANER2_WKNIFE);
            _map[EIoUnitID.TCLEANER2_WKNIFE].Name = "Stage 2 Top Cleaner Water Knife";
            _map[EIoUnitID.TCLEANER2_WKNIFE].dicInOn[EIo.X_STAGE2_TOP_CLEANER_FLOW] = true;
            _map[EIoUnitID.TCLEANER2_WKNIFE].dicInOff[EIo.X_STAGE2_TOP_CLEANER_FLOW] = false;
            _map[EIoUnitID.TCLEANER2_WKNIFE].dicOutOn[EIo.Y_STAGE2_TOP_CLEAN_NOZZLE1] = true;
            _map[EIoUnitID.TCLEANER2_WKNIFE].dicOutOff[EIo.Y_STAGE2_TOP_CLEAN_NOZZLE1] = false;
            _map[EIoUnitID.TCLEANER2_WKNIFE].Set(false);


            // Stage 1 탑크리너 에어 나이프
            _map[EIoUnitID.TCLEANER1_AKNIFE] = new IoUnit(EIoUnitID.TCLEANER1_AKNIFE);
            _map[EIoUnitID.TCLEANER1_AKNIFE].Name = "Stage 1 Top Cleaner Air Knife";
            _map[EIoUnitID.TCLEANER1_AKNIFE].dicOutOn[EIo.Y_STAGE1_TOP_CLEAN_AIR_ON] = true;
            _map[EIoUnitID.TCLEANER1_AKNIFE].dicOutOn[EIo.Y_STAGE1_TOP_CLEAN_AIR_OFF] = false;
            _map[EIoUnitID.TCLEANER1_AKNIFE].dicOutOff[EIo.Y_STAGE1_TOP_CLEAN_AIR_ON] = false;
            _map[EIoUnitID.TCLEANER1_AKNIFE].dicOutOff[EIo.Y_STAGE1_TOP_CLEAN_AIR_OFF] = true;
            _map[EIoUnitID.TCLEANER1_AKNIFE].Set(false);

            // Stage 2 탑크리너 에어 나이프
            _map[EIoUnitID.TCLEANER2_AKNIFE] = new IoUnit(EIoUnitID.TCLEANER2_AKNIFE);
            _map[EIoUnitID.TCLEANER2_AKNIFE].Name = "Stage 2 Top Cleaner Air Knife";
            _map[EIoUnitID.TCLEANER2_AKNIFE].dicOutOn[EIo.Y_STAGE2_TOP_CLEAN_AIR_ON] = true;
            _map[EIoUnitID.TCLEANER2_AKNIFE].dicOutOn[EIo.Y_STAGE2_TOP_CLEAN_AIR_OFF] = false;
            _map[EIoUnitID.TCLEANER2_AKNIFE].dicOutOff[EIo.Y_STAGE2_TOP_CLEAN_AIR_ON] = false;
            _map[EIoUnitID.TCLEANER2_AKNIFE].dicOutOff[EIo.Y_STAGE2_TOP_CLEAN_AIR_OFF] = true;
            _map[EIoUnitID.TCLEANER2_AKNIFE].Set(false);


            // Stage 1 스핀들 냉각수
            _map[EIoUnitID.SPINDLE1_COOLANT] = new IoUnit(EIoUnitID.SPINDLE1_COOLANT);
            _map[EIoUnitID.SPINDLE1_COOLANT].Name = "Stage 1 Spindle Coolant";
            _map[EIoUnitID.SPINDLE1_COOLANT].dicInOn[EIo.X_STAGE1_SPINDLE_PCW_FLOW] = true;
            _map[EIoUnitID.SPINDLE1_COOLANT].dicInOff[EIo.X_STAGE1_SPINDLE_PCW_FLOW] = false;
            _map[EIoUnitID.SPINDLE1_COOLANT].dicOutOn[EIo.Y_STAGE1_SPINDLE_PCW_IN] = true;
            _map[EIoUnitID.SPINDLE1_COOLANT].dicOutOn[EIo.Y_STAGE1_SPINDLE_PCW_OUT] = true;
            _map[EIoUnitID.SPINDLE1_COOLANT].dicOutOff[EIo.Y_STAGE1_SPINDLE_PCW_IN] = false;
            _map[EIoUnitID.SPINDLE1_COOLANT].dicOutOff[EIo.Y_STAGE1_SPINDLE_PCW_OUT] = false;
            _map[EIoUnitID.SPINDLE1_COOLANT].Set(true);


            // Stage 2 스핀들 냉각수
            _map[EIoUnitID.SPINDLE2_COOLANT] = new IoUnit(EIoUnitID.SPINDLE2_COOLANT);
            _map[EIoUnitID.SPINDLE2_COOLANT].Name = "Stage 2 Spindle Coolant";
            _map[EIoUnitID.SPINDLE2_COOLANT].dicInOn[EIo.X_STAGE2_SPINDLE_PCW_FLOW] = true;
            _map[EIoUnitID.SPINDLE2_COOLANT].dicInOff[EIo.X_STAGE2_SPINDLE_PCW_FLOW] = false;
            _map[EIoUnitID.SPINDLE2_COOLANT].dicOutOn[EIo.Y_STAGE2_SPINDLE_PCW_IN] = true;
            _map[EIoUnitID.SPINDLE2_COOLANT].dicOutOn[EIo.Y_STAGE2_SPINDLE_PCW_OUT] = true;
            _map[EIoUnitID.SPINDLE2_COOLANT].dicOutOff[EIo.Y_STAGE2_SPINDLE_PCW_IN] = false;
            _map[EIoUnitID.SPINDLE2_COOLANT].dicOutOff[EIo.Y_STAGE2_SPINDLE_PCW_OUT] = false;
            _map[EIoUnitID.SPINDLE2_COOLANT].Set(true);


            // Stage 1 스핀들 워터
            _map[EIoUnitID.SPINDLE1_WATER] = new IoUnit(EIoUnitID.SPINDLE1_WATER);
            _map[EIoUnitID.SPINDLE1_WATER].Name = "Stage 1 Spindle Water";
            _map[EIoUnitID.SPINDLE1_WATER].dicInOn[EIo.X_STAGE1_SPINDLE_WATER_FLOW] = true;
            _map[EIoUnitID.SPINDLE1_WATER].dicInOff[EIo.X_STAGE1_SPINDLE_WATER_FLOW] = false;
            _map[EIoUnitID.SPINDLE1_WATER].dicOutOn[EIo.Y_STAGE1_SPINDLE_WATER] = true;
            _map[EIoUnitID.SPINDLE1_WATER].dicOutOn[EIo.Y_STAGE1_SPINDLE_BLOWER_ON] = true;
            _map[EIoUnitID.SPINDLE1_WATER].dicOutOn[EIo.Y_STAGE1_SPINDLE_BLOWER_OFF] = false;
            _map[EIoUnitID.SPINDLE1_WATER].dicOutOff[EIo.Y_STAGE1_SPINDLE_WATER] = false;
            _map[EIoUnitID.SPINDLE1_WATER].dicOutOff[EIo.Y_STAGE1_SPINDLE_BLOWER_ON] = false;
            _map[EIoUnitID.SPINDLE1_WATER].dicOutOff[EIo.Y_STAGE1_SPINDLE_BLOWER_OFF] = true;
            _map[EIoUnitID.SPINDLE1_WATER].Set(false);


            // Stage 2 스핀들 워터
            _map[EIoUnitID.SPINDLE2_WATER] = new IoUnit(EIoUnitID.SPINDLE2_WATER);
            _map[EIoUnitID.SPINDLE2_WATER].Name = "Stage 2 Spindle Water";
            _map[EIoUnitID.SPINDLE2_WATER].dicInOn[EIo.X_STAGE2_SPINDLE_WATER_FLOW] = true;
            _map[EIoUnitID.SPINDLE2_WATER].dicInOff[EIo.X_STAGE2_SPINDLE_WATER_FLOW] = false;
            _map[EIoUnitID.SPINDLE2_WATER].dicOutOn[EIo.Y_STAGE2_SPINDLE_WATER] = true;
            _map[EIoUnitID.SPINDLE2_WATER].dicOutOn[EIo.Y_STAGE2_SPINDLE_BLOWER_ON] = true;
            _map[EIoUnitID.SPINDLE2_WATER].dicOutOn[EIo.Y_STAGE2_SPINDLE_BLOWER_OFF] = false;
            _map[EIoUnitID.SPINDLE2_WATER].dicOutOff[EIo.Y_STAGE2_SPINDLE_WATER] = false;
            _map[EIoUnitID.SPINDLE2_WATER].dicOutOff[EIo.Y_STAGE2_SPINDLE_BLOWER_ON] = false;
            _map[EIoUnitID.SPINDLE2_WATER].dicOutOff[EIo.Y_STAGE2_SPINDLE_BLOWER_OFF] = true;
            _map[EIoUnitID.SPINDLE2_WATER].Set(false);


            // Stage 1 그라인딩 워터 (사이드워터)
            _map[EIoUnitID.GRINDING1_WATER] = new IoUnit(EIoUnitID.GRINDING1_WATER);
            _map[EIoUnitID.GRINDING1_WATER].Name = "Stage 1 Grinding Water";
            _map[EIoUnitID.GRINDING1_WATER].dicInOn[EIo.X_STAGE1_GRINDING_WATER_FLOW] = true;
            _map[EIoUnitID.GRINDING1_WATER].dicInOff[EIo.X_STAGE1_GRINDING_WATER_FLOW] = false;
            _map[EIoUnitID.GRINDING1_WATER].dicOutOn[EIo.Y_STAGE1_GRINDING_WATER] = true;
            _map[EIoUnitID.GRINDING1_WATER].dicOutOn[EIo.Y_STAGE1_LWATER_AIR_MIX_ON] = true;
            _map[EIoUnitID.GRINDING1_WATER].dicOutOn[EIo.Y_STAGE1_LWATER_AIR_MIX_OFF] = false;
            _map[EIoUnitID.GRINDING1_WATER].dicOutOn[EIo.Y_STAGE1_RWATER_AIR_MIX_ON] = true;
            _map[EIoUnitID.GRINDING1_WATER].dicOutOn[EIo.Y_STAGE1_RWATER_AIR_MIX_OFF] = false;
            _map[EIoUnitID.GRINDING1_WATER].dicOutOff[EIo.Y_STAGE1_GRINDING_WATER] = false;
            _map[EIoUnitID.GRINDING1_WATER].dicOutOff[EIo.Y_STAGE1_LWATER_AIR_MIX_ON] = false;
            _map[EIoUnitID.GRINDING1_WATER].dicOutOff[EIo.Y_STAGE1_LWATER_AIR_MIX_OFF] = true;
            _map[EIoUnitID.GRINDING1_WATER].dicOutOff[EIo.Y_STAGE1_RWATER_AIR_MIX_ON] = false;
            _map[EIoUnitID.GRINDING1_WATER].dicOutOff[EIo.Y_STAGE1_RWATER_AIR_MIX_OFF] = true;
            _map[EIoUnitID.GRINDING1_WATER].Set(false);


            // Stage 2 그라인딩 워터 (사이드워터)
            _map[EIoUnitID.GRINDING2_WATER] = new IoUnit(EIoUnitID.GRINDING2_WATER);
            _map[EIoUnitID.GRINDING2_WATER].Name = "Stage 2 Grinding Water";
            _map[EIoUnitID.GRINDING2_WATER].dicInOn[EIo.X_STAGE2_GRINDING_WATER_FLOW] = true;
            _map[EIoUnitID.GRINDING2_WATER].dicInOff[EIo.X_STAGE2_GRINDING_WATER_FLOW] = false;
            _map[EIoUnitID.GRINDING2_WATER].dicOutOn[EIo.Y_STAGE2_GRINDING_WATER] = true;
            _map[EIoUnitID.GRINDING2_WATER].dicOutOn[EIo.Y_STAGE2_LWATER_AIR_MIX_ON] = true;
            _map[EIoUnitID.GRINDING2_WATER].dicOutOn[EIo.Y_STAGE2_LWATER_AIR_MIX_OFF] = false;
            _map[EIoUnitID.GRINDING2_WATER].dicOutOn[EIo.Y_STAGE2_RWATER_AIR_MIX_ON] = true;
            _map[EIoUnitID.GRINDING2_WATER].dicOutOn[EIo.Y_STAGE2_RWATER_AIR_MIX_OFF] = false;
            _map[EIoUnitID.GRINDING2_WATER].dicOutOff[EIo.Y_STAGE2_GRINDING_WATER] = false;
            _map[EIoUnitID.GRINDING2_WATER].dicOutOff[EIo.Y_STAGE2_LWATER_AIR_MIX_ON] = false;
            _map[EIoUnitID.GRINDING2_WATER].dicOutOff[EIo.Y_STAGE2_LWATER_AIR_MIX_OFF] = true;
            _map[EIoUnitID.GRINDING2_WATER].dicOutOff[EIo.Y_STAGE2_RWATER_AIR_MIX_ON] = false;
            _map[EIoUnitID.GRINDING2_WATER].dicOutOff[EIo.Y_STAGE2_RWATER_AIR_MIX_OFF] = true;
            _map[EIoUnitID.GRINDING2_WATER].Set(false);


            // Stage 1 휠 크리너 
            _map[EIoUnitID.WHEEL1_CLEANER] = new IoUnit(EIoUnitID.WHEEL1_CLEANER);
            _map[EIoUnitID.WHEEL1_CLEANER].Name = "Stage 1 Wheel Cleaner";
            _map[EIoUnitID.WHEEL1_CLEANER].dicInOn[EIo.X_STAGE1_WHEEL_CLEAN_WATER_FLOW] = true;
            _map[EIoUnitID.WHEEL1_CLEANER].dicInOff[EIo.X_STAGE1_WHEEL_CLEAN_WATER_FLOW] = false;
            _map[EIoUnitID.WHEEL1_CLEANER].dicOutOn[EIo.Y_STAGE1_WHEEL_CLEAN_WATER] = true;
            _map[EIoUnitID.WHEEL1_CLEANER].dicOutOff[EIo.Y_STAGE1_WHEEL_CLEAN_WATER] = false;
            _map[EIoUnitID.WHEEL1_CLEANER].Set(false);


            // Stage 2 휠 크리너 
            _map[EIoUnitID.WHEEL2_CLEANER] = new IoUnit(EIoUnitID.WHEEL2_CLEANER);
            _map[EIoUnitID.WHEEL2_CLEANER].Name = "Stage 2 Wheel Cleaner";
            _map[EIoUnitID.WHEEL2_CLEANER].dicInOn[EIo.X_STAGE2_WHEEL_CLEAN_WATER_FLOW] = true;
            _map[EIoUnitID.WHEEL2_CLEANER].dicInOff[EIo.X_STAGE2_WHEEL_CLEAN_WATER_FLOW] = false;
            _map[EIoUnitID.WHEEL2_CLEANER].dicOutOn[EIo.Y_STAGE2_WHEEL_CLEAN_WATER] = true;
            _map[EIoUnitID.WHEEL2_CLEANER].dicOutOff[EIo.Y_STAGE2_WHEEL_CLEAN_WATER] = false;
            _map[EIoUnitID.WHEEL2_CLEANER].Set(false);


            // Stage 1 테이블 워터
            _map[EIoUnitID.TABLE1_WATER] = new IoUnit(EIoUnitID.TABLE1_WATER);
            _map[EIoUnitID.TABLE1_WATER].Name = "Stage 1 Table Water";
            _map[EIoUnitID.TABLE1_WATER].dicInOn[EIo.X_STAGE1_TABLE_CLEAN_FLOW] = true;
            _map[EIoUnitID.TABLE1_WATER].dicInOff[EIo.X_STAGE1_TABLE_CLEAN_FLOW] = false;
            _map[EIoUnitID.TABLE1_WATER].dicOutOn[EIo.Y_STAGE1_TABLE_VACUUM_ON] = false;
            _map[EIoUnitID.TABLE1_WATER].dicOutOn[EIo.Y_STAGE1_TABLE_VACUUM_OFF] = true;
            _map[EIoUnitID.TABLE1_WATER].dicOutOn[EIo.Y_STAGE1_TABLE_VAC_BREAK] = false;
            _map[EIoUnitID.TABLE1_WATER].dicOutOn[EIo.Y_STAGE1_TABLE_CLEAN_WATER] = true;
            _map[EIoUnitID.TABLE1_WATER].dicOutOff[EIo.Y_STAGE1_TABLE_CLEAN_WATER] = false;
            _map[EIoUnitID.TABLE1_WATER].Set(false);


            // Stage 2 테이블 워터
            _map[EIoUnitID.TABLE2_WATER] = new IoUnit(EIoUnitID.TABLE2_WATER);
            _map[EIoUnitID.TABLE2_WATER].Name = "Stage 2 Table Water";
            _map[EIoUnitID.TABLE2_WATER].dicInOn[EIo.X_STAGE2_TABLE_CLEAN_FLOW] = true;
            _map[EIoUnitID.TABLE2_WATER].dicInOff[EIo.X_STAGE2_TABLE_CLEAN_FLOW] = false;
            _map[EIoUnitID.TABLE2_WATER].dicOutOn[EIo.Y_STAGE2_TABLE_VACUUM_ON] = false;
            _map[EIoUnitID.TABLE2_WATER].dicOutOn[EIo.Y_STAGE2_TABLE_VACUUM_OFF] = true;
            _map[EIoUnitID.TABLE2_WATER].dicOutOn[EIo.Y_STAGE2_TABLE_VAC_BREAK] = false;
            _map[EIoUnitID.TABLE2_WATER].dicOutOn[EIo.Y_STAGE2_TABLE_CLEAN_WATER] = true;
            _map[EIoUnitID.TABLE2_WATER].dicOutOff[EIo.Y_STAGE2_TABLE_CLEAN_WATER] = false;
            _map[EIoUnitID.TABLE2_WATER].Set(false);


            // Stage 1 테이블 이젝트
            _map[EIoUnitID.TABLE1_EJECT] = new IoUnit(EIoUnitID.TABLE1_EJECT);
            _map[EIoUnitID.TABLE1_EJECT].Name = "Stage 1 Table Ejector";
            _map[EIoUnitID.TABLE1_EJECT].dicInOn[EIo.X_STAGE1_TABLE_VAC_VALVE_ON] = false;
            _map[EIoUnitID.TABLE1_EJECT].dicInOn[EIo.X_STAGE1_TABLE_VACUUM] = false;
            _map[EIoUnitID.TABLE1_EJECT].dicInOn[EIo.Y_STAGE1_TABLE_VAC_BREAK] = true;
            _map[EIoUnitID.TABLE1_EJECT].dicInOff[EIo.Y_STAGE1_TABLE_VAC_BREAK] = false;

            _map[EIoUnitID.TABLE1_WATER].dicOutOn[EIo.Y_STAGE1_TABLE_VACUUM_ON] = false;
            _map[EIoUnitID.TABLE1_WATER].dicOutOn[EIo.Y_STAGE1_TABLE_VACUUM_OFF] = true;
            _map[EIoUnitID.TABLE1_EJECT].dicOutOn[EIo.Y_STAGE1_TABLE_CLEAN_WATER] = false;
            _map[EIoUnitID.TABLE1_EJECT].dicOutOn[EIo.Y_STAGE1_TABLE_VAC_BREAK] = true;
            _map[EIoUnitID.TABLE1_EJECT].dicOutOff[EIo.Y_STAGE1_TABLE_VAC_BREAK] = false;
            _map[EIoUnitID.TABLE1_EJECT].Set(false);


            // Stage 2 테이블 이젝트
            _map[EIoUnitID.TABLE2_EJECT] = new IoUnit(EIoUnitID.TABLE2_EJECT);
            _map[EIoUnitID.TABLE2_EJECT].Name = "Stage 2 Table Ejector";
            _map[EIoUnitID.TABLE2_EJECT].dicInOn[EIo.X_STAGE2_TABLE_VAC_VALVE_ON] = false;
            _map[EIoUnitID.TABLE2_EJECT].dicInOn[EIo.X_STAGE2_TABLE_VACUUM] = false;
            _map[EIoUnitID.TABLE2_EJECT].dicInOn[EIo.Y_STAGE2_TABLE_VAC_BREAK] = true;
            _map[EIoUnitID.TABLE2_EJECT].dicInOff[EIo.Y_STAGE2_TABLE_VAC_BREAK] = false;
                                
            _map[EIoUnitID.TABLE2_WATER].dicOutOn[EIo.Y_STAGE2_TABLE_VACUUM_ON] = false;
            _map[EIoUnitID.TABLE2_WATER].dicOutOn[EIo.Y_STAGE2_TABLE_VACUUM_OFF] = true;
            _map[EIoUnitID.TABLE2_EJECT].dicOutOn[EIo.Y_STAGE2_TABLE_CLEAN_WATER] = false;
            _map[EIoUnitID.TABLE2_EJECT].dicOutOn[EIo.Y_STAGE2_TABLE_VAC_BREAK] = true;
            _map[EIoUnitID.TABLE2_EJECT].dicOutOff[EIo.Y_STAGE2_TABLE_VAC_BREAK] = false;
            _map[EIoUnitID.TABLE2_EJECT].Set(false);


            // Stage 1 테이블 버큠 
            _map[EIoUnitID.TABLE1_VACCUM] = new IoUnit(EIoUnitID.TABLE1_VACCUM);
            _map[EIoUnitID.TABLE1_VACCUM].Name = "Stage 1 Table Vacuum";
            _map[EIoUnitID.TABLE1_VACCUM].dicInOn[EIo.X_STAGE1_TABLE_VACUUM] = true;
            _map[EIoUnitID.TABLE1_VACCUM].dicInOn[EIo.X_MAIN_PUMP1_RUN] = true;
            _map[EIoUnitID.TABLE1_VACCUM].dicInOn[EIo.X_STAGE1_TABLE_VAC_VALVE_ON] = true;
            _map[EIoUnitID.TABLE1_VACCUM].dicInOn[EIo.X_STAGE1_TABLE_VAC_VALVE_OFF] = false;
            _map[EIoUnitID.TABLE1_VACCUM].dicInOff[EIo.X_STAGE1_TABLE_VAC_VALVE_ON] = false;
            _map[EIoUnitID.TABLE1_VACCUM].dicInOff[EIo.X_STAGE1_TABLE_VAC_VALVE_OFF] = true;

            _map[EIoUnitID.TABLE1_VACCUM].dicOutOn[EIo.Y_MAIN_PUMP1_RUN] = true;
            _map[EIoUnitID.TABLE1_VACCUM].dicOutOn[EIo.Y_STAGE1_TABLE_VAC_BREAK] = false;
            _map[EIoUnitID.TABLE1_VACCUM].dicOutOn[EIo.Y_STAGE1_TABLE_CLEAN_WATER] = false;
            _map[EIoUnitID.TABLE1_VACCUM].dicOutOn[EIo.Y_STAGE1_TABLE_VACUUM_ON] = true;
            _map[EIoUnitID.TABLE1_VACCUM].dicOutOn[EIo.Y_STAGE1_TABLE_VACUUM_OFF] = false;
            _map[EIoUnitID.TABLE1_VACCUM].dicOutOff[EIo.Y_STAGE1_TABLE_VACUUM_ON] = false;
            _map[EIoUnitID.TABLE1_VACCUM].dicOutOff[EIo.Y_STAGE1_TABLE_VACUUM_OFF] = true;


            // Stage 2 테이블 버큠 
            _map[EIoUnitID.TABLE2_VACCUM] = new IoUnit(EIoUnitID.TABLE2_VACCUM);
            _map[EIoUnitID.TABLE2_VACCUM].Name = "Stage 2 Table Vacuum";
            _map[EIoUnitID.TABLE2_VACCUM].dicInOn[EIo.X_STAGE2_TABLE_VACUUM] = true;
            _map[EIoUnitID.TABLE2_VACCUM].dicInOn[EIo.X_MAIN_PUMP2_RUN] = true;
            _map[EIoUnitID.TABLE2_VACCUM].dicInOn[EIo.X_STAGE2_TABLE_VAC_VALVE_ON] = true;
            _map[EIoUnitID.TABLE2_VACCUM].dicInOn[EIo.X_STAGE2_TABLE_VAC_VALVE_OFF] = false;
            _map[EIoUnitID.TABLE2_VACCUM].dicInOff[EIo.X_STAGE2_TABLE_VAC_VALVE_ON] = false;
            _map[EIoUnitID.TABLE2_VACCUM].dicInOff[EIo.X_STAGE2_TABLE_VAC_VALVE_OFF] = true;
                                
            _map[EIoUnitID.TABLE2_VACCUM].dicOutOn[EIo.Y_MAIN_PUMP2_RUN] = true;
            _map[EIoUnitID.TABLE2_VACCUM].dicOutOn[EIo.Y_STAGE2_TABLE_VAC_BREAK] = false;
            _map[EIoUnitID.TABLE2_VACCUM].dicOutOn[EIo.Y_STAGE2_TABLE_CLEAN_WATER] = false;
            _map[EIoUnitID.TABLE2_VACCUM].dicOutOn[EIo.Y_STAGE2_TABLE_VACUUM_ON] = true;
            _map[EIoUnitID.TABLE2_VACCUM].dicOutOn[EIo.Y_STAGE2_TABLE_VACUUM_OFF] = false;
            _map[EIoUnitID.TABLE2_VACCUM].dicOutOff[EIo.Y_STAGE2_TABLE_VACUUM_ON] = false;
            _map[EIoUnitID.TABLE2_VACCUM].dicOutOff[EIo.Y_STAGE2_TABLE_VACUUM_OFF] = true;


            // 펌프 1
            _map[EIoUnitID.PUMP1_RUN] = new IoUnit(EIoUnitID.PUMP1_RUN);
            _map[EIoUnitID.PUMP1_RUN].Name = "Pump #1";
            _map[EIoUnitID.PUMP1_RUN].dicInOn[EIo.X_MAIN_PUMP1_RUN] = true;
            _map[EIoUnitID.PUMP1_RUN].dicInOff[EIo.X_MAIN_PUMP1_RUN] = false;
            _map[EIoUnitID.PUMP1_RUN].dicOutOn[EIo.Y_MAIN_PUMP1_RUN] = true;
            _map[EIoUnitID.PUMP1_RUN].dicOutOff[EIo.Y_MAIN_PUMP1_RUN] = false;


            // 펌프 2
            _map[EIoUnitID.PUMP2_RUN] = new IoUnit(EIoUnitID.PUMP2_RUN);
            _map[EIoUnitID.PUMP2_RUN].Name = "Pump #2";
            _map[EIoUnitID.PUMP2_RUN].dicInOn[EIo.X_MAIN_PUMP2_RUN] = true;
            _map[EIoUnitID.PUMP2_RUN].dicInOff[EIo.X_MAIN_PUMP2_RUN] = false;
            _map[EIoUnitID.PUMP2_RUN].dicOutOn[EIo.Y_MAIN_PUMP2_RUN] = true;
            _map[EIoUnitID.PUMP2_RUN].dicOutOff[EIo.Y_MAIN_PUMP2_RUN] = false;


            // Stage 1 레이저 헤드1 에어 블로우
            _map[EIoUnitID.LASER1_AIR1] = new IoUnit(EIoUnitID.LASER1_AIR1);
            _map[EIoUnitID.LASER1_AIR1].Name = "Stage 1 Laser Head #1 Air Blower";
            _map[EIoUnitID.LASER1_AIR1].dicOutOn[EIo.Y_STAGE1_NCG1_AIR1_ON] = true;
            _map[EIoUnitID.LASER1_AIR1].dicOutOn[EIo.Y_STAGE1_NCG1_AIR1_OFF] = false;
            _map[EIoUnitID.LASER1_AIR1].dicOutOn[EIo.Y_STAGE1_NCG1_AIR2_ON] = true;
            _map[EIoUnitID.LASER1_AIR1].dicOutOn[EIo.Y_STAGE1_NCG1_AIR2_OFF] = false;
                                   
            _map[EIoUnitID.LASER1_AIR1].dicOutOff[EIo.Y_STAGE1_NCG1_AIR1_ON] = false;
            _map[EIoUnitID.LASER1_AIR1].dicOutOff[EIo.Y_STAGE1_NCG1_AIR1_OFF] = true;
            _map[EIoUnitID.LASER1_AIR1].dicOutOff[EIo.Y_STAGE1_NCG1_AIR2_ON] = false;
            _map[EIoUnitID.LASER1_AIR1].dicOutOff[EIo.Y_STAGE1_NCG1_AIR2_OFF] = true;
            _map[EIoUnitID.LASER1_AIR1].Set(false);


            // Stage 2 레이저 헤드1 에어 블로우
            _map[EIoUnitID.LASER2_AIR1] = new IoUnit(EIoUnitID.LASER1_AIR1);
            _map[EIoUnitID.LASER2_AIR1].Name = "Stage 2 Laser Head #1 Air Blower";
            _map[EIoUnitID.LASER2_AIR1].dicOutOn[EIo.Y_STAGE2_NCG1_AIR1_ON] = true;
            _map[EIoUnitID.LASER2_AIR1].dicOutOn[EIo.Y_STAGE2_NCG1_AIR1_OFF] = false;
            _map[EIoUnitID.LASER2_AIR1].dicOutOn[EIo.Y_STAGE2_NCG1_AIR2_ON] = true;
            _map[EIoUnitID.LASER2_AIR1].dicOutOn[EIo.Y_STAGE2_NCG1_AIR2_OFF] = false;
                                     
            _map[EIoUnitID.LASER2_AIR1].dicOutOff[EIo.Y_STAGE2_NCG1_AIR1_ON] = false;
            _map[EIoUnitID.LASER2_AIR1].dicOutOff[EIo.Y_STAGE2_NCG1_AIR1_OFF] = true;
            _map[EIoUnitID.LASER2_AIR1].dicOutOff[EIo.Y_STAGE2_NCG1_AIR2_ON] = false;
            _map[EIoUnitID.LASER2_AIR1].dicOutOff[EIo.Y_STAGE2_NCG1_AIR2_OFF] = true;
            _map[EIoUnitID.LASER2_AIR1].Set(false);


            // Stage 1 레이저 헤드2 에어 블로우
            _map[EIoUnitID.LASER1_AIR2] = new IoUnit(EIoUnitID.LASER1_AIR2);
            _map[EIoUnitID.LASER1_AIR2].Name = "Stage 1 Laser Head #2 Air Blower";
            _map[EIoUnitID.LASER1_AIR2].dicOutOn[EIo.Y_STAGE1_NCG2_AIR1_ON] = true;
            _map[EIoUnitID.LASER1_AIR2].dicOutOn[EIo.Y_STAGE1_NCG2_AIR1_OFF] = false;
            _map[EIoUnitID.LASER1_AIR2].dicOutOn[EIo.Y_STAGE1_NCG2_AIR2_ON] = true;
            _map[EIoUnitID.LASER1_AIR2].dicOutOn[EIo.Y_STAGE1_NCG2_AIR2_OFF] = false;
                               
            _map[EIoUnitID.LASER1_AIR2].dicOutOff[EIo.Y_STAGE1_NCG2_AIR1_ON] = false;
            _map[EIoUnitID.LASER1_AIR2].dicOutOff[EIo.Y_STAGE1_NCG2_AIR1_OFF] = true;
            _map[EIoUnitID.LASER1_AIR2].dicOutOff[EIo.Y_STAGE1_NCG2_AIR2_ON] = false;
            _map[EIoUnitID.LASER1_AIR2].dicOutOff[EIo.Y_STAGE1_NCG2_AIR2_OFF] = true;
            _map[EIoUnitID.LASER1_AIR2].Set(false);


            // Stage 2 레이저 헤드2 에어 블로우
            _map[EIoUnitID.LASER2_AIR2] = new IoUnit(EIoUnitID.LASER2_AIR2);
            _map[EIoUnitID.LASER2_AIR2].Name = "Stage 2 Laser Head #2 Air Blower";
            _map[EIoUnitID.LASER2_AIR2].dicOutOn[EIo.Y_STAGE2_NCG2_AIR1_ON] = true;
            _map[EIoUnitID.LASER2_AIR2].dicOutOn[EIo.Y_STAGE2_NCG2_AIR1_OFF] = false;
            _map[EIoUnitID.LASER2_AIR2].dicOutOn[EIo.Y_STAGE2_NCG2_AIR2_ON] = true;
            _map[EIoUnitID.LASER2_AIR2].dicOutOn[EIo.Y_STAGE2_NCG2_AIR2_OFF] = false;
                                 
            _map[EIoUnitID.LASER2_AIR2].dicOutOff[EIo.Y_STAGE2_NCG2_AIR1_ON] = false;
            _map[EIoUnitID.LASER2_AIR2].dicOutOff[EIo.Y_STAGE2_NCG2_AIR1_OFF] = true;
            _map[EIoUnitID.LASER2_AIR2].dicOutOff[EIo.Y_STAGE2_NCG2_AIR2_ON] = false;
            _map[EIoUnitID.LASER2_AIR2].dicOutOff[EIo.Y_STAGE2_NCG2_AIR2_OFF] = true;
            _map[EIoUnitID.LASER2_AIR2].Set(false);


            // Stage 1 레이저 헤드3 에어 블로우
            _map[EIoUnitID.LASER1_AIR3] = new IoUnit(EIoUnitID.LASER1_AIR3);
            _map[EIoUnitID.LASER1_AIR3].Name = "Stage 1 Laser Head #3 Air Blower";
            _map[EIoUnitID.LASER1_AIR3].dicOutOn[EIo.Y_STAGE1_NCG3_AIR1_ON] = true;
            _map[EIoUnitID.LASER1_AIR3].dicOutOn[EIo.Y_STAGE1_NCG3_AIR1_OFF] = false;
            _map[EIoUnitID.LASER1_AIR3].dicOutOn[EIo.Y_STAGE1_NCG3_AIR2_ON] = true;
            _map[EIoUnitID.LASER1_AIR3].dicOutOn[EIo.Y_STAGE1_NCG3_AIR2_OFF] = false;
                             
            _map[EIoUnitID.LASER1_AIR3].dicOutOff[EIo.Y_STAGE1_NCG3_AIR1_ON] = false;
            _map[EIoUnitID.LASER1_AIR3].dicOutOff[EIo.Y_STAGE1_NCG3_AIR1_OFF] = true;
            _map[EIoUnitID.LASER1_AIR3].dicOutOff[EIo.Y_STAGE1_NCG3_AIR2_ON] = false;
            _map[EIoUnitID.LASER1_AIR3].dicOutOff[EIo.Y_STAGE1_NCG3_AIR2_OFF] = true;
            _map[EIoUnitID.LASER1_AIR3].Set(false);


            // Stage 2 레이저 헤드3 에어 블로우
            _map[EIoUnitID.LASER2_AIR3] = new IoUnit(EIoUnitID.LASER1_AIR3);
            _map[EIoUnitID.LASER2_AIR3].Name = "Stage 2 Laser Head #3 Air Blower";
            _map[EIoUnitID.LASER2_AIR3].dicOutOn[EIo.Y_STAGE2_NCG3_AIR1_ON] = true;
            _map[EIoUnitID.LASER2_AIR3].dicOutOn[EIo.Y_STAGE2_NCG3_AIR1_OFF] = false;
            _map[EIoUnitID.LASER2_AIR3].dicOutOn[EIo.Y_STAGE2_NCG3_AIR2_ON] = true;
            _map[EIoUnitID.LASER2_AIR3].dicOutOn[EIo.Y_STAGE2_NCG3_AIR2_OFF] = false;
                                    
            _map[EIoUnitID.LASER2_AIR3].dicOutOff[EIo.Y_STAGE2_NCG3_AIR1_ON] = false;
            _map[EIoUnitID.LASER2_AIR3].dicOutOff[EIo.Y_STAGE2_NCG3_AIR1_OFF] = true;
            _map[EIoUnitID.LASER2_AIR3].dicOutOff[EIo.Y_STAGE2_NCG3_AIR2_ON] = false;
            _map[EIoUnitID.LASER2_AIR3].dicOutOff[EIo.Y_STAGE2_NCG3_AIR2_OFF] = true;
            _map[EIoUnitID.LASER2_AIR3].Set(false);


            // Stage 1 레이저 헤드1 Lenz 에어 블로우
            _map[EIoUnitID.LASER1_PURGE1] = new IoUnit(EIoUnitID.LASER1_PURGE1);
            _map[EIoUnitID.LASER1_PURGE1].Name = "Stage 1 Laser Head #1 Lenz Blower";
            _map[EIoUnitID.LASER1_PURGE1].dicOutOn[EIo.Y_STAGE1_NCG1_LENZ_AIR_ON] = true;
            _map[EIoUnitID.LASER1_PURGE1].dicOutOff[EIo.Y_STAGE1_NCG1_LENZ_AIR_ON] = false;

            // Stage 1 레이저 헤드2 Lenz 에어 블로우
            _map[EIoUnitID.LASER1_PURGE2] = new IoUnit(EIoUnitID.LASER1_PURGE2);
            _map[EIoUnitID.LASER1_PURGE2].Name = "Stage 1 Laser Head #2 Lenz Blower";
            _map[EIoUnitID.LASER1_PURGE2].dicOutOn[EIo.Y_STAGE1_NCG2_LENZ_AIR_ON] = true;
            _map[EIoUnitID.LASER1_PURGE2].dicOutOff[EIo.Y_STAGE1_NCG2_LENZ_AIR_ON] = false;

            // Stage 1 레이저 헤드3 Lenz 에어 블로우
            _map[EIoUnitID.LASER1_PURGE3] = new IoUnit(EIoUnitID.LASER1_PURGE3);
            _map[EIoUnitID.LASER1_PURGE3].Name = "Stage 1 Laser Head #3 Lenz Blower";
            _map[EIoUnitID.LASER1_PURGE3].dicOutOn[EIo.Y_STAGE1_NCG3_LENZ_AIR_ON] = true;
            _map[EIoUnitID.LASER1_PURGE3].dicOutOff[EIo.Y_STAGE1_NCG3_LENZ_AIR_ON] = false;


            // Stage 2 레이저 헤드1 Lenz 에어 블로우
            _map[EIoUnitID.LASER2_PURGE1] = new IoUnit(EIoUnitID.LASER2_PURGE1);
            _map[EIoUnitID.LASER2_PURGE1].Name = "Stage 2 Laser Head #1 Lenz Blower";
            _map[EIoUnitID.LASER2_PURGE1].dicOutOn[EIo.Y_STAGE2_NCG1_LENZ_AIR_ON] = true;
            _map[EIoUnitID.LASER2_PURGE1].dicOutOff[EIo.Y_STAGE2_NCG1_LENZ_AIR_ON] = false;


            // Stage 2 레이저 헤드2 Lenz 에어 블로우
            _map[EIoUnitID.LASER2_PURGE2] = new IoUnit(EIoUnitID.LASER2_PURGE2);
            _map[EIoUnitID.LASER2_PURGE2].Name = "Stage 2 Laser Head #2 Lenz Blower";
            _map[EIoUnitID.LASER2_PURGE2].dicOutOn[EIo.Y_STAGE2_NCG2_LENZ_AIR_ON] = true;
            _map[EIoUnitID.LASER2_PURGE2].dicOutOff[EIo.Y_STAGE2_NCG2_LENZ_AIR_ON] = false;


            // Stage 2 레이저 헤드3 Lenz 에어 블로우
            _map[EIoUnitID.LASER2_PURGE3] = new IoUnit(EIoUnitID.LASER2_PURGE3);
            _map[EIoUnitID.LASER2_PURGE3].Name = "Stage 2 Laser Head #3 Lenz Blower";
            _map[EIoUnitID.LASER2_PURGE3].dicOutOn[EIo.Y_STAGE2_NCG3_LENZ_AIR_ON] = true;
            _map[EIoUnitID.LASER2_PURGE3].dicOutOff[EIo.Y_STAGE2_NCG3_LENZ_AIR_ON] = false;


            // Stage 1 Probe Blower
            _map[EIoUnitID.PROBE1_BLOWER] = new IoUnit(EIoUnitID.PROBE1_BLOWER);
            _map[EIoUnitID.PROBE1_BLOWER].Name = "Stage 1 Probe Blower";
            _map[EIoUnitID.PROBE1_BLOWER].dicOutOn[EIo.Y_STAGE1_PROBE_BLOWER_ON] = true;
            _map[EIoUnitID.PROBE1_BLOWER].dicOutOn[EIo.Y_STAGE1_PROBE_BLOWER_OFF] = false;
            _map[EIoUnitID.PROBE1_BLOWER].dicOutOff[EIo.Y_STAGE1_PROBE_BLOWER_ON] = false;
            _map[EIoUnitID.PROBE1_BLOWER].dicOutOff[EIo.Y_STAGE1_PROBE_BLOWER_OFF] = true;
            _map[EIoUnitID.PROBE1_BLOWER].Set(false);

            // Stage 2 Probe Blower
            _map[EIoUnitID.PROBE2_BLOWER] = new IoUnit(EIoUnitID.PROBE2_BLOWER);
            _map[EIoUnitID.PROBE2_BLOWER].Name = "Stage 2 Probe Blower";
            _map[EIoUnitID.PROBE2_BLOWER].dicOutOn[EIo.Y_STAGE2_PROBE_BLOWER_ON] = true;
            _map[EIoUnitID.PROBE2_BLOWER].dicOutOn[EIo.Y_STAGE2_PROBE_BLOWER_OFF] = false;
            _map[EIoUnitID.PROBE2_BLOWER].dicOutOff[EIo.Y_STAGE2_PROBE_BLOWER_ON] = false;
            _map[EIoUnitID.PROBE2_BLOWER].dicOutOff[EIo.Y_STAGE2_PROBE_BLOWER_OFF] = true;
            _map[EIoUnitID.PROBE2_BLOWER].Set(false);


        }


        // IO Unit을 조회한다.
        public static IoUnit Get(EIoUnitID id) => _map[id];


        // 지정 IO Unit의 Timeout 시간을 지정한다.
        public static void SetTimeout(EIoUnitID nID, int nTime)
        {
            if (_map.ContainsKey(nID) && nTime > 0)
            {
                _map[nID].SetTimeout(nTime);
            }
        }

        // 지정 IO Unit의 지정된 Timeout 시간을 조회한다.
        public static int GetTimeout(EIoUnitID nID)
        {
            if (_map.ContainsKey(nID))
            {
                return _map[nID].GetTimeout();
            }

            return 0;
        }


        //// Pump의 상태를 조회한다.
        //public static string PumpState(int num, ref int color)
        //{
        //    color = 0;

        //    if (num < 0 || num >= _sPumpState.Length) return "ERROR";


        //    //string ret = "READY";
        //    if (Io.Get(num == 0 ? EIo.X_MAIN_PUMP1_RUN : EIo.X_MAIN_PUMP2_RUN))
        //    {
        //        if (!Io.Get(num == 0 ? EIo.X_MAIN_PUMP1_FLOW_LOW : EIo.X_MAIN_PUMP2_FLOW_LOW))
        //        {
        //            _sPumpState[num] = "FLOW LOW";
        //            color = 2;
        //        }
        //        else
        //        {
        //            _sPumpState[num] = "RUN";
        //            color = 1;
        //        }
        //    }
        //    else if (!Io.Get(num == 0 ? EIo.X_MAIN_PUMP1_TEMP_HIGH : EIo.X_MAIN_PUMP2_TEMP_HIGH))
        //    {
        //        _sPumpState[num] = "TEMP HIGH";
        //        color = 2;
        //    }
        //    else if (!Io.Get(num == 0 ? EIo.X_MAIN_PUMP1_OVERLOAD : EIo.X_MAIN_PUMP2_OVERLOAD))
        //    {
        //        _sPumpState[num] = "OVERLOAD";
        //        color = 2;
        //    }
        //    else
        //        _sPumpState[num] = "READY";

        //    return _sPumpState[num];
        //}

        public static EPump PumpState(int num)
        {
            if (Io.Get(num == 0 ? EIo.X_MAIN_PUMP1_RUN : EIo.X_MAIN_PUMP2_RUN))
            {
                return EPump.RUN;
            }
            else if (Io.Get(num == 0 ? EIo.X_MAIN_PUMP1_RUN : EIo.X_MAIN_PUMP1_RUN) &&
                    !Io.Get(num == 0 ? EIo.X_MAIN_PUMP1_FLOW_LOW : EIo.X_MAIN_PUMP2_FLOW_LOW))
            {
                return EPump.FLOW_LOW;
            }
            else if (!Io.Get(num == 0 ? EIo.X_MAIN_PUMP1_TEMP_HIGH : EIo.X_MAIN_PUMP2_TEMP_HIGH))
            {
                return EPump.TEMP_HIGH;
            }
            else if (!Io.Get(num == 0 ? EIo.X_MAIN_PUMP1_OVERLOAD : EIo.X_MAIN_PUMP2_OVERLOAD))
            {
                return EPump.OVERLOAD;
            }

            return EPump.IDLE;
        }



    }
}
