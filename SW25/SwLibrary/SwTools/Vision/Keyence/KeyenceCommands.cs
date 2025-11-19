namespace SwTools.Vision.Keyence
{
    /// <summary>
    /// Keyence XG-X Series TCP/IP Command Constants
    /// Reference: Keyence XG-X Series Communication Control Reference Manual
    /// Complete command list based on official documentation (3D commands excluded)
    /// </summary>
    public static class KeyenceCommands
    {
        #region Mode Control
        public const string SWITCH_RUN_MODE = "R0";
        public const string SWITCH_SETUP_MODE = "S0";
        public const string READ_RUN_SETUP_MODE = "RM";
        public const string RESET = "RS";
        public const string RESTART = "RB";
        public const string SETTING_SAVE = "SS";
        #endregion

        #region Trigger Control
        public const string TRIGGER_1 = "T1";
        public const string TRIGGER_2 = "T2";
        public const string TRIGGER_3 = "T3";
        public const string TRIGGER_4 = "T4";
        public const string TRIGGER_ALL = "TA";
        public const string ENABLE_DISABLE_TRIGGER_INPUT = "TE";
        public const string READ_TRIGGER_ACCEPTANCE = "TQ";
        #endregion

        #region Program Control
        public const string SWITCH_PROGRAM_NO = "PW";
        public const string PROGRAM_NO_READOUT = "PR";
        public const string CHANGE_PROGRAM_NAME = "PN";
        public const string COPY_PROGRAM = "PC";
        public const string DELETE_PROGRAM = "PD";
        public const string MOVE_PROGRAM = "PM";
        #endregion

        #region Recipe Control
        public const string READ_RECIPE_NO = "RPR";
        public const string CHANGE_RECIPE_NO = "RPW";
        public const string CHANGE_RECIPE_NO_BY_NAME = "RPT";
        public const string COPY_RECIPE = "RPC";
        public const string DELETE_RECIPE = "RPD";
        public const string MOVE_RECIPE = "RPM";
        public const string CHANGE_RECIPE_NAME = "RPN";
        #endregion

        #region Data I/O - Variable Operations
        public const string WRITE_TO_VARIABLE = "MW";
        public const string READ_FROM_VARIABLE = "MR";
        public const string SIMULTANEOUS_WRITE_TO_VARIABLE = "MS";
        public const string WRITE_TO_ARRAY_VARIABLE = "MWX";
        public const string READ_FROM_ARRAY_VARIABLE = "MRX";
        public const string SIMULTANEOUS_WRITE_TO_ARRAY_VARIABLE = "MSX";

        public const string INTEGER_WRITE_TO_VARIABLE = "IW";
        public const string INTEGER_READ_FROM_VARIABLE = "IR";
        public const string SIMULTANEOUS_INTEGER_WRITE_TO_VARIABLE = "IS";
        public const string INTEGER_WRITE_TO_ARRAY_VARIABLE = "IWX";
        public const string INTEGER_READ_FROM_ARRAY_VARIABLE = "IRX";
        public const string SIMULTANEOUS_INTEGER_WRITE_TO_ARRAY_VARIABLE = "ISX";

        public const string READ_FROM_TERMINAL_VARIABLE = "RP";
        public const string WRITE_TO_TERMINAL_VARIABLE = "WP";
        public const string WRITE_TERMINAL_OFFSET = "WO";
        #endregion

        #region Image / Registered Image Control
        public const string REGISTER_IMAGE = "BS";
        public const string WRITE_REGISTERED_IMAGE_NO = "NW";
        public const string READ_REGISTERED_IMAGE_NO = "NR";
        public const string UPDATE_REFERENCED_REGISTERED_IMAGE_NO = "NU";
        public const string CAPTURE_IMAGE = "BC";
        public const string UPDATE_IMAGE_REFERENCE = "RU";
        public const string READ_IMAGE_TYPE = "RI";
        public const string CHANGE_IMAGE_TYPE = "WI";
        #endregion

        #region Error / Status Management
        public const string CLEAR_ERROR = "CE";
        public const string RETURN_TO_BEGINNING_OF_FLOWCHART = "RE";
        public const string UPDATE_POSITION_REFERENCE = "RR";
        public const string WAITING_STATUS_RELEASE = "WG";
        #endregion

        #region Auto Calibration
        public const string EXECUTE_AUTO_CALIBRATION = "ACE";
        public const string CANCEL_AUTO_CALIBRATION = "ACC";
        public const string CHECK_AUTO_CALIBRATION_RESULT = "ACR";
        public const string END_AUTO_CALIBRATION = "ACS";
        public const string CHECK_CALIBRATION_STATUS = "CSR";
        #endregion

        #region Shading Correction
        public const string SHADING_CORRECTION_EXECUTION = "SD";
        public const string SHADING_CORRECTION_VALUE_READ = "SI";
        public const string SHADING_CORRECTION_VALUE_WRITE = "SE";
        public const string SHADING_CORRECTION_RESET = "SR";
        #endregion

        #region Display Control
        public const string CHANGE_FOCUS_SCREEN = "FW";
        public const string READ_FOCUS_SCREEN_NO = "FR";
        public const string READ_PAGE_NO = "GR";
        public const string SWITCH_PAGE_NO = "GW";
        public const string SCROLL = "SC";
        public const string FIT = "FT";
        public const string ZOOM = "ZM";
        public const string PROFILE_MEASUREMENT_ITEM_NUMBER_READ = "PMR";
        public const string PROFILE_MEASUREMENT_ITEM_NUMBER_WRITE = "PMW";
        public const string PROFILE_RESULT_DISPLAY_CONDITION_READ = "PRR";
        public const string PROFILE_RESULT_DISPLAY_CONDITION_WRITE = "PRW";
        public const string DISPLAY_PROFILE = "PV";
        public const string SHOW_FLOWCHART_IN_RUN_MODE = "FV";
        public const string READ_SHOW_HIDE_FLOWCHART_STATUS = "FI";
        public const string READ_DISPLAY_UNIT_ID = "UR";
        public const string CHANGE_DISPLAY_UNIT_ID = "UW";
        public const string READ_DISPLAY_TEMPLATE_ID = "VR";
        public const string CHANGE_DISPLAY_TEMPLATE_ID = "VW";
        #endregion

        #region Output Control
        public const string ENABLE_DISABLE_OUTPUT = "OE";
        public const string READ_FIXED_NAME_IN_FILE_NAMING_RULE = "OR";
        public const string CHANGE_FIXED_NAME_IN_FILE_NAMING_RULE = "OW";
        public const string READ_DESTINATION_FOLDER_NAME = "OPR";
        public const string REWRITE_DESTINATION_FOLDER_NAME = "OPW";
        public const string START_STOP_MODIFICATION_LOGGING = "LE";
        public const string READ_MODIFICATION_LOGGING_STATUS = "LQ";
        #endregion

        #region Character Library (OCR/OCR2/2D/1D Code Reader)
        public const string REGISTER_CHARACTER_TO_LIBRARY = "CA";
        public const string DELETE_CHARACTER_FROM_LIBRARY = "CD";
        public const string READ_REG = "CR";
        public const string WRITE_REG = "CW";
        public const string AUTOMATIC_TUNING = "AT";
        #endregion

        #region Menu Control
        public const string OPEN_MENU = "DO";
        public const string CLOSE_MENU = "DC";
        public const string READ_MENU_ID = "DR";
        public const string OPEN_EDIT_UNIT_MENU = "BU";
        #endregion

        #region Indicators / Statistics
        public const string STATISTICS_DATA_CLEAR = "TC";
        public const string SAVE_STATISTICAL_DATA = "TS";
        public const string READ_ARCHIVE_STATUS = "HR";
        public const string CLEAR_ARCHIVED_DATA = "HC";
        public const string START_STOP_ARCHIVE = "HE";
        public const string SAVE_ARCHIVED_DATA = "HS";
        #endregion

        #region Target Classification (v3.0+)
        public const string READ_TARGET_CLASSIFICATION_CONDITION_ENABLED_DISABLED = "CER";
        public const string WRITE_TARGET_CLASSIFICATION_CONDITION_ENABLE_DISABLE = "CEW";
        public const string READ_TARGET_CLASSIFICATION_CONDITION_TOLERANCE = "CLR";
        public const string WRITE_TARGET_CLASSIFICATION_CONDITION_TOLERANCE = "CLW";
        public const string CHANGE_OF_NUMBER_OF_LINES = "CL";
        #endregion

        #region Z-direction Measurement (v2.6+)
        public const string READ_Z_DIRECTION_MEASUREMENT_RANGE_CENTER = "CZR";
        public const string CHANGE_Z_DIRECTION_MEASUREMENT_RANGE_CENTER = "CZW";
        #endregion

        #region Retest Images (v2.8+)
        public const string EXECUTE_RETEST_IMAGES = "BTE";
        public const string CANCEL_RETEST_IMAGES = "BTC";
        public const string CHECK_RETEST_IMAGES_RESULT = "BTR";
        #endregion

        #region Background Settings
        public const string LOAD_SETTING_IN_BACKGROUND = "BPL";
        public const string CHANGE_SETTING_IN_BACKGROUND = "BPW";
        #endregion

        #region Sectional Inspection (v2.3+)
        public const string INTERRUPT_SECTIONAL_INSPECTION = "ASI";
        #endregion

        #region Measured Value Correction (v1.1+)
        public const string CHANGING_MEASURED_VALUE_BEFORE_CORRECTION = "MCC";
        public const string MEASURED_VALUE_CORRECTION_READING = "MCR";
        public const string MEASURED_VALUE_CORRECTION_WRITING = "MCW";
        #endregion

        #region External Strings (v2.5+)
        public const string READ_EXTERNALLY_SPECIFIED_STRING = "STR";
        public const string CHANGE_EXTERNALLY_SPECIFIED_STRING = "STW";
        #endregion

        #region User Account Management
        public const string CHANGE_USER_LOGIN = "UC";
        public const string ADD_USER_ACCOUNT = "UA";
        public const string DELETE_USER_ACCOUNT = "UD";
        public const string READ_USER_ACCOUNT = "WH";
        public const string CHANGE_PASSWORD = "PS";
        #endregion

        #region Date/Time and Version
        public const string READ_DATE_TIME = "TR";
        public const string WRITE_DATE_TIME = "TW";
        public const string READ_TIME_ZONE = "TZR";
        public const string WRITE_TIME_ZONE = "TZW";
        public const string VERSION_INFORMATION_READOUT = "VI";
        public const string TIMER = "TM";
        #endregion

        #region Unit Test
        public const string TEST_UNIT = "UT";
        public const string RESET_UNIT_AFTER_TEST = "UE";
        public const string SEARCH_UNIT_NO = "UQ";
        public const string TEACHING = "TG";
        #endregion

        #region CSV Import/Export
        public const string EXPORT_UNIT_SETTINGS_CSV = "ECU";
        public const string EXPORT_VARIABLE_INITIAL_VALUES_CSV = "ECV";
        public const string IMPORT_UNIT_SETTINGS_CSV = "ICU";
        public const string IMPORT_VARIABLE_INITIAL_VALUES_CSV = "ICV";
        #endregion

        #region VisionDatabase Commands
        public const string DELETE_OUTPUT_IMAGE_FOR_VISIONDATABASE = "DDF";
        public const string READING_EXTERNAL_INPUT_STRING_FOR_VISIONDATABASE = "DSR";
        public const string CHANGE_EXTERNAL_INPUT_STRING_FOR_VISIONDATABASE = "DSW";
        #endregion

        #region Other Commands
        public const string ECHO = "EC";
        public const string CUSTOM_INSTRUCTION_EXECUTION = "CC";
        public const string ENABLE_DISABLE_DEVICE_INPUT = "LK";
        public const string UPDATE_CAPTURE_POSITION = "CPW";
        public const string CONSOLE_VIRTUAL_INPUT = "KY";
        #endregion
    }
}
