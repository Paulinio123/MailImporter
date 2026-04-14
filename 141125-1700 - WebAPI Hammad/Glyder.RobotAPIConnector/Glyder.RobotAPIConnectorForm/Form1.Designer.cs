namespace Glyder.RobotAPIConnectorForm
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblApiUrl = new System.Windows.Forms.Label();
            this.cboApiUrl = new System.Windows.Forms.ComboBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.tcMain = new System.Windows.Forms.TabControl();
            this.tabUsers = new System.Windows.Forms.TabPage();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabUsers_Create = new System.Windows.Forms.TabPage();
            this.cboUsers_Create_UserType = new System.Windows.Forms.ComboBox();
            this.lblUsers_Create_Result = new System.Windows.Forms.Label();
            this.txtUsers_Create_Result = new System.Windows.Forms.TextBox();
            this.txtUsers_Create_EmailAddress = new System.Windows.Forms.TextBox();
            this.txtUsers_Create_FirstName = new System.Windows.Forms.TextBox();
            this.txtUsers_Create_LastName = new System.Windows.Forms.TextBox();
            this.txtUsers_Create_Password = new System.Windows.Forms.TextBox();
            this.txtUsers_Create_UserName = new System.Windows.Forms.TextBox();
            this.lblUsers_Create_UserType = new System.Windows.Forms.Label();
            this.lblUsers_Create_EmailAddress = new System.Windows.Forms.Label();
            this.lblUsers_Create_FirstName = new System.Windows.Forms.Label();
            this.lblUsers_Create_LastName = new System.Windows.Forms.Label();
            this.btnUsers_Create_SendRequest = new System.Windows.Forms.Button();
            this.lblUsers_Create_Password = new System.Windows.Forms.Label();
            this.lblUsers_Create_Username = new System.Windows.Forms.Label();
            this.tabUsers_GetList = new System.Windows.Forms.TabPage();
            this.dgvUsers_GetList_Result = new System.Windows.Forms.DataGridView();
            this.lblUsers_GetList_Result = new System.Windows.Forms.Label();
            this.txtUsers_GetList_Result = new System.Windows.Forms.TextBox();
            this.btnUsers_GetList_SendRequest = new System.Windows.Forms.Button();
            this.tabUsers_GetById = new System.Windows.Forms.TabPage();
            this.txtUsers_GetById_ID = new System.Windows.Forms.TextBox();
            this.txtUsers_GetById_Result = new System.Windows.Forms.TextBox();
            this.lblUsers_GetById_ID = new System.Windows.Forms.Label();
            this.btnUsers_GetById_SendRequest = new System.Windows.Forms.Button();
            this.lblUsers_GetById_Result = new System.Windows.Forms.Label();
            this.tabUsersResetPassword = new System.Windows.Forms.TabPage();
            this.lblUsers_ResetPassword_Result = new System.Windows.Forms.Label();
            this.txtUsers_ResetPassword_Result = new System.Windows.Forms.TextBox();
            this.txtUsers_ResetPassword_Password = new System.Windows.Forms.TextBox();
            this.txtUsers_ResetPassword_Username = new System.Windows.Forms.TextBox();
            this.btnUsers_ResetPassword_SendRequest = new System.Windows.Forms.Button();
            this.lblUsers_ResetPassword_Password = new System.Windows.Forms.Label();
            this.lblUsers_ResetPassword_Username = new System.Windows.Forms.Label();
            this.tabCertificate = new System.Windows.Forms.TabPage();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabCertificate_GetByEmailAddress = new System.Windows.Forms.TabPage();
            this.txtCertificate_GetByEmailAddress_EmailAddress = new System.Windows.Forms.TextBox();
            this.txtCertificate_GetByEmailAddress_Result = new System.Windows.Forms.TextBox();
            this.lblCertificate_GetByEmailAddress_EmailAddress = new System.Windows.Forms.Label();
            this.btnCertificate_GetByEmailAddress_SendRequest = new System.Windows.Forms.Button();
            this.lblCertificate_GetByEmailAddress_Result = new System.Windows.Forms.Label();
            this.tabTasks = new System.Windows.Forms.TabPage();
            this.tabControl3 = new System.Windows.Forms.TabControl();
            this.tabTask_Add = new System.Windows.Forms.TabPage();
            this.btnTask_Add_DirectDBInsert = new System.Windows.Forms.Button();
            this.llRegExTester = new System.Windows.Forms.LinkLabel();
            this.lblTask_Add_ContractNrRegEx = new System.Windows.Forms.Label();
            this.txtTask_Add_ContractNrRegEx = new System.Windows.Forms.TextBox();
            this.txtTask_Add_ProjectNrRegEx = new System.Windows.Forms.TextBox();
            this.lblTask_Add_ProjectNrRegEx = new System.Windows.Forms.Label();
            this.txtTask_Add_CustomRegEx3 = new System.Windows.Forms.TextBox();
            this.txtTask_Add_CustomRegEx2 = new System.Windows.Forms.TextBox();
            this.lblTask_Add_CustomRegEx3 = new System.Windows.Forms.Label();
            this.txtTask_Add_CustomRegEx1 = new System.Windows.Forms.TextBox();
            this.lblTask_Add_CustomRegEx2 = new System.Windows.Forms.Label();
            this.lblTask_Add_CustomRegEx1 = new System.Windows.Forms.Label();
            this.txtTask_Add_ExportInfo = new System.Windows.Forms.TextBox();
            this.lblTask_Add_ExportInfo = new System.Windows.Forms.Label();
            this.txtTask_Add_CustomerSpecific = new System.Windows.Forms.TextBox();
            this.lblTask_Add_CustomerSpecific = new System.Windows.Forms.Label();
            this.chkIsLive = new System.Windows.Forms.CheckBox();
            this.chkIsActive = new System.Windows.Forms.CheckBox();
            this.txtTask_Add_Administration = new System.Windows.Forms.TextBox();
            this.lblAdministration = new System.Windows.Forms.Label();
            this.txtTask_Add_EmailAddress = new System.Windows.Forms.TextBox();
            this.lblTask_Add_EmailAddress = new System.Windows.Forms.Label();
            this.txtTask_Add_PORegEx = new System.Windows.Forms.TextBox();
            this.txtTask_Add_VAT = new System.Windows.Forms.TextBox();
            this.txtTask_Add_IBAN = new System.Windows.Forms.TextBox();
            this.txtTask_Add_TaskName = new System.Windows.Forms.TextBox();
            this.txtTask_Add_FileName = new System.Windows.Forms.TextBox();
            this.txtTask_Add_File = new System.Windows.Forms.TextBox();
            this.txtTask_Add_CustomerID = new System.Windows.Forms.TextBox();
            this.txtTask_Add_Result = new System.Windows.Forms.TextBox();
            this.txtTask_Add_ProcessID = new System.Windows.Forms.TextBox();
            this.txtTask_Add_ClassificationID = new System.Windows.Forms.TextBox();
            this.lblTask_Add_PORegEx = new System.Windows.Forms.Label();
            this.lblTask_Add_VAT = new System.Windows.Forms.Label();
            this.lblTask_Add_IBAN = new System.Windows.Forms.Label();
            this.lblTask_Add_TaskName = new System.Windows.Forms.Label();
            this.lblTask_Add_FileName = new System.Windows.Forms.Label();
            this.btnTask_Add_File = new System.Windows.Forms.Button();
            this.lblTask_Add_File = new System.Windows.Forms.Label();
            this.lblTask_Add_CustomerID = new System.Windows.Forms.Label();
            this.lblTask_Add_Result = new System.Windows.Forms.Label();
            this.btnTask_Add_SendRequest = new System.Windows.Forms.Button();
            this.lblTask_Add_ProcessID = new System.Windows.Forms.Label();
            this.lblTask_Add_ClassificationID = new System.Windows.Forms.Label();
            this.tabTask_CheckHash = new System.Windows.Forms.TabPage();
            this.txtTask_CheckHash_FileName = new System.Windows.Forms.TextBox();
            this.lblTask_CheckHash_FileName = new System.Windows.Forms.Label();
            this.txtTask_CheckHash_File = new System.Windows.Forms.TextBox();
            this.txtTask_CheckHash_Result = new System.Windows.Forms.TextBox();
            this.txtTask_CheckHash_Hash = new System.Windows.Forms.TextBox();
            this.btnTask_CheckHash_File = new System.Windows.Forms.Button();
            this.lblTask_CheckHash_File = new System.Windows.Forms.Label();
            this.lblTask_CheckHash_Result = new System.Windows.Forms.Label();
            this.btnTask_CheckHash_SendRequest = new System.Windows.Forms.Button();
            this.lblTask_CheckHash_Hash = new System.Windows.Forms.Label();
            this.tabTask_GetByID = new System.Windows.Forms.TabPage();
            this.btnTask_GetTask_SavePdf = new System.Windows.Forms.Button();
            this.txtTask_GetByID_TaskID = new System.Windows.Forms.TextBox();
            this.txtTask_GetByID_Result = new System.Windows.Forms.TextBox();
            this.lblTask_GetByID_TaskID = new System.Windows.Forms.Label();
            this.btnTask_GetByID_SendRequest = new System.Windows.Forms.Button();
            this.lblTask_GetByID_Result = new System.Windows.Forms.Label();
            this.tabTask_GetById_Simple = new System.Windows.Forms.TabPage();
            this.txtTask_GetByID_Simple_TaskID = new System.Windows.Forms.TextBox();
            this.txtTask_GetByID_Simple_Result = new System.Windows.Forms.TextBox();
            this.lblTask_GetByID_Simple_TaskID = new System.Windows.Forms.Label();
            this.btnTask_GetByID_Simple_SendRequest = new System.Windows.Forms.Button();
            this.lblTask_GetByID_Simple_Result = new System.Windows.Forms.Label();
            this.tabTask_GetTaskXml = new System.Windows.Forms.TabPage();
            this.btnTask_GetTaskInternalXml_SendRequest = new System.Windows.Forms.Button();
            this.btnTask_GetTaskResultXml_SendRequest = new System.Windows.Forms.Button();
            this.txtTask_GetTaskXml_TaskID = new System.Windows.Forms.TextBox();
            this.txtTask_GetTaskXml_Result = new System.Windows.Forms.TextBox();
            this.lblTask_GetTaskXml_TaskID = new System.Windows.Forms.Label();
            this.btnTask_GetTaskXml_SendRequest = new System.Windows.Forms.Button();
            this.lblTask_GetTaskXml_Result = new System.Windows.Forms.Label();
            this.tabTask_SetAsRetrieved = new System.Windows.Forms.TabPage();
            this.txtTask_SetAsRetrieved_TaskID = new System.Windows.Forms.TextBox();
            this.txtTask_SetAsRetrieved_Result = new System.Windows.Forms.TextBox();
            this.lblTask_SetAsRetrieved_TaskID = new System.Windows.Forms.Label();
            this.btnTask_SetAsRetrieved_SendRequest = new System.Windows.Forms.Button();
            this.lblTask_SetAsRetrieved_Result = new System.Windows.Forms.Label();
            this.tabTask_ListOpen = new System.Windows.Forms.TabPage();
            this.dgvTask_ListOpen_Result = new System.Windows.Forms.DataGridView();
            this.lblTask_ListOpen_Result = new System.Windows.Forms.Label();
            this.txtTask_ListOpen_Result = new System.Windows.Forms.TextBox();
            this.btnTask_ListOpen_SendRequest = new System.Windows.Forms.Button();
            this.tabTask_ListFinished = new System.Windows.Forms.TabPage();
            this.dgvTask_ListFinished_Result = new System.Windows.Forms.DataGridView();
            this.lblTask_ListFinished_Result = new System.Windows.Forms.Label();
            this.txtTask_ListFinished_Result = new System.Windows.Forms.TextBox();
            this.btnTask_ListFinished_SendRequest = new System.Windows.Forms.Button();
            this.tabTask_Remove = new System.Windows.Forms.TabPage();
            this.txtTask_Remove_TaskID = new System.Windows.Forms.TextBox();
            this.txtTask_Remove_Result = new System.Windows.Forms.TextBox();
            this.lblTask_Remove_TaskID = new System.Windows.Forms.Label();
            this.btnTask_Remove_SendRequest = new System.Windows.Forms.Button();
            this.lblTask_Remove_Result = new System.Windows.Forms.Label();
            this.tabTask_Add_FromDirectory = new System.Windows.Forms.TabPage();
            this.llTasks_Add_FromDirectory_RegExTester = new System.Windows.Forms.LinkLabel();
            this.lblTasks_Add_FromDirectory_ContractNrRegEx = new System.Windows.Forms.Label();
            this.txtTasks_Add_FromDirectory_ContractNrRegEx = new System.Windows.Forms.TextBox();
            this.txtTasks_Add_FromDirectory_ProjectNrRegEx = new System.Windows.Forms.TextBox();
            this.lblTasks_Add_FromDirectory_ProjectNrRegEx = new System.Windows.Forms.Label();
            this.txtTasks_Add_FromDirectory_CustomRegEx3 = new System.Windows.Forms.TextBox();
            this.txtTasks_Add_FromDirectory_CustomRegEx2 = new System.Windows.Forms.TextBox();
            this.lblTasks_Add_FromDirectory_CustomRegEx3 = new System.Windows.Forms.Label();
            this.txtTasks_Add_FromDirectory_CustomRegEx1 = new System.Windows.Forms.TextBox();
            this.lblTasks_Add_FromDirectory_CustomRegEx2 = new System.Windows.Forms.Label();
            this.lblTasks_Add_FromDirectory_CustomRegEx1 = new System.Windows.Forms.Label();
            this.txtTasks_Add_FromDirectory_ExportInfo = new System.Windows.Forms.TextBox();
            this.lblTasks_Add_FromDirectory_ExportInfo = new System.Windows.Forms.Label();
            this.txtTasks_Add_FromDirectory_CustomerSpecific = new System.Windows.Forms.TextBox();
            this.lblTasks_Add_FromDirectory_CustomerSpecific = new System.Windows.Forms.Label();
            this.chkTasks_Add_FromDirectory_IsLive = new System.Windows.Forms.CheckBox();
            this.chkTasks_Add_FromDirectory_IsActive = new System.Windows.Forms.CheckBox();
            this.txtTasks_Add_FromDirectory_Administration = new System.Windows.Forms.TextBox();
            this.lblTasks_Add_FromDirectory_Administration = new System.Windows.Forms.Label();
            this.txtTasks_Add_FromDirectory_EmailAddress = new System.Windows.Forms.TextBox();
            this.lblTasks_Add_FromDirectory_EmailAddress = new System.Windows.Forms.Label();
            this.txtTasks_Add_FromDirectory_PORegEx = new System.Windows.Forms.TextBox();
            this.txtTasks_Add_FromDirectory_VAT = new System.Windows.Forms.TextBox();
            this.txtTasks_Add_FromDirectory_IBAN = new System.Windows.Forms.TextBox();
            this.txtTasks_Add_FromDirectory_TaskName = new System.Windows.Forms.TextBox();
            this.txtTasks_Add_FromDirectory_Path = new System.Windows.Forms.TextBox();
            this.txtTasks_Add_FromDirectory_CustomerGuid = new System.Windows.Forms.TextBox();
            this.txtTasks_Add_FromDirectory_Result = new System.Windows.Forms.TextBox();
            this.txtTasks_Add_FromDirectory_ProcessID = new System.Windows.Forms.TextBox();
            this.txtTasks_Add_FromDirectory_ClassificationID = new System.Windows.Forms.TextBox();
            this.lblTasks_Add_FromDirectory_PORegEx = new System.Windows.Forms.Label();
            this.lblTasks_Add_FromDirectory_VAT = new System.Windows.Forms.Label();
            this.lblTasks_Add_FromDirectory_IBAN = new System.Windows.Forms.Label();
            this.lblTasks_Add_FromDirectory_TaskName = new System.Windows.Forms.Label();
            this.btnTasks_Add_FromDirectory_Path = new System.Windows.Forms.Button();
            this.lblTasks_Add_FromDirectory_Path = new System.Windows.Forms.Label();
            this.lblTasks_Add_FromDirectory_CustomerGuid = new System.Windows.Forms.Label();
            this.lblTasks_Add_FromDirectory_Result = new System.Windows.Forms.Label();
            this.btnTasks_Add_FromDirectory_AddTasks = new System.Windows.Forms.Button();
            this.lblTasks_Add_FromDirectory_ProcessID = new System.Windows.Forms.Label();
            this.lblTasks_Add_FromDirectory_ClassificationID = new System.Windows.Forms.Label();
            this.tabDataChanges = new System.Windows.Forms.TabPage();
            this.tabControl4 = new System.Windows.Forms.TabControl();
            this.tabChange_GetList = new System.Windows.Forms.TabPage();
            this.dgvChange_GetList_Result = new System.Windows.Forms.DataGridView();
            this.lblChange_GetList_Result = new System.Windows.Forms.Label();
            this.txtChange_GetList_Result = new System.Windows.Forms.TextBox();
            this.txtChange_GetList_ChangeId = new System.Windows.Forms.TextBox();
            this.btnChange_GetList_SendRequest = new System.Windows.Forms.Button();
            this.lblChange_GetList_ChangeId = new System.Windows.Forms.Label();
            this.tabDataChange_Create = new System.Windows.Forms.TabPage();
            this.cboDataChange_Create_ChangeType = new System.Windows.Forms.ComboBox();
            this.lblDataChange_Create_ChangeType = new System.Windows.Forms.Label();
            this.lblDataChange_Create_KeyValueExample = new System.Windows.Forms.Label();
            this.lblDataChange_Create_KeyColumnExample = new System.Windows.Forms.Label();
            this.txtDataChange_Create_KeyValue = new System.Windows.Forms.TextBox();
            this.txtDataChange_Create_KeyColumn = new System.Windows.Forms.TextBox();
            this.txtDataChange_Create_Result = new System.Windows.Forms.TextBox();
            this.txtDataChange_Create_TableName = new System.Windows.Forms.TextBox();
            this.lblDataChange_Create_KeyValue = new System.Windows.Forms.Label();
            this.lblDataChange_Create_KeyColumn = new System.Windows.Forms.Label();
            this.lblDataChange_Create_Result = new System.Windows.Forms.Label();
            this.btnDataChange_Create_SendRequest = new System.Windows.Forms.Button();
            this.lblDataChange_Create_TableName = new System.Windows.Forms.Label();
            this.tabChange_GetByID = new System.Windows.Forms.TabPage();
            this.txtChange_GetById_ID = new System.Windows.Forms.TextBox();
            this.txtChange_GetById_Result = new System.Windows.Forms.TextBox();
            this.lblChange_GetById_ID = new System.Windows.Forms.Label();
            this.btnChange_GetById_SendRequest = new System.Windows.Forms.Button();
            this.lblChange_GetById_Result = new System.Windows.Forms.Label();
            this.tabChange_Update = new System.Windows.Forms.TabPage();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cboChange_Update_ChangeType = new System.Windows.Forms.ComboBox();
            this.lblChange_Update_Result = new System.Windows.Forms.Label();
            this.txtChange_Update_Result = new System.Windows.Forms.TextBox();
            this.txtChange_Update_ChangeId = new System.Windows.Forms.TextBox();
            this.btnChange_Update_SendRequest = new System.Windows.Forms.Button();
            this.lblChange_Update_ChangeType = new System.Windows.Forms.Label();
            this.lblChange_Update_ChangeId = new System.Windows.Forms.Label();
            this.tabDataChange_AddLocal = new System.Windows.Forms.TabPage();
            this.cboDataChange_AddLocalChange_ChangeType = new System.Windows.Forms.ComboBox();
            this.lblDataChange_AddLocalChange_ChangeType = new System.Windows.Forms.Label();
            this.txtDataChange_AddLocalChange_Data = new System.Windows.Forms.TextBox();
            this.txtDataChange_AddLocalChange_TableName = new System.Windows.Forms.TextBox();
            this.txtDataChange_AddLocalChange_Result = new System.Windows.Forms.TextBox();
            this.txtDataChange_AddLocalChange_LocalID = new System.Windows.Forms.TextBox();
            this.lblDataChange_AddLocalChange_Data = new System.Windows.Forms.Label();
            this.lblDataChange_AddLocalChange_TableName = new System.Windows.Forms.Label();
            this.lblDataChange_AddLocalChange_Result = new System.Windows.Forms.Label();
            this.btnDataChange_AddLocalChange_SendRequest = new System.Windows.Forms.Button();
            this.lblDataChange_AddLocalChange_LocalID = new System.Windows.Forms.Label();
            this.tabReports = new System.Windows.Forms.TabPage();
            this.tcReports = new System.Windows.Forms.TabControl();
            this.tabReports_GetReportList = new System.Windows.Forms.TabPage();
            this.dgvReports_GetList_Result = new System.Windows.Forms.DataGridView();
            this.lblReports_GetList_Result = new System.Windows.Forms.Label();
            this.txtReports_GetList_Result = new System.Windows.Forms.TextBox();
            this.btnReports_GetList_SendRequest = new System.Windows.Forms.Button();
            this.tabReports_GetReport = new System.Windows.Forms.TabPage();
            this.tcReports_GetReportByID_Result = new System.Windows.Forms.TabControl();
            this.txtReports_GetByID_ARG05 = new System.Windows.Forms.TextBox();
            this.lblReports_GetByID_ARG05 = new System.Windows.Forms.Label();
            this.txtReports_GetByID_ARG04 = new System.Windows.Forms.TextBox();
            this.lblReports_GetByID_ARG04 = new System.Windows.Forms.Label();
            this.txtReports_GetByID_ARG03 = new System.Windows.Forms.TextBox();
            this.lblReports_GetByID_ARG03 = new System.Windows.Forms.Label();
            this.txtReports_GetByID_ARG02 = new System.Windows.Forms.TextBox();
            this.lblReports_GetByID_ARG02 = new System.Windows.Forms.Label();
            this.txtReports_GetByID_ARG01 = new System.Windows.Forms.TextBox();
            this.lblReports_GetByID_ARG01 = new System.Windows.Forms.Label();
            this.lblReports_GetByID_Result = new System.Windows.Forms.Label();
            this.txtReports_GetByID_ReportID = new System.Windows.Forms.TextBox();
            this.txtReports_GetByID_Result = new System.Windows.Forms.TextBox();
            this.lblReports_GetByID_ReportID = new System.Windows.Forms.Label();
            this.btnReports_GetByID_SendRequest = new System.Windows.Forms.Button();
            this.tabChecks = new System.Windows.Forms.TabPage();
            this.tcChecks = new System.Windows.Forms.TabControl();
            this.tabCheckListAll = new System.Windows.Forms.TabPage();
            this.dgvChecks_ListAll_Result = new System.Windows.Forms.DataGridView();
            this.lblChecks_ListAll_Result = new System.Windows.Forms.Label();
            this.txtChecks_ListAll_Result = new System.Windows.Forms.TextBox();
            this.btnChecks_ListAll_SendRequest = new System.Windows.Forms.Button();
            this.tabCheckListAllowed = new System.Windows.Forms.TabPage();
            this.cboChecks_ListAllowed_CheckType = new System.Windows.Forms.ComboBox();
            this.lblChecks_ListAllowed_CheckType = new System.Windows.Forms.Label();
            this.dgvChecks_ListAllowed_Result = new System.Windows.Forms.DataGridView();
            this.lblChecks_ListAllowed_Result = new System.Windows.Forms.Label();
            this.txtChecks_ListAllowed_Result = new System.Windows.Forms.TextBox();
            this.btnChecks_ListAllowed_SendRequest = new System.Windows.Forms.Button();
            this.tabGetIsAllowed = new System.Windows.Forms.TabPage();
            this.cboChecks_GetIsAllowed_CheckType = new System.Windows.Forms.ComboBox();
            this.lblChecks_GetIsAllowed_CheckType = new System.Windows.Forms.Label();
            this.txtChecks_GetIsAllowed_Name = new System.Windows.Forms.TextBox();
            this.lblChecks_GetIsAllowed_Name = new System.Windows.Forms.Label();
            this.btnChecks_GetIsAllowed_SendRequest = new System.Windows.Forms.Button();
            this.lblChecks_GetIsAllowed_Result = new System.Windows.Forms.Label();
            this.txtChecks_GetIsAllowed_Result = new System.Windows.Forms.TextBox();
            this.tabSetIsAllowed = new System.Windows.Forms.TabPage();
            this.chkChecks_SetIsAllowed_Allowed = new System.Windows.Forms.CheckBox();
            this.cboChecks_SetIsAllowed_CheckType = new System.Windows.Forms.ComboBox();
            this.lblChecks_SetIsAllowed_Allowed = new System.Windows.Forms.Label();
            this.lblChecks_SetIsAllowed_CheckType = new System.Windows.Forms.Label();
            this.lblChecks_SetIsAllowed_Result = new System.Windows.Forms.Label();
            this.txtChecks_SetIsAllowed_Name = new System.Windows.Forms.TextBox();
            this.txtChecks_SetIsAllowed_Result = new System.Windows.Forms.TextBox();
            this.lblChecks_SetIsAllowed_Name = new System.Windows.Forms.Label();
            this.btnChecks_SetIsAllowed_SendRequest = new System.Windows.Forms.Button();
            this.tabAITasks = new System.Windows.Forms.TabPage();
            this.tabControl5 = new System.Windows.Forms.TabControl();
            this.tabAIHelloWorld = new System.Windows.Forms.TabPage();
            this.txtAITask_HelloWorld_Result = new System.Windows.Forms.TextBox();
            this.lblAITask_HelloWorld_Result = new System.Windows.Forms.Label();
            this.btnAITask_HelloWorld_SendRequest = new System.Windows.Forms.Button();
            this.tabAIPdfRecognitionProcessPdf = new System.Windows.Forms.TabPage();
            this.txtAITask_TableRecognProcessPdf_Exclusions = new System.Windows.Forms.TextBox();
            this.lblAITask_TableRecognProcessPdf_Exclusions = new System.Windows.Forms.Label();
            this.txtAITask_TableRecognProcessPdf_Selections = new System.Windows.Forms.TextBox();
            this.lblAITask_TableRecognProcessPdf_Selections = new System.Windows.Forms.Label();
            this.chkAITask_TableRecognProcessPdf_Header = new System.Windows.Forms.CheckBox();
            this.txtAITask_TableRecognProcessPdf_File = new System.Windows.Forms.TextBox();
            this.txtAITask_TableRecognProcessPdf_Result = new System.Windows.Forms.TextBox();
            this.btnAITask_TableRecognProcessPdf_File = new System.Windows.Forms.Button();
            this.lblAITask_TableRecognProcessPdf_File = new System.Windows.Forms.Label();
            this.lblAITask_TableRecognProcessPdf_Result = new System.Windows.Forms.Label();
            this.btnAITask_TableRecognProcessPdf_SendRequest = new System.Windows.Forms.Button();
            this.tabAIStatus = new System.Windows.Forms.TabPage();
            this.txtAITask_TableRecognStatus_Key = new System.Windows.Forms.TextBox();
            this.txtAITask_TableRecognStatus_Result = new System.Windows.Forms.TextBox();
            this.lblAITask_TableRecognStatus_Key = new System.Windows.Forms.Label();
            this.lblAITask_TableRecognStatus_Result = new System.Windows.Forms.Label();
            this.btnAITask_TableRecognStatus_SendRequest = new System.Windows.Forms.Button();
            this.tabAIData = new System.Windows.Forms.TabPage();
            this.txtAITask_TableRecognData_Key = new System.Windows.Forms.TextBox();
            this.lblAITask_TableRecognData_Key = new System.Windows.Forms.Label();
            this.btnAITask_TableRecognData_SendRequest = new System.Windows.Forms.Button();
            this.txtAITask_TableRecognData_Result = new System.Windows.Forms.TextBox();
            this.lblAITask_TableRecognData_Result = new System.Windows.Forms.Label();
            this.tabAICreditorRecognition = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.btnAITask_CredRecognProcessPdfBytes_SendRequest = new System.Windows.Forms.Button();
            this.btnAITask_CredRecognProcessPdf_SendRequest = new System.Windows.Forms.Button();
            this.txtAITask_CredRecognProcessPdf_File = new System.Windows.Forms.TextBox();
            this.btnAITask_CredRecognProcessPdf_File = new System.Windows.Forms.Button();
            this.lblAITask_CredRecognProcessPdf_File = new System.Windows.Forms.Label();
            this.txtAITask_CredRecognProcessPdf_Result = new System.Windows.Forms.TextBox();
            this.lblAITask_CredRecognProcessPdf_Result = new System.Windows.Forms.Label();
            this.tabAICreditorSave = new System.Windows.Forms.TabPage();
            this.btnAITask_CredRecognSave_SendRequest = new System.Windows.Forms.Button();
            this.txtAITask_CredRecognSave_CreditorName = new System.Windows.Forms.TextBox();
            this.lblAITask_CredRecognSave_CreditorName = new System.Windows.Forms.Label();
            this.txtAITask_CredRecognSave_Exclusions = new System.Windows.Forms.TextBox();
            this.lblAITask_CredRecognSave_Exclusions = new System.Windows.Forms.Label();
            this.txtAITask_CredRecognSave_Selections = new System.Windows.Forms.TextBox();
            this.lblAITask_CredRecognSave_Selections = new System.Windows.Forms.Label();
            this.txtAITask_CredRecognSave_File = new System.Windows.Forms.TextBox();
            this.btnAITask_CredRecognSave_File = new System.Windows.Forms.Button();
            this.lblAITask_CredRecognSave_File = new System.Windows.Forms.Label();
            this.txtAITask_CredRecognSave_Result = new System.Windows.Forms.TextBox();
            this.lblAITask_CredRecognSave_Result = new System.Windows.Forms.Label();
            this.lblUsers_Authenticate_UserName = new System.Windows.Forms.Label();
            this.lblUsers_Authenticate_Password = new System.Windows.Forms.Label();
            this.btnUsers_Authenticate_SendRequest = new System.Windows.Forms.Button();
            this.txtUsers_Authenticate_UserName = new System.Windows.Forms.TextBox();
            this.txtUsers_Authenticate_Password = new System.Windows.Forms.TextBox();
            this.txtUsers_Authenticate_Result = new System.Windows.Forms.TextBox();
            this.lblUsers_Authenticate_Result = new System.Windows.Forms.Label();
            this.cboUsers_AuthenticateBuiltInUser = new System.Windows.Forms.ComboBox();
            this.lblUsers_Authenticate_BuiltInUser = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.btnTasks_Add_FromDirectory_AddTasks_DirectDBInsert = new System.Windows.Forms.Button();
            this.tcMain.SuspendLayout();
            this.tabUsers.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabUsers_Create.SuspendLayout();
            this.tabUsers_GetList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers_GetList_Result)).BeginInit();
            this.tabUsers_GetById.SuspendLayout();
            this.tabUsersResetPassword.SuspendLayout();
            this.tabCertificate.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.tabCertificate_GetByEmailAddress.SuspendLayout();
            this.tabTasks.SuspendLayout();
            this.tabControl3.SuspendLayout();
            this.tabTask_Add.SuspendLayout();
            this.tabTask_CheckHash.SuspendLayout();
            this.tabTask_GetByID.SuspendLayout();
            this.tabTask_GetById_Simple.SuspendLayout();
            this.tabTask_GetTaskXml.SuspendLayout();
            this.tabTask_SetAsRetrieved.SuspendLayout();
            this.tabTask_ListOpen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTask_ListOpen_Result)).BeginInit();
            this.tabTask_ListFinished.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTask_ListFinished_Result)).BeginInit();
            this.tabTask_Remove.SuspendLayout();
            this.tabTask_Add_FromDirectory.SuspendLayout();
            this.tabDataChanges.SuspendLayout();
            this.tabControl4.SuspendLayout();
            this.tabChange_GetList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChange_GetList_Result)).BeginInit();
            this.tabDataChange_Create.SuspendLayout();
            this.tabChange_GetByID.SuspendLayout();
            this.tabChange_Update.SuspendLayout();
            this.tabDataChange_AddLocal.SuspendLayout();
            this.tabReports.SuspendLayout();
            this.tcReports.SuspendLayout();
            this.tabReports_GetReportList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports_GetList_Result)).BeginInit();
            this.tabReports_GetReport.SuspendLayout();
            this.tabChecks.SuspendLayout();
            this.tcChecks.SuspendLayout();
            this.tabCheckListAll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChecks_ListAll_Result)).BeginInit();
            this.tabCheckListAllowed.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChecks_ListAllowed_Result)).BeginInit();
            this.tabGetIsAllowed.SuspendLayout();
            this.tabSetIsAllowed.SuspendLayout();
            this.tabAITasks.SuspendLayout();
            this.tabControl5.SuspendLayout();
            this.tabAIHelloWorld.SuspendLayout();
            this.tabAIPdfRecognitionProcessPdf.SuspendLayout();
            this.tabAIStatus.SuspendLayout();
            this.tabAIData.SuspendLayout();
            this.tabAICreditorRecognition.SuspendLayout();
            this.tabAICreditorSave.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblApiUrl
            // 
            this.lblApiUrl.AutoSize = true;
            this.lblApiUrl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApiUrl.Location = new System.Drawing.Point(9, 22);
            this.lblApiUrl.Name = "lblApiUrl";
            this.lblApiUrl.Size = new System.Drawing.Size(56, 13);
            this.lblApiUrl.TabIndex = 5;
            this.lblApiUrl.Text = "API URL";
            // 
            // cboApiUrl
            // 
            this.cboApiUrl.FormattingEnabled = true;
            this.cboApiUrl.Location = new System.Drawing.Point(101, 19);
            this.cboApiUrl.Name = "cboApiUrl";
            this.cboApiUrl.Size = new System.Drawing.Size(325, 21);
            this.cboApiUrl.TabIndex = 6;
            this.cboApiUrl.SelectedIndexChanged += new System.EventHandler(this.cboApiUrl_SelectedIndexChanged);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // tcMain
            // 
            this.tcMain.Controls.Add(this.tabUsers);
            this.tcMain.Controls.Add(this.tabCertificate);
            this.tcMain.Controls.Add(this.tabTasks);
            this.tcMain.Controls.Add(this.tabDataChanges);
            this.tcMain.Controls.Add(this.tabReports);
            this.tcMain.Controls.Add(this.tabChecks);
            this.tcMain.Controls.Add(this.tabAITasks);
            this.tcMain.Location = new System.Drawing.Point(12, 151);
            this.tcMain.Name = "tcMain";
            this.tcMain.SelectedIndex = 0;
            this.tcMain.Size = new System.Drawing.Size(1016, 618);
            this.tcMain.TabIndex = 7;
            // 
            // tabUsers
            // 
            this.tabUsers.Controls.Add(this.tabControl1);
            this.tabUsers.Location = new System.Drawing.Point(4, 22);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Padding = new System.Windows.Forms.Padding(3);
            this.tabUsers.Size = new System.Drawing.Size(1008, 592);
            this.tabUsers.TabIndex = 0;
            this.tabUsers.Text = "Users";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabUsers_Create);
            this.tabControl1.Controls.Add(this.tabUsers_GetList);
            this.tabControl1.Controls.Add(this.tabUsers_GetById);
            this.tabControl1.Controls.Add(this.tabUsersResetPassword);
            this.tabControl1.Location = new System.Drawing.Point(8, 6);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(858, 583);
            this.tabControl1.TabIndex = 0;
            // 
            // tabUsers_Create
            // 
            this.tabUsers_Create.Controls.Add(this.cboUsers_Create_UserType);
            this.tabUsers_Create.Controls.Add(this.lblUsers_Create_Result);
            this.tabUsers_Create.Controls.Add(this.txtUsers_Create_Result);
            this.tabUsers_Create.Controls.Add(this.txtUsers_Create_EmailAddress);
            this.tabUsers_Create.Controls.Add(this.txtUsers_Create_FirstName);
            this.tabUsers_Create.Controls.Add(this.txtUsers_Create_LastName);
            this.tabUsers_Create.Controls.Add(this.txtUsers_Create_Password);
            this.tabUsers_Create.Controls.Add(this.txtUsers_Create_UserName);
            this.tabUsers_Create.Controls.Add(this.lblUsers_Create_UserType);
            this.tabUsers_Create.Controls.Add(this.lblUsers_Create_EmailAddress);
            this.tabUsers_Create.Controls.Add(this.lblUsers_Create_FirstName);
            this.tabUsers_Create.Controls.Add(this.lblUsers_Create_LastName);
            this.tabUsers_Create.Controls.Add(this.btnUsers_Create_SendRequest);
            this.tabUsers_Create.Controls.Add(this.lblUsers_Create_Password);
            this.tabUsers_Create.Controls.Add(this.lblUsers_Create_Username);
            this.tabUsers_Create.Location = new System.Drawing.Point(4, 22);
            this.tabUsers_Create.Name = "tabUsers_Create";
            this.tabUsers_Create.Padding = new System.Windows.Forms.Padding(3);
            this.tabUsers_Create.Size = new System.Drawing.Size(850, 557);
            this.tabUsers_Create.TabIndex = 2;
            this.tabUsers_Create.Text = "New user";
            // 
            // cboUsers_Create_UserType
            // 
            this.cboUsers_Create_UserType.FormattingEnabled = true;
            this.cboUsers_Create_UserType.Items.AddRange(new object[] {
            "Administrator",
            "Api",
            "TemplateEditor",
            "Customer"});
            this.cboUsers_Create_UserType.Location = new System.Drawing.Point(95, 73);
            this.cboUsers_Create_UserType.Name = "cboUsers_Create_UserType";
            this.cboUsers_Create_UserType.Size = new System.Drawing.Size(121, 21);
            this.cboUsers_Create_UserType.TabIndex = 30;
            // 
            // lblUsers_Create_Result
            // 
            this.lblUsers_Create_Result.AutoSize = true;
            this.lblUsers_Create_Result.Location = new System.Drawing.Point(7, 208);
            this.lblUsers_Create_Result.Name = "lblUsers_Create_Result";
            this.lblUsers_Create_Result.Size = new System.Drawing.Size(37, 13);
            this.lblUsers_Create_Result.TabIndex = 14;
            this.lblUsers_Create_Result.Text = "Result";
            // 
            // txtUsers_Create_Result
            // 
            this.txtUsers_Create_Result.Location = new System.Drawing.Point(6, 224);
            this.txtUsers_Create_Result.Multiline = true;
            this.txtUsers_Create_Result.Name = "txtUsers_Create_Result";
            this.txtUsers_Create_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtUsers_Create_Result.Size = new System.Drawing.Size(702, 177);
            this.txtUsers_Create_Result.TabIndex = 13;
            this.txtUsers_Create_Result.TabStop = false;
            // 
            // txtUsers_Create_EmailAddress
            // 
            this.txtUsers_Create_EmailAddress.Enabled = false;
            this.txtUsers_Create_EmailAddress.Location = new System.Drawing.Point(95, 161);
            this.txtUsers_Create_EmailAddress.Name = "txtUsers_Create_EmailAddress";
            this.txtUsers_Create_EmailAddress.Size = new System.Drawing.Size(194, 20);
            this.txtUsers_Create_EmailAddress.TabIndex = 7;
            // 
            // txtUsers_Create_FirstName
            // 
            this.txtUsers_Create_FirstName.Location = new System.Drawing.Point(95, 109);
            this.txtUsers_Create_FirstName.Name = "txtUsers_Create_FirstName";
            this.txtUsers_Create_FirstName.Size = new System.Drawing.Size(194, 20);
            this.txtUsers_Create_FirstName.TabIndex = 5;
            // 
            // txtUsers_Create_LastName
            // 
            this.txtUsers_Create_LastName.Location = new System.Drawing.Point(95, 135);
            this.txtUsers_Create_LastName.Name = "txtUsers_Create_LastName";
            this.txtUsers_Create_LastName.Size = new System.Drawing.Size(194, 20);
            this.txtUsers_Create_LastName.TabIndex = 6;
            // 
            // txtUsers_Create_Password
            // 
            this.txtUsers_Create_Password.Location = new System.Drawing.Point(95, 47);
            this.txtUsers_Create_Password.Name = "txtUsers_Create_Password";
            this.txtUsers_Create_Password.Size = new System.Drawing.Size(194, 20);
            this.txtUsers_Create_Password.TabIndex = 3;
            // 
            // txtUsers_Create_UserName
            // 
            this.txtUsers_Create_UserName.Location = new System.Drawing.Point(95, 22);
            this.txtUsers_Create_UserName.Name = "txtUsers_Create_UserName";
            this.txtUsers_Create_UserName.Size = new System.Drawing.Size(194, 20);
            this.txtUsers_Create_UserName.TabIndex = 2;
            // 
            // lblUsers_Create_UserType
            // 
            this.lblUsers_Create_UserType.AutoSize = true;
            this.lblUsers_Create_UserType.Location = new System.Drawing.Point(7, 74);
            this.lblUsers_Create_UserType.Name = "lblUsers_Create_UserType";
            this.lblUsers_Create_UserType.Size = new System.Drawing.Size(52, 13);
            this.lblUsers_Create_UserType.TabIndex = 12;
            this.lblUsers_Create_UserType.Text = "User type";
            // 
            // lblUsers_Create_EmailAddress
            // 
            this.lblUsers_Create_EmailAddress.AutoSize = true;
            this.lblUsers_Create_EmailAddress.Enabled = false;
            this.lblUsers_Create_EmailAddress.Location = new System.Drawing.Point(6, 164);
            this.lblUsers_Create_EmailAddress.Name = "lblUsers_Create_EmailAddress";
            this.lblUsers_Create_EmailAddress.Size = new System.Drawing.Size(75, 13);
            this.lblUsers_Create_EmailAddress.TabIndex = 9;
            this.lblUsers_Create_EmailAddress.Text = "E-mail address";
            // 
            // lblUsers_Create_FirstName
            // 
            this.lblUsers_Create_FirstName.AutoSize = true;
            this.lblUsers_Create_FirstName.Location = new System.Drawing.Point(6, 112);
            this.lblUsers_Create_FirstName.Name = "lblUsers_Create_FirstName";
            this.lblUsers_Create_FirstName.Size = new System.Drawing.Size(55, 13);
            this.lblUsers_Create_FirstName.TabIndex = 7;
            this.lblUsers_Create_FirstName.Text = "First name";
            // 
            // lblUsers_Create_LastName
            // 
            this.lblUsers_Create_LastName.AutoSize = true;
            this.lblUsers_Create_LastName.Location = new System.Drawing.Point(6, 138);
            this.lblUsers_Create_LastName.Name = "lblUsers_Create_LastName";
            this.lblUsers_Create_LastName.Size = new System.Drawing.Size(56, 13);
            this.lblUsers_Create_LastName.TabIndex = 5;
            this.lblUsers_Create_LastName.Text = "Last name";
            // 
            // btnUsers_Create_SendRequest
            // 
            this.btnUsers_Create_SendRequest.Location = new System.Drawing.Point(345, 20);
            this.btnUsers_Create_SendRequest.Name = "btnUsers_Create_SendRequest";
            this.btnUsers_Create_SendRequest.Size = new System.Drawing.Size(75, 23);
            this.btnUsers_Create_SendRequest.TabIndex = 8;
            this.btnUsers_Create_SendRequest.Text = "Register";
            this.btnUsers_Create_SendRequest.UseVisualStyleBackColor = true;
            this.btnUsers_Create_SendRequest.Click += new System.EventHandler(this.btnUsers_Create_SendRequest_Click);
            // 
            // lblUsers_Create_Password
            // 
            this.lblUsers_Create_Password.AutoSize = true;
            this.lblUsers_Create_Password.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsers_Create_Password.Location = new System.Drawing.Point(6, 50);
            this.lblUsers_Create_Password.Name = "lblUsers_Create_Password";
            this.lblUsers_Create_Password.Size = new System.Drawing.Size(61, 13);
            this.lblUsers_Create_Password.TabIndex = 1;
            this.lblUsers_Create_Password.Text = "Password";
            // 
            // lblUsers_Create_Username
            // 
            this.lblUsers_Create_Username.AutoSize = true;
            this.lblUsers_Create_Username.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsers_Create_Username.Location = new System.Drawing.Point(6, 25);
            this.lblUsers_Create_Username.Name = "lblUsers_Create_Username";
            this.lblUsers_Create_Username.Size = new System.Drawing.Size(63, 13);
            this.lblUsers_Create_Username.TabIndex = 0;
            this.lblUsers_Create_Username.Text = "Username";
            // 
            // tabUsers_GetList
            // 
            this.tabUsers_GetList.Controls.Add(this.dgvUsers_GetList_Result);
            this.tabUsers_GetList.Controls.Add(this.lblUsers_GetList_Result);
            this.tabUsers_GetList.Controls.Add(this.txtUsers_GetList_Result);
            this.tabUsers_GetList.Controls.Add(this.btnUsers_GetList_SendRequest);
            this.tabUsers_GetList.Location = new System.Drawing.Point(4, 22);
            this.tabUsers_GetList.Name = "tabUsers_GetList";
            this.tabUsers_GetList.Size = new System.Drawing.Size(850, 557);
            this.tabUsers_GetList.TabIndex = 3;
            this.tabUsers_GetList.Text = "Users list";
            // 
            // dgvUsers_GetList_Result
            // 
            this.dgvUsers_GetList_Result.AllowUserToAddRows = false;
            this.dgvUsers_GetList_Result.AllowUserToDeleteRows = false;
            this.dgvUsers_GetList_Result.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers_GetList_Result.Location = new System.Drawing.Point(6, 68);
            this.dgvUsers_GetList_Result.Name = "dgvUsers_GetList_Result";
            this.dgvUsers_GetList_Result.ReadOnly = true;
            this.dgvUsers_GetList_Result.Size = new System.Drawing.Size(702, 150);
            this.dgvUsers_GetList_Result.TabIndex = 17;
            // 
            // lblUsers_GetList_Result
            // 
            this.lblUsers_GetList_Result.AutoSize = true;
            this.lblUsers_GetList_Result.Location = new System.Drawing.Point(3, 52);
            this.lblUsers_GetList_Result.Name = "lblUsers_GetList_Result";
            this.lblUsers_GetList_Result.Size = new System.Drawing.Size(37, 13);
            this.lblUsers_GetList_Result.TabIndex = 16;
            this.lblUsers_GetList_Result.Text = "Result";
            // 
            // txtUsers_GetList_Result
            // 
            this.txtUsers_GetList_Result.Location = new System.Drawing.Point(6, 224);
            this.txtUsers_GetList_Result.Multiline = true;
            this.txtUsers_GetList_Result.Name = "txtUsers_GetList_Result";
            this.txtUsers_GetList_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtUsers_GetList_Result.Size = new System.Drawing.Size(702, 177);
            this.txtUsers_GetList_Result.TabIndex = 15;
            // 
            // btnUsers_GetList_SendRequest
            // 
            this.btnUsers_GetList_SendRequest.Location = new System.Drawing.Point(6, 18);
            this.btnUsers_GetList_SendRequest.Name = "btnUsers_GetList_SendRequest";
            this.btnUsers_GetList_SendRequest.Size = new System.Drawing.Size(75, 23);
            this.btnUsers_GetList_SendRequest.TabIndex = 0;
            this.btnUsers_GetList_SendRequest.Text = "Get users";
            this.btnUsers_GetList_SendRequest.UseVisualStyleBackColor = true;
            this.btnUsers_GetList_SendRequest.Click += new System.EventHandler(this.btnUsers_GetList_SendRequest_Click);
            // 
            // tabUsers_GetById
            // 
            this.tabUsers_GetById.Controls.Add(this.txtUsers_GetById_ID);
            this.tabUsers_GetById.Controls.Add(this.txtUsers_GetById_Result);
            this.tabUsers_GetById.Controls.Add(this.lblUsers_GetById_ID);
            this.tabUsers_GetById.Controls.Add(this.btnUsers_GetById_SendRequest);
            this.tabUsers_GetById.Controls.Add(this.lblUsers_GetById_Result);
            this.tabUsers_GetById.Location = new System.Drawing.Point(4, 22);
            this.tabUsers_GetById.Name = "tabUsers_GetById";
            this.tabUsers_GetById.Size = new System.Drawing.Size(850, 557);
            this.tabUsers_GetById.TabIndex = 4;
            this.tabUsers_GetById.Text = "Lookup user";
            // 
            // txtUsers_GetById_ID
            // 
            this.txtUsers_GetById_ID.Location = new System.Drawing.Point(95, 22);
            this.txtUsers_GetById_ID.Name = "txtUsers_GetById_ID";
            this.txtUsers_GetById_ID.Size = new System.Drawing.Size(194, 20);
            this.txtUsers_GetById_ID.TabIndex = 21;
            this.txtUsers_GetById_ID.Text = "1";
            // 
            // txtUsers_GetById_Result
            // 
            this.txtUsers_GetById_Result.Location = new System.Drawing.Point(6, 224);
            this.txtUsers_GetById_Result.Multiline = true;
            this.txtUsers_GetById_Result.Name = "txtUsers_GetById_Result";
            this.txtUsers_GetById_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtUsers_GetById_Result.Size = new System.Drawing.Size(702, 177);
            this.txtUsers_GetById_Result.TabIndex = 17;
            // 
            // lblUsers_GetById_ID
            // 
            this.lblUsers_GetById_ID.AutoSize = true;
            this.lblUsers_GetById_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsers_GetById_ID.Location = new System.Drawing.Point(6, 25);
            this.lblUsers_GetById_ID.Name = "lblUsers_GetById_ID";
            this.lblUsers_GetById_ID.Size = new System.Drawing.Size(20, 13);
            this.lblUsers_GetById_ID.TabIndex = 20;
            this.lblUsers_GetById_ID.Text = "ID";
            // 
            // btnUsers_GetById_SendRequest
            // 
            this.btnUsers_GetById_SendRequest.Location = new System.Drawing.Point(345, 20);
            this.btnUsers_GetById_SendRequest.Name = "btnUsers_GetById_SendRequest";
            this.btnUsers_GetById_SendRequest.Size = new System.Drawing.Size(75, 23);
            this.btnUsers_GetById_SendRequest.TabIndex = 19;
            this.btnUsers_GetById_SendRequest.Text = "Get user";
            this.btnUsers_GetById_SendRequest.UseVisualStyleBackColor = true;
            this.btnUsers_GetById_SendRequest.Click += new System.EventHandler(this.btnUsers_GetById_SendRequest_Click);
            // 
            // lblUsers_GetById_Result
            // 
            this.lblUsers_GetById_Result.AutoSize = true;
            this.lblUsers_GetById_Result.Location = new System.Drawing.Point(7, 208);
            this.lblUsers_GetById_Result.Name = "lblUsers_GetById_Result";
            this.lblUsers_GetById_Result.Size = new System.Drawing.Size(37, 13);
            this.lblUsers_GetById_Result.TabIndex = 18;
            this.lblUsers_GetById_Result.Text = "Result";
            // 
            // tabUsersResetPassword
            // 
            this.tabUsersResetPassword.BackColor = System.Drawing.SystemColors.Control;
            this.tabUsersResetPassword.Controls.Add(this.lblUsers_ResetPassword_Result);
            this.tabUsersResetPassword.Controls.Add(this.txtUsers_ResetPassword_Result);
            this.tabUsersResetPassword.Controls.Add(this.txtUsers_ResetPassword_Password);
            this.tabUsersResetPassword.Controls.Add(this.txtUsers_ResetPassword_Username);
            this.tabUsersResetPassword.Controls.Add(this.btnUsers_ResetPassword_SendRequest);
            this.tabUsersResetPassword.Controls.Add(this.lblUsers_ResetPassword_Password);
            this.tabUsersResetPassword.Controls.Add(this.lblUsers_ResetPassword_Username);
            this.tabUsersResetPassword.Location = new System.Drawing.Point(4, 22);
            this.tabUsersResetPassword.Name = "tabUsersResetPassword";
            this.tabUsersResetPassword.Size = new System.Drawing.Size(850, 557);
            this.tabUsersResetPassword.TabIndex = 5;
            this.tabUsersResetPassword.Text = "Reset password";
            // 
            // lblUsers_ResetPassword_Result
            // 
            this.lblUsers_ResetPassword_Result.AutoSize = true;
            this.lblUsers_ResetPassword_Result.Location = new System.Drawing.Point(7, 208);
            this.lblUsers_ResetPassword_Result.Name = "lblUsers_ResetPassword_Result";
            this.lblUsers_ResetPassword_Result.Size = new System.Drawing.Size(37, 13);
            this.lblUsers_ResetPassword_Result.TabIndex = 16;
            this.lblUsers_ResetPassword_Result.Text = "Result";
            // 
            // txtUsers_ResetPassword_Result
            // 
            this.txtUsers_ResetPassword_Result.Location = new System.Drawing.Point(6, 224);
            this.txtUsers_ResetPassword_Result.Multiline = true;
            this.txtUsers_ResetPassword_Result.Name = "txtUsers_ResetPassword_Result";
            this.txtUsers_ResetPassword_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtUsers_ResetPassword_Result.Size = new System.Drawing.Size(702, 177);
            this.txtUsers_ResetPassword_Result.TabIndex = 15;
            this.txtUsers_ResetPassword_Result.TabStop = false;
            // 
            // txtUsers_ResetPassword_Password
            // 
            this.txtUsers_ResetPassword_Password.Location = new System.Drawing.Point(95, 47);
            this.txtUsers_ResetPassword_Password.Name = "txtUsers_ResetPassword_Password";
            this.txtUsers_ResetPassword_Password.Size = new System.Drawing.Size(194, 20);
            this.txtUsers_ResetPassword_Password.TabIndex = 12;
            // 
            // txtUsers_ResetPassword_Username
            // 
            this.txtUsers_ResetPassword_Username.Location = new System.Drawing.Point(95, 22);
            this.txtUsers_ResetPassword_Username.Name = "txtUsers_ResetPassword_Username";
            this.txtUsers_ResetPassword_Username.Size = new System.Drawing.Size(194, 20);
            this.txtUsers_ResetPassword_Username.TabIndex = 11;
            // 
            // btnUsers_ResetPassword_SendRequest
            // 
            this.btnUsers_ResetPassword_SendRequest.Location = new System.Drawing.Point(345, 20);
            this.btnUsers_ResetPassword_SendRequest.Name = "btnUsers_ResetPassword_SendRequest";
            this.btnUsers_ResetPassword_SendRequest.Size = new System.Drawing.Size(98, 23);
            this.btnUsers_ResetPassword_SendRequest.TabIndex = 13;
            this.btnUsers_ResetPassword_SendRequest.Text = "Reset password";
            this.btnUsers_ResetPassword_SendRequest.UseVisualStyleBackColor = true;
            this.btnUsers_ResetPassword_SendRequest.Click += new System.EventHandler(this.btnUsers_ResetPassword_SendRequest_Click);
            // 
            // lblUsers_ResetPassword_Password
            // 
            this.lblUsers_ResetPassword_Password.AutoSize = true;
            this.lblUsers_ResetPassword_Password.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsers_ResetPassword_Password.Location = new System.Drawing.Point(6, 50);
            this.lblUsers_ResetPassword_Password.Name = "lblUsers_ResetPassword_Password";
            this.lblUsers_ResetPassword_Password.Size = new System.Drawing.Size(61, 13);
            this.lblUsers_ResetPassword_Password.TabIndex = 10;
            this.lblUsers_ResetPassword_Password.Text = "Password";
            // 
            // lblUsers_ResetPassword_Username
            // 
            this.lblUsers_ResetPassword_Username.AutoSize = true;
            this.lblUsers_ResetPassword_Username.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsers_ResetPassword_Username.Location = new System.Drawing.Point(6, 25);
            this.lblUsers_ResetPassword_Username.Name = "lblUsers_ResetPassword_Username";
            this.lblUsers_ResetPassword_Username.Size = new System.Drawing.Size(63, 13);
            this.lblUsers_ResetPassword_Username.TabIndex = 9;
            this.lblUsers_ResetPassword_Username.Text = "Username";
            // 
            // tabCertificate
            // 
            this.tabCertificate.Controls.Add(this.tabControl2);
            this.tabCertificate.Location = new System.Drawing.Point(4, 22);
            this.tabCertificate.Name = "tabCertificate";
            this.tabCertificate.Padding = new System.Windows.Forms.Padding(3);
            this.tabCertificate.Size = new System.Drawing.Size(1008, 592);
            this.tabCertificate.TabIndex = 1;
            this.tabCertificate.Text = "Certificate";
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tabCertificate_GetByEmailAddress);
            this.tabControl2.Location = new System.Drawing.Point(8, 6);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(858, 583);
            this.tabControl2.TabIndex = 0;
            // 
            // tabCertificate_GetByEmailAddress
            // 
            this.tabCertificate_GetByEmailAddress.Controls.Add(this.txtCertificate_GetByEmailAddress_EmailAddress);
            this.tabCertificate_GetByEmailAddress.Controls.Add(this.txtCertificate_GetByEmailAddress_Result);
            this.tabCertificate_GetByEmailAddress.Controls.Add(this.lblCertificate_GetByEmailAddress_EmailAddress);
            this.tabCertificate_GetByEmailAddress.Controls.Add(this.btnCertificate_GetByEmailAddress_SendRequest);
            this.tabCertificate_GetByEmailAddress.Controls.Add(this.lblCertificate_GetByEmailAddress_Result);
            this.tabCertificate_GetByEmailAddress.Location = new System.Drawing.Point(4, 22);
            this.tabCertificate_GetByEmailAddress.Name = "tabCertificate_GetByEmailAddress";
            this.tabCertificate_GetByEmailAddress.Size = new System.Drawing.Size(850, 557);
            this.tabCertificate_GetByEmailAddress.TabIndex = 5;
            this.tabCertificate_GetByEmailAddress.Text = "Get certificate";
            // 
            // txtCertificate_GetByEmailAddress_EmailAddress
            // 
            this.txtCertificate_GetByEmailAddress_EmailAddress.Location = new System.Drawing.Point(95, 15);
            this.txtCertificate_GetByEmailAddress_EmailAddress.Name = "txtCertificate_GetByEmailAddress_EmailAddress";
            this.txtCertificate_GetByEmailAddress_EmailAddress.Size = new System.Drawing.Size(194, 20);
            this.txtCertificate_GetByEmailAddress_EmailAddress.TabIndex = 26;
            this.txtCertificate_GetByEmailAddress_EmailAddress.Text = "gido@kcn.net";
            // 
            // txtCertificate_GetByEmailAddress_Result
            // 
            this.txtCertificate_GetByEmailAddress_Result.Location = new System.Drawing.Point(6, 217);
            this.txtCertificate_GetByEmailAddress_Result.Multiline = true;
            this.txtCertificate_GetByEmailAddress_Result.Name = "txtCertificate_GetByEmailAddress_Result";
            this.txtCertificate_GetByEmailAddress_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtCertificate_GetByEmailAddress_Result.Size = new System.Drawing.Size(702, 177);
            this.txtCertificate_GetByEmailAddress_Result.TabIndex = 22;
            // 
            // lblCertificate_GetByEmailAddress_EmailAddress
            // 
            this.lblCertificate_GetByEmailAddress_EmailAddress.AutoSize = true;
            this.lblCertificate_GetByEmailAddress_EmailAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCertificate_GetByEmailAddress_EmailAddress.Location = new System.Drawing.Point(6, 18);
            this.lblCertificate_GetByEmailAddress_EmailAddress.Name = "lblCertificate_GetByEmailAddress_EmailAddress";
            this.lblCertificate_GetByEmailAddress_EmailAddress.Size = new System.Drawing.Size(85, 13);
            this.lblCertificate_GetByEmailAddress_EmailAddress.TabIndex = 25;
            this.lblCertificate_GetByEmailAddress_EmailAddress.Text = "Email address";
            // 
            // btnCertificate_GetByEmailAddress_SendRequest
            // 
            this.btnCertificate_GetByEmailAddress_SendRequest.Location = new System.Drawing.Point(345, 13);
            this.btnCertificate_GetByEmailAddress_SendRequest.Name = "btnCertificate_GetByEmailAddress_SendRequest";
            this.btnCertificate_GetByEmailAddress_SendRequest.Size = new System.Drawing.Size(81, 23);
            this.btnCertificate_GetByEmailAddress_SendRequest.TabIndex = 24;
            this.btnCertificate_GetByEmailAddress_SendRequest.Text = "Get certificate";
            this.btnCertificate_GetByEmailAddress_SendRequest.UseVisualStyleBackColor = true;
            this.btnCertificate_GetByEmailAddress_SendRequest.Click += new System.EventHandler(this.btnCertificate_GetByEmailAddress_SendRequest_Click);
            // 
            // lblCertificate_GetByEmailAddress_Result
            // 
            this.lblCertificate_GetByEmailAddress_Result.AutoSize = true;
            this.lblCertificate_GetByEmailAddress_Result.Location = new System.Drawing.Point(7, 201);
            this.lblCertificate_GetByEmailAddress_Result.Name = "lblCertificate_GetByEmailAddress_Result";
            this.lblCertificate_GetByEmailAddress_Result.Size = new System.Drawing.Size(37, 13);
            this.lblCertificate_GetByEmailAddress_Result.TabIndex = 23;
            this.lblCertificate_GetByEmailAddress_Result.Text = "Result";
            // 
            // tabTasks
            // 
            this.tabTasks.Controls.Add(this.tabControl3);
            this.tabTasks.Location = new System.Drawing.Point(4, 22);
            this.tabTasks.Name = "tabTasks";
            this.tabTasks.Size = new System.Drawing.Size(1008, 592);
            this.tabTasks.TabIndex = 2;
            this.tabTasks.Text = "Tasks";
            // 
            // tabControl3
            // 
            this.tabControl3.Controls.Add(this.tabTask_Add);
            this.tabControl3.Controls.Add(this.tabTask_CheckHash);
            this.tabControl3.Controls.Add(this.tabTask_GetByID);
            this.tabControl3.Controls.Add(this.tabTask_GetById_Simple);
            this.tabControl3.Controls.Add(this.tabTask_GetTaskXml);
            this.tabControl3.Controls.Add(this.tabTask_SetAsRetrieved);
            this.tabControl3.Controls.Add(this.tabTask_ListOpen);
            this.tabControl3.Controls.Add(this.tabTask_ListFinished);
            this.tabControl3.Controls.Add(this.tabTask_Remove);
            this.tabControl3.Controls.Add(this.tabTask_Add_FromDirectory);
            this.tabControl3.Location = new System.Drawing.Point(8, 6);
            this.tabControl3.Name = "tabControl3";
            this.tabControl3.SelectedIndex = 0;
            this.tabControl3.Size = new System.Drawing.Size(994, 583);
            this.tabControl3.TabIndex = 0;
            // 
            // tabTask_Add
            // 
            this.tabTask_Add.Controls.Add(this.btnTask_Add_DirectDBInsert);
            this.tabTask_Add.Controls.Add(this.llRegExTester);
            this.tabTask_Add.Controls.Add(this.lblTask_Add_ContractNrRegEx);
            this.tabTask_Add.Controls.Add(this.txtTask_Add_ContractNrRegEx);
            this.tabTask_Add.Controls.Add(this.txtTask_Add_ProjectNrRegEx);
            this.tabTask_Add.Controls.Add(this.lblTask_Add_ProjectNrRegEx);
            this.tabTask_Add.Controls.Add(this.txtTask_Add_CustomRegEx3);
            this.tabTask_Add.Controls.Add(this.txtTask_Add_CustomRegEx2);
            this.tabTask_Add.Controls.Add(this.lblTask_Add_CustomRegEx3);
            this.tabTask_Add.Controls.Add(this.txtTask_Add_CustomRegEx1);
            this.tabTask_Add.Controls.Add(this.lblTask_Add_CustomRegEx2);
            this.tabTask_Add.Controls.Add(this.lblTask_Add_CustomRegEx1);
            this.tabTask_Add.Controls.Add(this.txtTask_Add_ExportInfo);
            this.tabTask_Add.Controls.Add(this.lblTask_Add_ExportInfo);
            this.tabTask_Add.Controls.Add(this.txtTask_Add_CustomerSpecific);
            this.tabTask_Add.Controls.Add(this.lblTask_Add_CustomerSpecific);
            this.tabTask_Add.Controls.Add(this.chkIsLive);
            this.tabTask_Add.Controls.Add(this.chkIsActive);
            this.tabTask_Add.Controls.Add(this.txtTask_Add_Administration);
            this.tabTask_Add.Controls.Add(this.lblAdministration);
            this.tabTask_Add.Controls.Add(this.txtTask_Add_EmailAddress);
            this.tabTask_Add.Controls.Add(this.lblTask_Add_EmailAddress);
            this.tabTask_Add.Controls.Add(this.txtTask_Add_PORegEx);
            this.tabTask_Add.Controls.Add(this.txtTask_Add_VAT);
            this.tabTask_Add.Controls.Add(this.txtTask_Add_IBAN);
            this.tabTask_Add.Controls.Add(this.txtTask_Add_TaskName);
            this.tabTask_Add.Controls.Add(this.txtTask_Add_FileName);
            this.tabTask_Add.Controls.Add(this.txtTask_Add_File);
            this.tabTask_Add.Controls.Add(this.txtTask_Add_CustomerID);
            this.tabTask_Add.Controls.Add(this.txtTask_Add_Result);
            this.tabTask_Add.Controls.Add(this.txtTask_Add_ProcessID);
            this.tabTask_Add.Controls.Add(this.txtTask_Add_ClassificationID);
            this.tabTask_Add.Controls.Add(this.lblTask_Add_PORegEx);
            this.tabTask_Add.Controls.Add(this.lblTask_Add_VAT);
            this.tabTask_Add.Controls.Add(this.lblTask_Add_IBAN);
            this.tabTask_Add.Controls.Add(this.lblTask_Add_TaskName);
            this.tabTask_Add.Controls.Add(this.lblTask_Add_FileName);
            this.tabTask_Add.Controls.Add(this.btnTask_Add_File);
            this.tabTask_Add.Controls.Add(this.lblTask_Add_File);
            this.tabTask_Add.Controls.Add(this.lblTask_Add_CustomerID);
            this.tabTask_Add.Controls.Add(this.lblTask_Add_Result);
            this.tabTask_Add.Controls.Add(this.btnTask_Add_SendRequest);
            this.tabTask_Add.Controls.Add(this.lblTask_Add_ProcessID);
            this.tabTask_Add.Controls.Add(this.lblTask_Add_ClassificationID);
            this.tabTask_Add.Location = new System.Drawing.Point(4, 22);
            this.tabTask_Add.Name = "tabTask_Add";
            this.tabTask_Add.Size = new System.Drawing.Size(986, 557);
            this.tabTask_Add.TabIndex = 42;
            this.tabTask_Add.Text = "Add Task";
            this.tabTask_Add.UseVisualStyleBackColor = true;
            // 
            // btnTask_Add_DirectDBInsert
            // 
            this.btnTask_Add_DirectDBInsert.Location = new System.Drawing.Point(728, 280);
            this.btnTask_Add_DirectDBInsert.Name = "btnTask_Add_DirectDBInsert";
            this.btnTask_Add_DirectDBInsert.Size = new System.Drawing.Size(144, 23);
            this.btnTask_Add_DirectDBInsert.TabIndex = 70;
            this.btnTask_Add_DirectDBInsert.Text = "Add task (database)";
            this.btnTask_Add_DirectDBInsert.UseVisualStyleBackColor = true;
            this.btnTask_Add_DirectDBInsert.Click += new System.EventHandler(this.btnTask_Add_DirectDBInsert_Click);
            // 
            // llRegExTester
            // 
            this.llRegExTester.AutoSize = true;
            this.llRegExTester.Location = new System.Drawing.Point(688, 162);
            this.llRegExTester.Name = "llRegExTester";
            this.llRegExTester.Size = new System.Drawing.Size(100, 13);
            this.llRegExTester.TabIndex = 69;
            this.llRegExTester.TabStop = true;
            this.llRegExTester.Text = ".NET RegEx Tester";
            this.llRegExTester.VisitedLinkColor = System.Drawing.Color.Blue;
            this.llRegExTester.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llRegExTester_LinkClicked);
            // 
            // lblTask_Add_ContractNrRegEx
            // 
            this.lblTask_Add_ContractNrRegEx.AutoSize = true;
            this.lblTask_Add_ContractNrRegEx.Location = new System.Drawing.Point(688, 58);
            this.lblTask_Add_ContractNrRegEx.Name = "lblTask_Add_ContractNrRegEx";
            this.lblTask_Add_ContractNrRegEx.Size = new System.Drawing.Size(93, 13);
            this.lblTask_Add_ContractNrRegEx.TabIndex = 68;
            this.lblTask_Add_ContractNrRegEx.Text = "ContractNr RegEx";
            // 
            // txtTask_Add_ContractNrRegEx
            // 
            this.txtTask_Add_ContractNrRegEx.Location = new System.Drawing.Point(781, 55);
            this.txtTask_Add_ContractNrRegEx.Name = "txtTask_Add_ContractNrRegEx";
            this.txtTask_Add_ContractNrRegEx.Size = new System.Drawing.Size(194, 20);
            this.txtTask_Add_ContractNrRegEx.TabIndex = 67;
            // 
            // txtTask_Add_ProjectNrRegEx
            // 
            this.txtTask_Add_ProjectNrRegEx.Location = new System.Drawing.Point(781, 29);
            this.txtTask_Add_ProjectNrRegEx.Name = "txtTask_Add_ProjectNrRegEx";
            this.txtTask_Add_ProjectNrRegEx.Size = new System.Drawing.Size(194, 20);
            this.txtTask_Add_ProjectNrRegEx.TabIndex = 66;
            // 
            // lblTask_Add_ProjectNrRegEx
            // 
            this.lblTask_Add_ProjectNrRegEx.AutoSize = true;
            this.lblTask_Add_ProjectNrRegEx.Location = new System.Drawing.Point(688, 32);
            this.lblTask_Add_ProjectNrRegEx.Name = "lblTask_Add_ProjectNrRegEx";
            this.lblTask_Add_ProjectNrRegEx.Size = new System.Drawing.Size(86, 13);
            this.lblTask_Add_ProjectNrRegEx.TabIndex = 65;
            this.lblTask_Add_ProjectNrRegEx.Text = "ProjectNr RegEx";
            // 
            // txtTask_Add_CustomRegEx3
            // 
            this.txtTask_Add_CustomRegEx3.Location = new System.Drawing.Point(781, 133);
            this.txtTask_Add_CustomRegEx3.Name = "txtTask_Add_CustomRegEx3";
            this.txtTask_Add_CustomRegEx3.Size = new System.Drawing.Size(194, 20);
            this.txtTask_Add_CustomRegEx3.TabIndex = 64;
            // 
            // txtTask_Add_CustomRegEx2
            // 
            this.txtTask_Add_CustomRegEx2.Location = new System.Drawing.Point(781, 107);
            this.txtTask_Add_CustomRegEx2.Name = "txtTask_Add_CustomRegEx2";
            this.txtTask_Add_CustomRegEx2.Size = new System.Drawing.Size(194, 20);
            this.txtTask_Add_CustomRegEx2.TabIndex = 63;
            // 
            // lblTask_Add_CustomRegEx3
            // 
            this.lblTask_Add_CustomRegEx3.AutoSize = true;
            this.lblTask_Add_CustomRegEx3.Location = new System.Drawing.Point(688, 136);
            this.lblTask_Add_CustomRegEx3.Name = "lblTask_Add_CustomRegEx3";
            this.lblTask_Add_CustomRegEx3.Size = new System.Drawing.Size(86, 13);
            this.lblTask_Add_CustomRegEx3.TabIndex = 62;
            this.lblTask_Add_CustomRegEx3.Text = "Custom RegEx 3";
            // 
            // txtTask_Add_CustomRegEx1
            // 
            this.txtTask_Add_CustomRegEx1.Location = new System.Drawing.Point(781, 81);
            this.txtTask_Add_CustomRegEx1.Name = "txtTask_Add_CustomRegEx1";
            this.txtTask_Add_CustomRegEx1.Size = new System.Drawing.Size(194, 20);
            this.txtTask_Add_CustomRegEx1.TabIndex = 61;
            // 
            // lblTask_Add_CustomRegEx2
            // 
            this.lblTask_Add_CustomRegEx2.AutoSize = true;
            this.lblTask_Add_CustomRegEx2.Location = new System.Drawing.Point(688, 110);
            this.lblTask_Add_CustomRegEx2.Name = "lblTask_Add_CustomRegEx2";
            this.lblTask_Add_CustomRegEx2.Size = new System.Drawing.Size(86, 13);
            this.lblTask_Add_CustomRegEx2.TabIndex = 60;
            this.lblTask_Add_CustomRegEx2.Text = "Custom RegEx 2";
            // 
            // lblTask_Add_CustomRegEx1
            // 
            this.lblTask_Add_CustomRegEx1.AutoSize = true;
            this.lblTask_Add_CustomRegEx1.Location = new System.Drawing.Point(688, 84);
            this.lblTask_Add_CustomRegEx1.Name = "lblTask_Add_CustomRegEx1";
            this.lblTask_Add_CustomRegEx1.Size = new System.Drawing.Size(86, 13);
            this.lblTask_Add_CustomRegEx1.TabIndex = 59;
            this.lblTask_Add_CustomRegEx1.Text = "Custom RegEx 1";
            // 
            // txtTask_Add_ExportInfo
            // 
            this.txtTask_Add_ExportInfo.Location = new System.Drawing.Point(438, 133);
            this.txtTask_Add_ExportInfo.Multiline = true;
            this.txtTask_Add_ExportInfo.Name = "txtTask_Add_ExportInfo";
            this.txtTask_Add_ExportInfo.Size = new System.Drawing.Size(194, 73);
            this.txtTask_Add_ExportInfo.TabIndex = 58;
            // 
            // lblTask_Add_ExportInfo
            // 
            this.lblTask_Add_ExportInfo.AutoSize = true;
            this.lblTask_Add_ExportInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_Add_ExportInfo.Location = new System.Drawing.Point(350, 136);
            this.lblTask_Add_ExportInfo.Name = "lblTask_Add_ExportInfo";
            this.lblTask_Add_ExportInfo.Size = new System.Drawing.Size(57, 26);
            this.lblTask_Add_ExportInfo.TabIndex = 57;
            this.lblTask_Add_ExportInfo.Text = "Export info\r\n(JSON)";
            // 
            // txtTask_Add_CustomerSpecific
            // 
            this.txtTask_Add_CustomerSpecific.Location = new System.Drawing.Point(95, 133);
            this.txtTask_Add_CustomerSpecific.Multiline = true;
            this.txtTask_Add_CustomerSpecific.Name = "txtTask_Add_CustomerSpecific";
            this.txtTask_Add_CustomerSpecific.Size = new System.Drawing.Size(194, 73);
            this.txtTask_Add_CustomerSpecific.TabIndex = 56;
            this.txtTask_Add_CustomerSpecific.Text = resources.GetString("txtTask_Add_CustomerSpecific.Text");
            // 
            // lblTask_Add_CustomerSpecific
            // 
            this.lblTask_Add_CustomerSpecific.AutoSize = true;
            this.lblTask_Add_CustomerSpecific.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_Add_CustomerSpecific.Location = new System.Drawing.Point(7, 136);
            this.lblTask_Add_CustomerSpecific.Name = "lblTask_Add_CustomerSpecific";
            this.lblTask_Add_CustomerSpecific.Size = new System.Drawing.Size(51, 39);
            this.lblTask_Add_CustomerSpecific.TabIndex = 55;
            this.lblTask_Add_CustomerSpecific.Text = "Customer\r\nspecific\r\n(JSON)";
            // 
            // chkIsLive
            // 
            this.chkIsLive.AutoSize = true;
            this.chkIsLive.Location = new System.Drawing.Point(825, 189);
            this.chkIsLive.Name = "chkIsLive";
            this.chkIsLive.Size = new System.Drawing.Size(95, 17);
            this.chkIsLive.TabIndex = 54;
            this.chkIsLive.Text = "Customer live?";
            this.chkIsLive.UseVisualStyleBackColor = true;
            // 
            // chkIsActive
            // 
            this.chkIsActive.AutoSize = true;
            this.chkIsActive.Location = new System.Drawing.Point(691, 189);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Size = new System.Drawing.Size(108, 17);
            this.chkIsActive.TabIndex = 53;
            this.chkIsActive.Text = "Customer active?";
            this.chkIsActive.UseVisualStyleBackColor = true;
            // 
            // txtTask_Add_Administration
            // 
            this.txtTask_Add_Administration.Location = new System.Drawing.Point(438, 81);
            this.txtTask_Add_Administration.Name = "txtTask_Add_Administration";
            this.txtTask_Add_Administration.Size = new System.Drawing.Size(194, 20);
            this.txtTask_Add_Administration.TabIndex = 52;
            // 
            // lblAdministration
            // 
            this.lblAdministration.AutoSize = true;
            this.lblAdministration.Location = new System.Drawing.Point(349, 84);
            this.lblAdministration.Name = "lblAdministration";
            this.lblAdministration.Size = new System.Drawing.Size(72, 13);
            this.lblAdministration.TabIndex = 51;
            this.lblAdministration.Text = "Administration";
            // 
            // txtTask_Add_EmailAddress
            // 
            this.txtTask_Add_EmailAddress.Location = new System.Drawing.Point(438, 107);
            this.txtTask_Add_EmailAddress.Name = "txtTask_Add_EmailAddress";
            this.txtTask_Add_EmailAddress.Size = new System.Drawing.Size(194, 20);
            this.txtTask_Add_EmailAddress.TabIndex = 50;
            // 
            // lblTask_Add_EmailAddress
            // 
            this.lblTask_Add_EmailAddress.AutoSize = true;
            this.lblTask_Add_EmailAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_Add_EmailAddress.Location = new System.Drawing.Point(349, 111);
            this.lblTask_Add_EmailAddress.Name = "lblTask_Add_EmailAddress";
            this.lblTask_Add_EmailAddress.Size = new System.Drawing.Size(72, 13);
            this.lblTask_Add_EmailAddress.TabIndex = 49;
            this.lblTask_Add_EmailAddress.Text = "Email address";
            // 
            // txtTask_Add_PORegEx
            // 
            this.txtTask_Add_PORegEx.Location = new System.Drawing.Point(781, 4);
            this.txtTask_Add_PORegEx.Name = "txtTask_Add_PORegEx";
            this.txtTask_Add_PORegEx.Size = new System.Drawing.Size(194, 20);
            this.txtTask_Add_PORegEx.TabIndex = 48;
            this.txtTask_Add_PORegEx.Text = "\\b[^>]*>(.*?)";
            // 
            // txtTask_Add_VAT
            // 
            this.txtTask_Add_VAT.Location = new System.Drawing.Point(95, 107);
            this.txtTask_Add_VAT.Name = "txtTask_Add_VAT";
            this.txtTask_Add_VAT.Size = new System.Drawing.Size(194, 20);
            this.txtTask_Add_VAT.TabIndex = 46;
            this.txtTask_Add_VAT.Text = "NL818382120B02,NL808683640B02";
            // 
            // txtTask_Add_IBAN
            // 
            this.txtTask_Add_IBAN.Location = new System.Drawing.Point(95, 81);
            this.txtTask_Add_IBAN.Name = "txtTask_Add_IBAN";
            this.txtTask_Add_IBAN.Size = new System.Drawing.Size(194, 20);
            this.txtTask_Add_IBAN.TabIndex = 44;
            this.txtTask_Add_IBAN.Text = "NL91INGB0659012308,NL80INGB0996114084";
            // 
            // txtTask_Add_TaskName
            // 
            this.txtTask_Add_TaskName.Location = new System.Drawing.Point(438, 55);
            this.txtTask_Add_TaskName.Name = "txtTask_Add_TaskName";
            this.txtTask_Add_TaskName.Size = new System.Drawing.Size(194, 20);
            this.txtTask_Add_TaskName.TabIndex = 42;
            this.txtTask_Add_TaskName.Text = "APIConnector";
            // 
            // txtTask_Add_FileName
            // 
            this.txtTask_Add_FileName.Location = new System.Drawing.Point(95, 29);
            this.txtTask_Add_FileName.Name = "txtTask_Add_FileName";
            this.txtTask_Add_FileName.Size = new System.Drawing.Size(194, 20);
            this.txtTask_Add_FileName.TabIndex = 40;
            // 
            // txtTask_Add_File
            // 
            this.txtTask_Add_File.Location = new System.Drawing.Point(95, 3);
            this.txtTask_Add_File.Name = "txtTask_Add_File";
            this.txtTask_Add_File.Size = new System.Drawing.Size(194, 20);
            this.txtTask_Add_File.TabIndex = 37;
            // 
            // txtTask_Add_CustomerID
            // 
            this.txtTask_Add_CustomerID.Location = new System.Drawing.Point(438, 30);
            this.txtTask_Add_CustomerID.Name = "txtTask_Add_CustomerID";
            this.txtTask_Add_CustomerID.Size = new System.Drawing.Size(194, 20);
            this.txtTask_Add_CustomerID.TabIndex = 35;
            this.txtTask_Add_CustomerID.Text = "042E888C-E46C-4E19-B15F-D54AF243DADA";
            // 
            // txtTask_Add_Result
            // 
            this.txtTask_Add_Result.Location = new System.Drawing.Point(6, 251);
            this.txtTask_Add_Result.Multiline = true;
            this.txtTask_Add_Result.Name = "txtTask_Add_Result";
            this.txtTask_Add_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtTask_Add_Result.Size = new System.Drawing.Size(702, 177);
            this.txtTask_Add_Result.TabIndex = 32;
            this.txtTask_Add_Result.TabStop = false;
            // 
            // txtTask_Add_ProcessID
            // 
            this.txtTask_Add_ProcessID.Location = new System.Drawing.Point(95, 55);
            this.txtTask_Add_ProcessID.Name = "txtTask_Add_ProcessID";
            this.txtTask_Add_ProcessID.Size = new System.Drawing.Size(194, 20);
            this.txtTask_Add_ProcessID.TabIndex = 30;
            this.txtTask_Add_ProcessID.Text = "101";
            // 
            // txtTask_Add_ClassificationID
            // 
            this.txtTask_Add_ClassificationID.Location = new System.Drawing.Point(438, 4);
            this.txtTask_Add_ClassificationID.Name = "txtTask_Add_ClassificationID";
            this.txtTask_Add_ClassificationID.Size = new System.Drawing.Size(194, 20);
            this.txtTask_Add_ClassificationID.TabIndex = 29;
            // 
            // lblTask_Add_PORegEx
            // 
            this.lblTask_Add_PORegEx.AutoSize = true;
            this.lblTask_Add_PORegEx.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_Add_PORegEx.Location = new System.Drawing.Point(688, 7);
            this.lblTask_Add_PORegEx.Name = "lblTask_Add_PORegEx";
            this.lblTask_Add_PORegEx.Size = new System.Drawing.Size(57, 13);
            this.lblTask_Add_PORegEx.TabIndex = 47;
            this.lblTask_Add_PORegEx.Text = "PO RegEx";
            // 
            // lblTask_Add_VAT
            // 
            this.lblTask_Add_VAT.AutoSize = true;
            this.lblTask_Add_VAT.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_Add_VAT.Location = new System.Drawing.Point(6, 110);
            this.lblTask_Add_VAT.Name = "lblTask_Add_VAT";
            this.lblTask_Add_VAT.Size = new System.Drawing.Size(28, 13);
            this.lblTask_Add_VAT.TabIndex = 45;
            this.lblTask_Add_VAT.Text = "VAT";
            // 
            // lblTask_Add_IBAN
            // 
            this.lblTask_Add_IBAN.AutoSize = true;
            this.lblTask_Add_IBAN.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_Add_IBAN.Location = new System.Drawing.Point(6, 84);
            this.lblTask_Add_IBAN.Name = "lblTask_Add_IBAN";
            this.lblTask_Add_IBAN.Size = new System.Drawing.Size(32, 13);
            this.lblTask_Add_IBAN.TabIndex = 43;
            this.lblTask_Add_IBAN.Text = "IBAN";
            // 
            // lblTask_Add_TaskName
            // 
            this.lblTask_Add_TaskName.AutoSize = true;
            this.lblTask_Add_TaskName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_Add_TaskName.Location = new System.Drawing.Point(349, 58);
            this.lblTask_Add_TaskName.Name = "lblTask_Add_TaskName";
            this.lblTask_Add_TaskName.Size = new System.Drawing.Size(60, 13);
            this.lblTask_Add_TaskName.TabIndex = 41;
            this.lblTask_Add_TaskName.Text = "Task name";
            // 
            // lblTask_Add_FileName
            // 
            this.lblTask_Add_FileName.AutoSize = true;
            this.lblTask_Add_FileName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_Add_FileName.Location = new System.Drawing.Point(6, 32);
            this.lblTask_Add_FileName.Name = "lblTask_Add_FileName";
            this.lblTask_Add_FileName.Size = new System.Drawing.Size(51, 13);
            this.lblTask_Add_FileName.TabIndex = 39;
            this.lblTask_Add_FileName.Text = "FileName";
            // 
            // btnTask_Add_File
            // 
            this.btnTask_Add_File.Location = new System.Drawing.Point(295, 3);
            this.btnTask_Add_File.Name = "btnTask_Add_File";
            this.btnTask_Add_File.Size = new System.Drawing.Size(26, 20);
            this.btnTask_Add_File.TabIndex = 38;
            this.btnTask_Add_File.Text = "...";
            this.btnTask_Add_File.UseVisualStyleBackColor = true;
            this.btnTask_Add_File.Click += new System.EventHandler(this.btnTask_Add_File_Click);
            // 
            // lblTask_Add_File
            // 
            this.lblTask_Add_File.AutoSize = true;
            this.lblTask_Add_File.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_Add_File.Location = new System.Drawing.Point(6, 6);
            this.lblTask_Add_File.Name = "lblTask_Add_File";
            this.lblTask_Add_File.Size = new System.Drawing.Size(27, 13);
            this.lblTask_Add_File.TabIndex = 36;
            this.lblTask_Add_File.Text = "File";
            // 
            // lblTask_Add_CustomerID
            // 
            this.lblTask_Add_CustomerID.AutoSize = true;
            this.lblTask_Add_CustomerID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_Add_CustomerID.Location = new System.Drawing.Point(349, 33);
            this.lblTask_Add_CustomerID.Name = "lblTask_Add_CustomerID";
            this.lblTask_Add_CustomerID.Size = new System.Drawing.Size(73, 13);
            this.lblTask_Add_CustomerID.TabIndex = 34;
            this.lblTask_Add_CustomerID.Text = "CustomerGuid";
            // 
            // lblTask_Add_Result
            // 
            this.lblTask_Add_Result.AutoSize = true;
            this.lblTask_Add_Result.Location = new System.Drawing.Point(7, 235);
            this.lblTask_Add_Result.Name = "lblTask_Add_Result";
            this.lblTask_Add_Result.Size = new System.Drawing.Size(37, 13);
            this.lblTask_Add_Result.TabIndex = 33;
            this.lblTask_Add_Result.Text = "Result";
            // 
            // btnTask_Add_SendRequest
            // 
            this.btnTask_Add_SendRequest.Location = new System.Drawing.Point(728, 251);
            this.btnTask_Add_SendRequest.Name = "btnTask_Add_SendRequest";
            this.btnTask_Add_SendRequest.Size = new System.Drawing.Size(144, 23);
            this.btnTask_Add_SendRequest.TabIndex = 31;
            this.btnTask_Add_SendRequest.Text = "Add task (WebAPI)";
            this.btnTask_Add_SendRequest.UseVisualStyleBackColor = true;
            this.btnTask_Add_SendRequest.Click += new System.EventHandler(this.btnTask_Add_SendRequest_Click);
            // 
            // lblTask_Add_ProcessID
            // 
            this.lblTask_Add_ProcessID.AutoSize = true;
            this.lblTask_Add_ProcessID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_Add_ProcessID.Location = new System.Drawing.Point(6, 58);
            this.lblTask_Add_ProcessID.Name = "lblTask_Add_ProcessID";
            this.lblTask_Add_ProcessID.Size = new System.Drawing.Size(65, 13);
            this.lblTask_Add_ProcessID.TabIndex = 28;
            this.lblTask_Add_ProcessID.Text = "ProcessID";
            // 
            // lblTask_Add_ClassificationID
            // 
            this.lblTask_Add_ClassificationID.AutoSize = true;
            this.lblTask_Add_ClassificationID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_Add_ClassificationID.Location = new System.Drawing.Point(349, 7);
            this.lblTask_Add_ClassificationID.Name = "lblTask_Add_ClassificationID";
            this.lblTask_Add_ClassificationID.Size = new System.Drawing.Size(79, 13);
            this.lblTask_Add_ClassificationID.TabIndex = 27;
            this.lblTask_Add_ClassificationID.Text = "ClassificationID";
            // 
            // tabTask_CheckHash
            // 
            this.tabTask_CheckHash.Controls.Add(this.txtTask_CheckHash_FileName);
            this.tabTask_CheckHash.Controls.Add(this.lblTask_CheckHash_FileName);
            this.tabTask_CheckHash.Controls.Add(this.txtTask_CheckHash_File);
            this.tabTask_CheckHash.Controls.Add(this.txtTask_CheckHash_Result);
            this.tabTask_CheckHash.Controls.Add(this.txtTask_CheckHash_Hash);
            this.tabTask_CheckHash.Controls.Add(this.btnTask_CheckHash_File);
            this.tabTask_CheckHash.Controls.Add(this.lblTask_CheckHash_File);
            this.tabTask_CheckHash.Controls.Add(this.lblTask_CheckHash_Result);
            this.tabTask_CheckHash.Controls.Add(this.btnTask_CheckHash_SendRequest);
            this.tabTask_CheckHash.Controls.Add(this.lblTask_CheckHash_Hash);
            this.tabTask_CheckHash.Location = new System.Drawing.Point(4, 22);
            this.tabTask_CheckHash.Name = "tabTask_CheckHash";
            this.tabTask_CheckHash.Size = new System.Drawing.Size(986, 557);
            this.tabTask_CheckHash.TabIndex = 57;
            this.tabTask_CheckHash.Text = "Check hash";
            this.tabTask_CheckHash.UseVisualStyleBackColor = true;
            // 
            // txtTask_CheckHash_FileName
            // 
            this.txtTask_CheckHash_FileName.Location = new System.Drawing.Point(95, 29);
            this.txtTask_CheckHash_FileName.Name = "txtTask_CheckHash_FileName";
            this.txtTask_CheckHash_FileName.Size = new System.Drawing.Size(194, 20);
            this.txtTask_CheckHash_FileName.TabIndex = 48;
            // 
            // lblTask_CheckHash_FileName
            // 
            this.lblTask_CheckHash_FileName.AutoSize = true;
            this.lblTask_CheckHash_FileName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_CheckHash_FileName.Location = new System.Drawing.Point(6, 32);
            this.lblTask_CheckHash_FileName.Name = "lblTask_CheckHash_FileName";
            this.lblTask_CheckHash_FileName.Size = new System.Drawing.Size(51, 13);
            this.lblTask_CheckHash_FileName.TabIndex = 47;
            this.lblTask_CheckHash_FileName.Text = "FileName";
            // 
            // txtTask_CheckHash_File
            // 
            this.txtTask_CheckHash_File.Location = new System.Drawing.Point(95, 3);
            this.txtTask_CheckHash_File.Name = "txtTask_CheckHash_File";
            this.txtTask_CheckHash_File.Size = new System.Drawing.Size(194, 20);
            this.txtTask_CheckHash_File.TabIndex = 45;
            // 
            // txtTask_CheckHash_Result
            // 
            this.txtTask_CheckHash_Result.Location = new System.Drawing.Point(6, 206);
            this.txtTask_CheckHash_Result.Multiline = true;
            this.txtTask_CheckHash_Result.Name = "txtTask_CheckHash_Result";
            this.txtTask_CheckHash_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtTask_CheckHash_Result.Size = new System.Drawing.Size(702, 177);
            this.txtTask_CheckHash_Result.TabIndex = 42;
            this.txtTask_CheckHash_Result.TabStop = false;
            // 
            // txtTask_CheckHash_Hash
            // 
            this.txtTask_CheckHash_Hash.Location = new System.Drawing.Point(438, 4);
            this.txtTask_CheckHash_Hash.Name = "txtTask_CheckHash_Hash";
            this.txtTask_CheckHash_Hash.Size = new System.Drawing.Size(194, 20);
            this.txtTask_CheckHash_Hash.TabIndex = 40;
            // 
            // btnTask_CheckHash_File
            // 
            this.btnTask_CheckHash_File.Location = new System.Drawing.Point(295, 3);
            this.btnTask_CheckHash_File.Name = "btnTask_CheckHash_File";
            this.btnTask_CheckHash_File.Size = new System.Drawing.Size(26, 20);
            this.btnTask_CheckHash_File.TabIndex = 46;
            this.btnTask_CheckHash_File.Text = "...";
            this.btnTask_CheckHash_File.UseVisualStyleBackColor = true;
            this.btnTask_CheckHash_File.Click += new System.EventHandler(this.btnTask_CheckHash_File_Click);
            // 
            // lblTask_CheckHash_File
            // 
            this.lblTask_CheckHash_File.AutoSize = true;
            this.lblTask_CheckHash_File.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_CheckHash_File.Location = new System.Drawing.Point(6, 6);
            this.lblTask_CheckHash_File.Name = "lblTask_CheckHash_File";
            this.lblTask_CheckHash_File.Size = new System.Drawing.Size(27, 13);
            this.lblTask_CheckHash_File.TabIndex = 44;
            this.lblTask_CheckHash_File.Text = "File";
            // 
            // lblTask_CheckHash_Result
            // 
            this.lblTask_CheckHash_Result.AutoSize = true;
            this.lblTask_CheckHash_Result.Location = new System.Drawing.Point(7, 190);
            this.lblTask_CheckHash_Result.Name = "lblTask_CheckHash_Result";
            this.lblTask_CheckHash_Result.Size = new System.Drawing.Size(37, 13);
            this.lblTask_CheckHash_Result.TabIndex = 43;
            this.lblTask_CheckHash_Result.Text = "Result";
            // 
            // btnTask_CheckHash_SendRequest
            // 
            this.btnTask_CheckHash_SendRequest.Location = new System.Drawing.Point(633, 166);
            this.btnTask_CheckHash_SendRequest.Name = "btnTask_CheckHash_SendRequest";
            this.btnTask_CheckHash_SendRequest.Size = new System.Drawing.Size(75, 23);
            this.btnTask_CheckHash_SendRequest.TabIndex = 41;
            this.btnTask_CheckHash_SendRequest.Text = "Check hash";
            this.btnTask_CheckHash_SendRequest.UseVisualStyleBackColor = true;
            this.btnTask_CheckHash_SendRequest.Click += new System.EventHandler(this.btnTask_CheckHash_SendRequest_Click);
            // 
            // lblTask_CheckHash_Hash
            // 
            this.lblTask_CheckHash_Hash.AutoSize = true;
            this.lblTask_CheckHash_Hash.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_CheckHash_Hash.Location = new System.Drawing.Point(349, 7);
            this.lblTask_CheckHash_Hash.Name = "lblTask_CheckHash_Hash";
            this.lblTask_CheckHash_Hash.Size = new System.Drawing.Size(32, 13);
            this.lblTask_CheckHash_Hash.TabIndex = 39;
            this.lblTask_CheckHash_Hash.Text = "Hash";
            // 
            // tabTask_GetByID
            // 
            this.tabTask_GetByID.Controls.Add(this.btnTask_GetTask_SavePdf);
            this.tabTask_GetByID.Controls.Add(this.txtTask_GetByID_TaskID);
            this.tabTask_GetByID.Controls.Add(this.txtTask_GetByID_Result);
            this.tabTask_GetByID.Controls.Add(this.lblTask_GetByID_TaskID);
            this.tabTask_GetByID.Controls.Add(this.btnTask_GetByID_SendRequest);
            this.tabTask_GetByID.Controls.Add(this.lblTask_GetByID_Result);
            this.tabTask_GetByID.Location = new System.Drawing.Point(4, 22);
            this.tabTask_GetByID.Name = "tabTask_GetByID";
            this.tabTask_GetByID.Size = new System.Drawing.Size(986, 557);
            this.tabTask_GetByID.TabIndex = 47;
            this.tabTask_GetByID.Text = "Get Task (all data)";
            this.tabTask_GetByID.UseVisualStyleBackColor = true;
            // 
            // btnTask_GetTask_SavePdf
            // 
            this.btnTask_GetTask_SavePdf.Location = new System.Drawing.Point(442, 3);
            this.btnTask_GetTask_SavePdf.Name = "btnTask_GetTask_SavePdf";
            this.btnTask_GetTask_SavePdf.Size = new System.Drawing.Size(75, 23);
            this.btnTask_GetTask_SavePdf.TabIndex = 32;
            this.btnTask_GetTask_SavePdf.Text = "Save PDF";
            this.btnTask_GetTask_SavePdf.UseVisualStyleBackColor = true;
            this.btnTask_GetTask_SavePdf.Click += new System.EventHandler(this.btnTask_GetTask_SavePdf_Click);
            // 
            // txtTask_GetByID_TaskID
            // 
            this.txtTask_GetByID_TaskID.Location = new System.Drawing.Point(95, 5);
            this.txtTask_GetByID_TaskID.Name = "txtTask_GetByID_TaskID";
            this.txtTask_GetByID_TaskID.Size = new System.Drawing.Size(194, 20);
            this.txtTask_GetByID_TaskID.TabIndex = 31;
            this.txtTask_GetByID_TaskID.Text = "44";
            // 
            // txtTask_GetByID_Result
            // 
            this.txtTask_GetByID_Result.Location = new System.Drawing.Point(6, 207);
            this.txtTask_GetByID_Result.Multiline = true;
            this.txtTask_GetByID_Result.Name = "txtTask_GetByID_Result";
            this.txtTask_GetByID_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtTask_GetByID_Result.Size = new System.Drawing.Size(702, 177);
            this.txtTask_GetByID_Result.TabIndex = 27;
            // 
            // lblTask_GetByID_TaskID
            // 
            this.lblTask_GetByID_TaskID.AutoSize = true;
            this.lblTask_GetByID_TaskID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_GetByID_TaskID.Location = new System.Drawing.Point(6, 8);
            this.lblTask_GetByID_TaskID.Name = "lblTask_GetByID_TaskID";
            this.lblTask_GetByID_TaskID.Size = new System.Drawing.Size(48, 13);
            this.lblTask_GetByID_TaskID.TabIndex = 30;
            this.lblTask_GetByID_TaskID.Text = "TaskID";
            // 
            // btnTask_GetByID_SendRequest
            // 
            this.btnTask_GetByID_SendRequest.Location = new System.Drawing.Point(345, 3);
            this.btnTask_GetByID_SendRequest.Name = "btnTask_GetByID_SendRequest";
            this.btnTask_GetByID_SendRequest.Size = new System.Drawing.Size(75, 23);
            this.btnTask_GetByID_SendRequest.TabIndex = 29;
            this.btnTask_GetByID_SendRequest.Text = "Get task";
            this.btnTask_GetByID_SendRequest.UseVisualStyleBackColor = true;
            this.btnTask_GetByID_SendRequest.Click += new System.EventHandler(this.btnTask_GetByID_SendRequest_Click);
            // 
            // lblTask_GetByID_Result
            // 
            this.lblTask_GetByID_Result.AutoSize = true;
            this.lblTask_GetByID_Result.Location = new System.Drawing.Point(7, 191);
            this.lblTask_GetByID_Result.Name = "lblTask_GetByID_Result";
            this.lblTask_GetByID_Result.Size = new System.Drawing.Size(37, 13);
            this.lblTask_GetByID_Result.TabIndex = 28;
            this.lblTask_GetByID_Result.Text = "Result";
            // 
            // tabTask_GetById_Simple
            // 
            this.tabTask_GetById_Simple.Controls.Add(this.txtTask_GetByID_Simple_TaskID);
            this.tabTask_GetById_Simple.Controls.Add(this.txtTask_GetByID_Simple_Result);
            this.tabTask_GetById_Simple.Controls.Add(this.lblTask_GetByID_Simple_TaskID);
            this.tabTask_GetById_Simple.Controls.Add(this.btnTask_GetByID_Simple_SendRequest);
            this.tabTask_GetById_Simple.Controls.Add(this.lblTask_GetByID_Simple_Result);
            this.tabTask_GetById_Simple.Location = new System.Drawing.Point(4, 22);
            this.tabTask_GetById_Simple.Name = "tabTask_GetById_Simple";
            this.tabTask_GetById_Simple.Size = new System.Drawing.Size(986, 557);
            this.tabTask_GetById_Simple.TabIndex = 56;
            this.tabTask_GetById_Simple.Text = "Get Task (simple)";
            this.tabTask_GetById_Simple.UseVisualStyleBackColor = true;
            // 
            // txtTask_GetByID_Simple_TaskID
            // 
            this.txtTask_GetByID_Simple_TaskID.Location = new System.Drawing.Point(95, 5);
            this.txtTask_GetByID_Simple_TaskID.Name = "txtTask_GetByID_Simple_TaskID";
            this.txtTask_GetByID_Simple_TaskID.Size = new System.Drawing.Size(194, 20);
            this.txtTask_GetByID_Simple_TaskID.TabIndex = 37;
            this.txtTask_GetByID_Simple_TaskID.Text = "44";
            // 
            // txtTask_GetByID_Simple_Result
            // 
            this.txtTask_GetByID_Simple_Result.Location = new System.Drawing.Point(6, 207);
            this.txtTask_GetByID_Simple_Result.Multiline = true;
            this.txtTask_GetByID_Simple_Result.Name = "txtTask_GetByID_Simple_Result";
            this.txtTask_GetByID_Simple_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtTask_GetByID_Simple_Result.Size = new System.Drawing.Size(702, 177);
            this.txtTask_GetByID_Simple_Result.TabIndex = 33;
            // 
            // lblTask_GetByID_Simple_TaskID
            // 
            this.lblTask_GetByID_Simple_TaskID.AutoSize = true;
            this.lblTask_GetByID_Simple_TaskID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_GetByID_Simple_TaskID.Location = new System.Drawing.Point(6, 8);
            this.lblTask_GetByID_Simple_TaskID.Name = "lblTask_GetByID_Simple_TaskID";
            this.lblTask_GetByID_Simple_TaskID.Size = new System.Drawing.Size(48, 13);
            this.lblTask_GetByID_Simple_TaskID.TabIndex = 36;
            this.lblTask_GetByID_Simple_TaskID.Text = "TaskID";
            // 
            // btnTask_GetByID_Simple_SendRequest
            // 
            this.btnTask_GetByID_Simple_SendRequest.Location = new System.Drawing.Point(345, 3);
            this.btnTask_GetByID_Simple_SendRequest.Name = "btnTask_GetByID_Simple_SendRequest";
            this.btnTask_GetByID_Simple_SendRequest.Size = new System.Drawing.Size(75, 23);
            this.btnTask_GetByID_Simple_SendRequest.TabIndex = 35;
            this.btnTask_GetByID_Simple_SendRequest.Text = "Get task";
            this.btnTask_GetByID_Simple_SendRequest.UseVisualStyleBackColor = true;
            this.btnTask_GetByID_Simple_SendRequest.Click += new System.EventHandler(this.btnTask_GetByID_Simple_SendRequest_Click);
            // 
            // lblTask_GetByID_Simple_Result
            // 
            this.lblTask_GetByID_Simple_Result.AutoSize = true;
            this.lblTask_GetByID_Simple_Result.Location = new System.Drawing.Point(7, 191);
            this.lblTask_GetByID_Simple_Result.Name = "lblTask_GetByID_Simple_Result";
            this.lblTask_GetByID_Simple_Result.Size = new System.Drawing.Size(37, 13);
            this.lblTask_GetByID_Simple_Result.TabIndex = 34;
            this.lblTask_GetByID_Simple_Result.Text = "Result";
            // 
            // tabTask_GetTaskXml
            // 
            this.tabTask_GetTaskXml.Controls.Add(this.btnTask_GetTaskInternalXml_SendRequest);
            this.tabTask_GetTaskXml.Controls.Add(this.btnTask_GetTaskResultXml_SendRequest);
            this.tabTask_GetTaskXml.Controls.Add(this.txtTask_GetTaskXml_TaskID);
            this.tabTask_GetTaskXml.Controls.Add(this.txtTask_GetTaskXml_Result);
            this.tabTask_GetTaskXml.Controls.Add(this.lblTask_GetTaskXml_TaskID);
            this.tabTask_GetTaskXml.Controls.Add(this.btnTask_GetTaskXml_SendRequest);
            this.tabTask_GetTaskXml.Controls.Add(this.lblTask_GetTaskXml_Result);
            this.tabTask_GetTaskXml.Location = new System.Drawing.Point(4, 22);
            this.tabTask_GetTaskXml.Name = "tabTask_GetTaskXml";
            this.tabTask_GetTaskXml.Size = new System.Drawing.Size(986, 557);
            this.tabTask_GetTaskXml.TabIndex = 51;
            this.tabTask_GetTaskXml.Text = "Get Task xml";
            this.tabTask_GetTaskXml.UseVisualStyleBackColor = true;
            // 
            // btnTask_GetTaskInternalXml_SendRequest
            // 
            this.btnTask_GetTaskInternalXml_SendRequest.Location = new System.Drawing.Point(345, 66);
            this.btnTask_GetTaskInternalXml_SendRequest.Name = "btnTask_GetTaskInternalXml_SendRequest";
            this.btnTask_GetTaskInternalXml_SendRequest.Size = new System.Drawing.Size(91, 23);
            this.btnTask_GetTaskInternalXml_SendRequest.TabIndex = 38;
            this.btnTask_GetTaskInternalXml_SendRequest.Text = "Get internal xml";
            this.btnTask_GetTaskInternalXml_SendRequest.UseVisualStyleBackColor = true;
            this.btnTask_GetTaskInternalXml_SendRequest.Click += new System.EventHandler(this.btnTask_GetTaskInternalXml_SendRequest_Click_1);
            // 
            // btnTask_GetTaskResultXml_SendRequest
            // 
            this.btnTask_GetTaskResultXml_SendRequest.Location = new System.Drawing.Point(345, 7);
            this.btnTask_GetTaskResultXml_SendRequest.Name = "btnTask_GetTaskResultXml_SendRequest";
            this.btnTask_GetTaskResultXml_SendRequest.Size = new System.Drawing.Size(91, 23);
            this.btnTask_GetTaskResultXml_SendRequest.TabIndex = 37;
            this.btnTask_GetTaskResultXml_SendRequest.Text = "Get result xml";
            this.btnTask_GetTaskResultXml_SendRequest.UseVisualStyleBackColor = true;
            this.btnTask_GetTaskResultXml_SendRequest.Click += new System.EventHandler(this.btnTask_GetTaskResultXml_SendRequest_Click);
            // 
            // txtTask_GetTaskXml_TaskID
            // 
            this.txtTask_GetTaskXml_TaskID.Location = new System.Drawing.Point(95, 10);
            this.txtTask_GetTaskXml_TaskID.Name = "txtTask_GetTaskXml_TaskID";
            this.txtTask_GetTaskXml_TaskID.Size = new System.Drawing.Size(194, 20);
            this.txtTask_GetTaskXml_TaskID.TabIndex = 36;
            this.txtTask_GetTaskXml_TaskID.Text = "44";
            // 
            // txtTask_GetTaskXml_Result
            // 
            this.txtTask_GetTaskXml_Result.Location = new System.Drawing.Point(6, 212);
            this.txtTask_GetTaskXml_Result.Multiline = true;
            this.txtTask_GetTaskXml_Result.Name = "txtTask_GetTaskXml_Result";
            this.txtTask_GetTaskXml_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtTask_GetTaskXml_Result.Size = new System.Drawing.Size(702, 177);
            this.txtTask_GetTaskXml_Result.TabIndex = 32;
            // 
            // lblTask_GetTaskXml_TaskID
            // 
            this.lblTask_GetTaskXml_TaskID.AutoSize = true;
            this.lblTask_GetTaskXml_TaskID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_GetTaskXml_TaskID.Location = new System.Drawing.Point(6, 13);
            this.lblTask_GetTaskXml_TaskID.Name = "lblTask_GetTaskXml_TaskID";
            this.lblTask_GetTaskXml_TaskID.Size = new System.Drawing.Size(48, 13);
            this.lblTask_GetTaskXml_TaskID.TabIndex = 35;
            this.lblTask_GetTaskXml_TaskID.Text = "TaskID";
            // 
            // btnTask_GetTaskXml_SendRequest
            // 
            this.btnTask_GetTaskXml_SendRequest.Location = new System.Drawing.Point(345, 37);
            this.btnTask_GetTaskXml_SendRequest.Name = "btnTask_GetTaskXml_SendRequest";
            this.btnTask_GetTaskXml_SendRequest.Size = new System.Drawing.Size(91, 23);
            this.btnTask_GetTaskXml_SendRequest.TabIndex = 34;
            this.btnTask_GetTaskXml_SendRequest.Text = "Get task xml";
            this.btnTask_GetTaskXml_SendRequest.UseVisualStyleBackColor = true;
            this.btnTask_GetTaskXml_SendRequest.Click += new System.EventHandler(this.btnTask_GetTaskXml_SendRequest_Click);
            // 
            // lblTask_GetTaskXml_Result
            // 
            this.lblTask_GetTaskXml_Result.AutoSize = true;
            this.lblTask_GetTaskXml_Result.Location = new System.Drawing.Point(7, 196);
            this.lblTask_GetTaskXml_Result.Name = "lblTask_GetTaskXml_Result";
            this.lblTask_GetTaskXml_Result.Size = new System.Drawing.Size(37, 13);
            this.lblTask_GetTaskXml_Result.TabIndex = 33;
            this.lblTask_GetTaskXml_Result.Text = "Result";
            // 
            // tabTask_SetAsRetrieved
            // 
            this.tabTask_SetAsRetrieved.Controls.Add(this.txtTask_SetAsRetrieved_TaskID);
            this.tabTask_SetAsRetrieved.Controls.Add(this.txtTask_SetAsRetrieved_Result);
            this.tabTask_SetAsRetrieved.Controls.Add(this.lblTask_SetAsRetrieved_TaskID);
            this.tabTask_SetAsRetrieved.Controls.Add(this.btnTask_SetAsRetrieved_SendRequest);
            this.tabTask_SetAsRetrieved.Controls.Add(this.lblTask_SetAsRetrieved_Result);
            this.tabTask_SetAsRetrieved.Location = new System.Drawing.Point(4, 22);
            this.tabTask_SetAsRetrieved.Name = "tabTask_SetAsRetrieved";
            this.tabTask_SetAsRetrieved.Size = new System.Drawing.Size(986, 557);
            this.tabTask_SetAsRetrieved.TabIndex = 52;
            this.tabTask_SetAsRetrieved.Text = "Set Task as retrieved";
            this.tabTask_SetAsRetrieved.UseVisualStyleBackColor = true;
            // 
            // txtTask_SetAsRetrieved_TaskID
            // 
            this.txtTask_SetAsRetrieved_TaskID.Location = new System.Drawing.Point(95, 10);
            this.txtTask_SetAsRetrieved_TaskID.Name = "txtTask_SetAsRetrieved_TaskID";
            this.txtTask_SetAsRetrieved_TaskID.Size = new System.Drawing.Size(194, 20);
            this.txtTask_SetAsRetrieved_TaskID.TabIndex = 41;
            this.txtTask_SetAsRetrieved_TaskID.Text = "44";
            // 
            // txtTask_SetAsRetrieved_Result
            // 
            this.txtTask_SetAsRetrieved_Result.Location = new System.Drawing.Point(6, 212);
            this.txtTask_SetAsRetrieved_Result.Multiline = true;
            this.txtTask_SetAsRetrieved_Result.Name = "txtTask_SetAsRetrieved_Result";
            this.txtTask_SetAsRetrieved_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtTask_SetAsRetrieved_Result.Size = new System.Drawing.Size(702, 177);
            this.txtTask_SetAsRetrieved_Result.TabIndex = 37;
            // 
            // lblTask_SetAsRetrieved_TaskID
            // 
            this.lblTask_SetAsRetrieved_TaskID.AutoSize = true;
            this.lblTask_SetAsRetrieved_TaskID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_SetAsRetrieved_TaskID.Location = new System.Drawing.Point(6, 13);
            this.lblTask_SetAsRetrieved_TaskID.Name = "lblTask_SetAsRetrieved_TaskID";
            this.lblTask_SetAsRetrieved_TaskID.Size = new System.Drawing.Size(48, 13);
            this.lblTask_SetAsRetrieved_TaskID.TabIndex = 40;
            this.lblTask_SetAsRetrieved_TaskID.Text = "TaskID";
            // 
            // btnTask_SetAsRetrieved_SendRequest
            // 
            this.btnTask_SetAsRetrieved_SendRequest.Location = new System.Drawing.Point(345, 8);
            this.btnTask_SetAsRetrieved_SendRequest.Name = "btnTask_SetAsRetrieved_SendRequest";
            this.btnTask_SetAsRetrieved_SendRequest.Size = new System.Drawing.Size(133, 23);
            this.btnTask_SetAsRetrieved_SendRequest.TabIndex = 39;
            this.btnTask_SetAsRetrieved_SendRequest.Text = "Set task as retrieved";
            this.btnTask_SetAsRetrieved_SendRequest.UseVisualStyleBackColor = true;
            this.btnTask_SetAsRetrieved_SendRequest.Click += new System.EventHandler(this.btnTask_SetAsRetrieved_SendRequest_Click);
            // 
            // lblTask_SetAsRetrieved_Result
            // 
            this.lblTask_SetAsRetrieved_Result.AutoSize = true;
            this.lblTask_SetAsRetrieved_Result.Location = new System.Drawing.Point(7, 196);
            this.lblTask_SetAsRetrieved_Result.Name = "lblTask_SetAsRetrieved_Result";
            this.lblTask_SetAsRetrieved_Result.Size = new System.Drawing.Size(37, 13);
            this.lblTask_SetAsRetrieved_Result.TabIndex = 38;
            this.lblTask_SetAsRetrieved_Result.Text = "Result";
            // 
            // tabTask_ListOpen
            // 
            this.tabTask_ListOpen.Controls.Add(this.dgvTask_ListOpen_Result);
            this.tabTask_ListOpen.Controls.Add(this.lblTask_ListOpen_Result);
            this.tabTask_ListOpen.Controls.Add(this.txtTask_ListOpen_Result);
            this.tabTask_ListOpen.Controls.Add(this.btnTask_ListOpen_SendRequest);
            this.tabTask_ListOpen.Location = new System.Drawing.Point(4, 22);
            this.tabTask_ListOpen.Name = "tabTask_ListOpen";
            this.tabTask_ListOpen.Size = new System.Drawing.Size(986, 557);
            this.tabTask_ListOpen.TabIndex = 53;
            this.tabTask_ListOpen.Text = "Task list-open";
            this.tabTask_ListOpen.UseVisualStyleBackColor = true;
            // 
            // dgvTask_ListOpen_Result
            // 
            this.dgvTask_ListOpen_Result.AccessibleRole = System.Windows.Forms.AccessibleRole.ButtonMenu;
            this.dgvTask_ListOpen_Result.AllowUserToAddRows = false;
            this.dgvTask_ListOpen_Result.AllowUserToDeleteRows = false;
            this.dgvTask_ListOpen_Result.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTask_ListOpen_Result.Location = new System.Drawing.Point(8, 52);
            this.dgvTask_ListOpen_Result.Name = "dgvTask_ListOpen_Result";
            this.dgvTask_ListOpen_Result.ReadOnly = true;
            this.dgvTask_ListOpen_Result.Size = new System.Drawing.Size(702, 150);
            this.dgvTask_ListOpen_Result.TabIndex = 29;
            // 
            // lblTask_ListOpen_Result
            // 
            this.lblTask_ListOpen_Result.AccessibleRole = System.Windows.Forms.AccessibleRole.ButtonMenu;
            this.lblTask_ListOpen_Result.AutoSize = true;
            this.lblTask_ListOpen_Result.Location = new System.Drawing.Point(5, 36);
            this.lblTask_ListOpen_Result.Name = "lblTask_ListOpen_Result";
            this.lblTask_ListOpen_Result.Size = new System.Drawing.Size(37, 13);
            this.lblTask_ListOpen_Result.TabIndex = 28;
            this.lblTask_ListOpen_Result.Text = "Result";
            // 
            // txtTask_ListOpen_Result
            // 
            this.txtTask_ListOpen_Result.AccessibleRole = System.Windows.Forms.AccessibleRole.ButtonMenu;
            this.txtTask_ListOpen_Result.Location = new System.Drawing.Point(8, 208);
            this.txtTask_ListOpen_Result.Multiline = true;
            this.txtTask_ListOpen_Result.Name = "txtTask_ListOpen_Result";
            this.txtTask_ListOpen_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtTask_ListOpen_Result.Size = new System.Drawing.Size(702, 177);
            this.txtTask_ListOpen_Result.TabIndex = 27;
            // 
            // btnTask_ListOpen_SendRequest
            // 
            this.btnTask_ListOpen_SendRequest.AccessibleRole = System.Windows.Forms.AccessibleRole.ButtonMenu;
            this.btnTask_ListOpen_SendRequest.Location = new System.Drawing.Point(8, 2);
            this.btnTask_ListOpen_SendRequest.Name = "btnTask_ListOpen_SendRequest";
            this.btnTask_ListOpen_SendRequest.Size = new System.Drawing.Size(112, 23);
            this.btnTask_ListOpen_SendRequest.TabIndex = 26;
            this.btnTask_ListOpen_SendRequest.Text = "List open tasks";
            this.btnTask_ListOpen_SendRequest.UseVisualStyleBackColor = true;
            this.btnTask_ListOpen_SendRequest.Click += new System.EventHandler(this.btnTask_ListOpen_SendRequest_Click);
            // 
            // tabTask_ListFinished
            // 
            this.tabTask_ListFinished.Controls.Add(this.dgvTask_ListFinished_Result);
            this.tabTask_ListFinished.Controls.Add(this.lblTask_ListFinished_Result);
            this.tabTask_ListFinished.Controls.Add(this.txtTask_ListFinished_Result);
            this.tabTask_ListFinished.Controls.Add(this.btnTask_ListFinished_SendRequest);
            this.tabTask_ListFinished.Location = new System.Drawing.Point(4, 22);
            this.tabTask_ListFinished.Name = "tabTask_ListFinished";
            this.tabTask_ListFinished.Size = new System.Drawing.Size(986, 557);
            this.tabTask_ListFinished.TabIndex = 54;
            this.tabTask_ListFinished.Text = "Task list-finished";
            this.tabTask_ListFinished.UseVisualStyleBackColor = true;
            // 
            // dgvTask_ListFinished_Result
            // 
            this.dgvTask_ListFinished_Result.AccessibleRole = System.Windows.Forms.AccessibleRole.ButtonMenu;
            this.dgvTask_ListFinished_Result.AllowUserToAddRows = false;
            this.dgvTask_ListFinished_Result.AllowUserToDeleteRows = false;
            this.dgvTask_ListFinished_Result.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTask_ListFinished_Result.Location = new System.Drawing.Point(8, 52);
            this.dgvTask_ListFinished_Result.Name = "dgvTask_ListFinished_Result";
            this.dgvTask_ListFinished_Result.ReadOnly = true;
            this.dgvTask_ListFinished_Result.Size = new System.Drawing.Size(702, 150);
            this.dgvTask_ListFinished_Result.TabIndex = 33;
            // 
            // lblTask_ListFinished_Result
            // 
            this.lblTask_ListFinished_Result.AccessibleRole = System.Windows.Forms.AccessibleRole.ButtonMenu;
            this.lblTask_ListFinished_Result.AutoSize = true;
            this.lblTask_ListFinished_Result.Location = new System.Drawing.Point(5, 36);
            this.lblTask_ListFinished_Result.Name = "lblTask_ListFinished_Result";
            this.lblTask_ListFinished_Result.Size = new System.Drawing.Size(37, 13);
            this.lblTask_ListFinished_Result.TabIndex = 32;
            this.lblTask_ListFinished_Result.Text = "Result";
            // 
            // txtTask_ListFinished_Result
            // 
            this.txtTask_ListFinished_Result.AccessibleRole = System.Windows.Forms.AccessibleRole.ButtonMenu;
            this.txtTask_ListFinished_Result.Location = new System.Drawing.Point(8, 208);
            this.txtTask_ListFinished_Result.Multiline = true;
            this.txtTask_ListFinished_Result.Name = "txtTask_ListFinished_Result";
            this.txtTask_ListFinished_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtTask_ListFinished_Result.Size = new System.Drawing.Size(702, 177);
            this.txtTask_ListFinished_Result.TabIndex = 31;
            // 
            // btnTask_ListFinished_SendRequest
            // 
            this.btnTask_ListFinished_SendRequest.AccessibleRole = System.Windows.Forms.AccessibleRole.ButtonMenu;
            this.btnTask_ListFinished_SendRequest.Location = new System.Drawing.Point(8, 2);
            this.btnTask_ListFinished_SendRequest.Name = "btnTask_ListFinished_SendRequest";
            this.btnTask_ListFinished_SendRequest.Size = new System.Drawing.Size(112, 23);
            this.btnTask_ListFinished_SendRequest.TabIndex = 30;
            this.btnTask_ListFinished_SendRequest.Text = "List finished tasks";
            this.btnTask_ListFinished_SendRequest.UseVisualStyleBackColor = true;
            this.btnTask_ListFinished_SendRequest.Click += new System.EventHandler(this.btnTask_ListFinished_SendRequest_Click);
            // 
            // tabTask_Remove
            // 
            this.tabTask_Remove.Controls.Add(this.txtTask_Remove_TaskID);
            this.tabTask_Remove.Controls.Add(this.txtTask_Remove_Result);
            this.tabTask_Remove.Controls.Add(this.lblTask_Remove_TaskID);
            this.tabTask_Remove.Controls.Add(this.btnTask_Remove_SendRequest);
            this.tabTask_Remove.Controls.Add(this.lblTask_Remove_Result);
            this.tabTask_Remove.Location = new System.Drawing.Point(4, 22);
            this.tabTask_Remove.Name = "tabTask_Remove";
            this.tabTask_Remove.Size = new System.Drawing.Size(986, 557);
            this.tabTask_Remove.TabIndex = 55;
            this.tabTask_Remove.Text = "Remove Task";
            this.tabTask_Remove.UseVisualStyleBackColor = true;
            // 
            // txtTask_Remove_TaskID
            // 
            this.txtTask_Remove_TaskID.Location = new System.Drawing.Point(95, 5);
            this.txtTask_Remove_TaskID.Name = "txtTask_Remove_TaskID";
            this.txtTask_Remove_TaskID.Size = new System.Drawing.Size(194, 20);
            this.txtTask_Remove_TaskID.TabIndex = 31;
            this.txtTask_Remove_TaskID.Text = "44";
            // 
            // txtTask_Remove_Result
            // 
            this.txtTask_Remove_Result.Location = new System.Drawing.Point(6, 207);
            this.txtTask_Remove_Result.Multiline = true;
            this.txtTask_Remove_Result.Name = "txtTask_Remove_Result";
            this.txtTask_Remove_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtTask_Remove_Result.Size = new System.Drawing.Size(702, 177);
            this.txtTask_Remove_Result.TabIndex = 27;
            // 
            // lblTask_Remove_TaskID
            // 
            this.lblTask_Remove_TaskID.AutoSize = true;
            this.lblTask_Remove_TaskID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTask_Remove_TaskID.Location = new System.Drawing.Point(6, 8);
            this.lblTask_Remove_TaskID.Name = "lblTask_Remove_TaskID";
            this.lblTask_Remove_TaskID.Size = new System.Drawing.Size(48, 13);
            this.lblTask_Remove_TaskID.TabIndex = 30;
            this.lblTask_Remove_TaskID.Text = "TaskID";
            // 
            // btnTask_Remove_SendRequest
            // 
            this.btnTask_Remove_SendRequest.Location = new System.Drawing.Point(345, 3);
            this.btnTask_Remove_SendRequest.Name = "btnTask_Remove_SendRequest";
            this.btnTask_Remove_SendRequest.Size = new System.Drawing.Size(75, 23);
            this.btnTask_Remove_SendRequest.TabIndex = 29;
            this.btnTask_Remove_SendRequest.Text = "Remove task";
            this.btnTask_Remove_SendRequest.UseVisualStyleBackColor = true;
            this.btnTask_Remove_SendRequest.Click += new System.EventHandler(this.btnTask_Remove_SendRequest_Click);
            // 
            // lblTask_Remove_Result
            // 
            this.lblTask_Remove_Result.AutoSize = true;
            this.lblTask_Remove_Result.Location = new System.Drawing.Point(7, 191);
            this.lblTask_Remove_Result.Name = "lblTask_Remove_Result";
            this.lblTask_Remove_Result.Size = new System.Drawing.Size(37, 13);
            this.lblTask_Remove_Result.TabIndex = 28;
            this.lblTask_Remove_Result.Text = "Result";
            // 
            // tabTask_Add_FromDirectory
            // 
            this.tabTask_Add_FromDirectory.Controls.Add(this.btnTasks_Add_FromDirectory_AddTasks_DirectDBInsert);
            this.tabTask_Add_FromDirectory.Controls.Add(this.llTasks_Add_FromDirectory_RegExTester);
            this.tabTask_Add_FromDirectory.Controls.Add(this.lblTasks_Add_FromDirectory_ContractNrRegEx);
            this.tabTask_Add_FromDirectory.Controls.Add(this.txtTasks_Add_FromDirectory_ContractNrRegEx);
            this.tabTask_Add_FromDirectory.Controls.Add(this.txtTasks_Add_FromDirectory_ProjectNrRegEx);
            this.tabTask_Add_FromDirectory.Controls.Add(this.lblTasks_Add_FromDirectory_ProjectNrRegEx);
            this.tabTask_Add_FromDirectory.Controls.Add(this.txtTasks_Add_FromDirectory_CustomRegEx3);
            this.tabTask_Add_FromDirectory.Controls.Add(this.txtTasks_Add_FromDirectory_CustomRegEx2);
            this.tabTask_Add_FromDirectory.Controls.Add(this.lblTasks_Add_FromDirectory_CustomRegEx3);
            this.tabTask_Add_FromDirectory.Controls.Add(this.txtTasks_Add_FromDirectory_CustomRegEx1);
            this.tabTask_Add_FromDirectory.Controls.Add(this.lblTasks_Add_FromDirectory_CustomRegEx2);
            this.tabTask_Add_FromDirectory.Controls.Add(this.lblTasks_Add_FromDirectory_CustomRegEx1);
            this.tabTask_Add_FromDirectory.Controls.Add(this.txtTasks_Add_FromDirectory_ExportInfo);
            this.tabTask_Add_FromDirectory.Controls.Add(this.lblTasks_Add_FromDirectory_ExportInfo);
            this.tabTask_Add_FromDirectory.Controls.Add(this.txtTasks_Add_FromDirectory_CustomerSpecific);
            this.tabTask_Add_FromDirectory.Controls.Add(this.lblTasks_Add_FromDirectory_CustomerSpecific);
            this.tabTask_Add_FromDirectory.Controls.Add(this.chkTasks_Add_FromDirectory_IsLive);
            this.tabTask_Add_FromDirectory.Controls.Add(this.chkTasks_Add_FromDirectory_IsActive);
            this.tabTask_Add_FromDirectory.Controls.Add(this.txtTasks_Add_FromDirectory_Administration);
            this.tabTask_Add_FromDirectory.Controls.Add(this.lblTasks_Add_FromDirectory_Administration);
            this.tabTask_Add_FromDirectory.Controls.Add(this.txtTasks_Add_FromDirectory_EmailAddress);
            this.tabTask_Add_FromDirectory.Controls.Add(this.lblTasks_Add_FromDirectory_EmailAddress);
            this.tabTask_Add_FromDirectory.Controls.Add(this.txtTasks_Add_FromDirectory_PORegEx);
            this.tabTask_Add_FromDirectory.Controls.Add(this.txtTasks_Add_FromDirectory_VAT);
            this.tabTask_Add_FromDirectory.Controls.Add(this.txtTasks_Add_FromDirectory_IBAN);
            this.tabTask_Add_FromDirectory.Controls.Add(this.txtTasks_Add_FromDirectory_TaskName);
            this.tabTask_Add_FromDirectory.Controls.Add(this.txtTasks_Add_FromDirectory_Path);
            this.tabTask_Add_FromDirectory.Controls.Add(this.txtTasks_Add_FromDirectory_CustomerGuid);
            this.tabTask_Add_FromDirectory.Controls.Add(this.txtTasks_Add_FromDirectory_Result);
            this.tabTask_Add_FromDirectory.Controls.Add(this.txtTasks_Add_FromDirectory_ProcessID);
            this.tabTask_Add_FromDirectory.Controls.Add(this.txtTasks_Add_FromDirectory_ClassificationID);
            this.tabTask_Add_FromDirectory.Controls.Add(this.lblTasks_Add_FromDirectory_PORegEx);
            this.tabTask_Add_FromDirectory.Controls.Add(this.lblTasks_Add_FromDirectory_VAT);
            this.tabTask_Add_FromDirectory.Controls.Add(this.lblTasks_Add_FromDirectory_IBAN);
            this.tabTask_Add_FromDirectory.Controls.Add(this.lblTasks_Add_FromDirectory_TaskName);
            this.tabTask_Add_FromDirectory.Controls.Add(this.btnTasks_Add_FromDirectory_Path);
            this.tabTask_Add_FromDirectory.Controls.Add(this.lblTasks_Add_FromDirectory_Path);
            this.tabTask_Add_FromDirectory.Controls.Add(this.lblTasks_Add_FromDirectory_CustomerGuid);
            this.tabTask_Add_FromDirectory.Controls.Add(this.lblTasks_Add_FromDirectory_Result);
            this.tabTask_Add_FromDirectory.Controls.Add(this.btnTasks_Add_FromDirectory_AddTasks);
            this.tabTask_Add_FromDirectory.Controls.Add(this.lblTasks_Add_FromDirectory_ProcessID);
            this.tabTask_Add_FromDirectory.Controls.Add(this.lblTasks_Add_FromDirectory_ClassificationID);
            this.tabTask_Add_FromDirectory.Location = new System.Drawing.Point(4, 22);
            this.tabTask_Add_FromDirectory.Name = "tabTask_Add_FromDirectory";
            this.tabTask_Add_FromDirectory.Size = new System.Drawing.Size(986, 557);
            this.tabTask_Add_FromDirectory.TabIndex = 58;
            this.tabTask_Add_FromDirectory.Text = "Add Tasks";
            this.tabTask_Add_FromDirectory.UseVisualStyleBackColor = true;
            // 
            // llTasks_Add_FromDirectory_RegExTester
            // 
            this.llTasks_Add_FromDirectory_RegExTester.AutoSize = true;
            this.llTasks_Add_FromDirectory_RegExTester.Location = new System.Drawing.Point(689, 171);
            this.llTasks_Add_FromDirectory_RegExTester.Name = "llTasks_Add_FromDirectory_RegExTester";
            this.llTasks_Add_FromDirectory_RegExTester.Size = new System.Drawing.Size(100, 13);
            this.llTasks_Add_FromDirectory_RegExTester.TabIndex = 112;
            this.llTasks_Add_FromDirectory_RegExTester.TabStop = true;
            this.llTasks_Add_FromDirectory_RegExTester.Text = ".NET RegEx Tester";
            this.llTasks_Add_FromDirectory_RegExTester.VisitedLinkColor = System.Drawing.Color.Blue;
            // 
            // lblTasks_Add_FromDirectory_ContractNrRegEx
            // 
            this.lblTasks_Add_FromDirectory_ContractNrRegEx.AutoSize = true;
            this.lblTasks_Add_FromDirectory_ContractNrRegEx.Location = new System.Drawing.Point(689, 67);
            this.lblTasks_Add_FromDirectory_ContractNrRegEx.Name = "lblTasks_Add_FromDirectory_ContractNrRegEx";
            this.lblTasks_Add_FromDirectory_ContractNrRegEx.Size = new System.Drawing.Size(93, 13);
            this.lblTasks_Add_FromDirectory_ContractNrRegEx.TabIndex = 111;
            this.lblTasks_Add_FromDirectory_ContractNrRegEx.Text = "ContractNr RegEx";
            // 
            // txtTasks_Add_FromDirectory_ContractNrRegEx
            // 
            this.txtTasks_Add_FromDirectory_ContractNrRegEx.Location = new System.Drawing.Point(782, 64);
            this.txtTasks_Add_FromDirectory_ContractNrRegEx.Name = "txtTasks_Add_FromDirectory_ContractNrRegEx";
            this.txtTasks_Add_FromDirectory_ContractNrRegEx.Size = new System.Drawing.Size(194, 20);
            this.txtTasks_Add_FromDirectory_ContractNrRegEx.TabIndex = 110;
            // 
            // txtTasks_Add_FromDirectory_ProjectNrRegEx
            // 
            this.txtTasks_Add_FromDirectory_ProjectNrRegEx.Location = new System.Drawing.Point(782, 38);
            this.txtTasks_Add_FromDirectory_ProjectNrRegEx.Name = "txtTasks_Add_FromDirectory_ProjectNrRegEx";
            this.txtTasks_Add_FromDirectory_ProjectNrRegEx.Size = new System.Drawing.Size(194, 20);
            this.txtTasks_Add_FromDirectory_ProjectNrRegEx.TabIndex = 109;
            // 
            // lblTasks_Add_FromDirectory_ProjectNrRegEx
            // 
            this.lblTasks_Add_FromDirectory_ProjectNrRegEx.AutoSize = true;
            this.lblTasks_Add_FromDirectory_ProjectNrRegEx.Location = new System.Drawing.Point(689, 41);
            this.lblTasks_Add_FromDirectory_ProjectNrRegEx.Name = "lblTasks_Add_FromDirectory_ProjectNrRegEx";
            this.lblTasks_Add_FromDirectory_ProjectNrRegEx.Size = new System.Drawing.Size(86, 13);
            this.lblTasks_Add_FromDirectory_ProjectNrRegEx.TabIndex = 108;
            this.lblTasks_Add_FromDirectory_ProjectNrRegEx.Text = "ProjectNr RegEx";
            // 
            // txtTasks_Add_FromDirectory_CustomRegEx3
            // 
            this.txtTasks_Add_FromDirectory_CustomRegEx3.Location = new System.Drawing.Point(782, 142);
            this.txtTasks_Add_FromDirectory_CustomRegEx3.Name = "txtTasks_Add_FromDirectory_CustomRegEx3";
            this.txtTasks_Add_FromDirectory_CustomRegEx3.Size = new System.Drawing.Size(194, 20);
            this.txtTasks_Add_FromDirectory_CustomRegEx3.TabIndex = 107;
            // 
            // txtTasks_Add_FromDirectory_CustomRegEx2
            // 
            this.txtTasks_Add_FromDirectory_CustomRegEx2.Location = new System.Drawing.Point(782, 116);
            this.txtTasks_Add_FromDirectory_CustomRegEx2.Name = "txtTasks_Add_FromDirectory_CustomRegEx2";
            this.txtTasks_Add_FromDirectory_CustomRegEx2.Size = new System.Drawing.Size(194, 20);
            this.txtTasks_Add_FromDirectory_CustomRegEx2.TabIndex = 106;
            // 
            // lblTasks_Add_FromDirectory_CustomRegEx3
            // 
            this.lblTasks_Add_FromDirectory_CustomRegEx3.AutoSize = true;
            this.lblTasks_Add_FromDirectory_CustomRegEx3.Location = new System.Drawing.Point(689, 145);
            this.lblTasks_Add_FromDirectory_CustomRegEx3.Name = "lblTasks_Add_FromDirectory_CustomRegEx3";
            this.lblTasks_Add_FromDirectory_CustomRegEx3.Size = new System.Drawing.Size(86, 13);
            this.lblTasks_Add_FromDirectory_CustomRegEx3.TabIndex = 105;
            this.lblTasks_Add_FromDirectory_CustomRegEx3.Text = "Custom RegEx 3";
            // 
            // txtTasks_Add_FromDirectory_CustomRegEx1
            // 
            this.txtTasks_Add_FromDirectory_CustomRegEx1.Location = new System.Drawing.Point(782, 90);
            this.txtTasks_Add_FromDirectory_CustomRegEx1.Name = "txtTasks_Add_FromDirectory_CustomRegEx1";
            this.txtTasks_Add_FromDirectory_CustomRegEx1.Size = new System.Drawing.Size(194, 20);
            this.txtTasks_Add_FromDirectory_CustomRegEx1.TabIndex = 104;
            // 
            // lblTasks_Add_FromDirectory_CustomRegEx2
            // 
            this.lblTasks_Add_FromDirectory_CustomRegEx2.AutoSize = true;
            this.lblTasks_Add_FromDirectory_CustomRegEx2.Location = new System.Drawing.Point(689, 119);
            this.lblTasks_Add_FromDirectory_CustomRegEx2.Name = "lblTasks_Add_FromDirectory_CustomRegEx2";
            this.lblTasks_Add_FromDirectory_CustomRegEx2.Size = new System.Drawing.Size(86, 13);
            this.lblTasks_Add_FromDirectory_CustomRegEx2.TabIndex = 103;
            this.lblTasks_Add_FromDirectory_CustomRegEx2.Text = "Custom RegEx 2";
            // 
            // lblTasks_Add_FromDirectory_CustomRegEx1
            // 
            this.lblTasks_Add_FromDirectory_CustomRegEx1.AutoSize = true;
            this.lblTasks_Add_FromDirectory_CustomRegEx1.Location = new System.Drawing.Point(689, 93);
            this.lblTasks_Add_FromDirectory_CustomRegEx1.Name = "lblTasks_Add_FromDirectory_CustomRegEx1";
            this.lblTasks_Add_FromDirectory_CustomRegEx1.Size = new System.Drawing.Size(86, 13);
            this.lblTasks_Add_FromDirectory_CustomRegEx1.TabIndex = 102;
            this.lblTasks_Add_FromDirectory_CustomRegEx1.Text = "Custom RegEx 1";
            // 
            // txtTasks_Add_FromDirectory_ExportInfo
            // 
            this.txtTasks_Add_FromDirectory_ExportInfo.Location = new System.Drawing.Point(439, 142);
            this.txtTasks_Add_FromDirectory_ExportInfo.Multiline = true;
            this.txtTasks_Add_FromDirectory_ExportInfo.Name = "txtTasks_Add_FromDirectory_ExportInfo";
            this.txtTasks_Add_FromDirectory_ExportInfo.Size = new System.Drawing.Size(194, 73);
            this.txtTasks_Add_FromDirectory_ExportInfo.TabIndex = 101;
            // 
            // lblTasks_Add_FromDirectory_ExportInfo
            // 
            this.lblTasks_Add_FromDirectory_ExportInfo.AutoSize = true;
            this.lblTasks_Add_FromDirectory_ExportInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTasks_Add_FromDirectory_ExportInfo.Location = new System.Drawing.Point(351, 145);
            this.lblTasks_Add_FromDirectory_ExportInfo.Name = "lblTasks_Add_FromDirectory_ExportInfo";
            this.lblTasks_Add_FromDirectory_ExportInfo.Size = new System.Drawing.Size(57, 26);
            this.lblTasks_Add_FromDirectory_ExportInfo.TabIndex = 100;
            this.lblTasks_Add_FromDirectory_ExportInfo.Text = "Export info\r\n(JSON)";
            // 
            // txtTasks_Add_FromDirectory_CustomerSpecific
            // 
            this.txtTasks_Add_FromDirectory_CustomerSpecific.Location = new System.Drawing.Point(96, 142);
            this.txtTasks_Add_FromDirectory_CustomerSpecific.Multiline = true;
            this.txtTasks_Add_FromDirectory_CustomerSpecific.Name = "txtTasks_Add_FromDirectory_CustomerSpecific";
            this.txtTasks_Add_FromDirectory_CustomerSpecific.Size = new System.Drawing.Size(194, 73);
            this.txtTasks_Add_FromDirectory_CustomerSpecific.TabIndex = 99;
            this.txtTasks_Add_FromDirectory_CustomerSpecific.Text = resources.GetString("txtTasks_Add_FromDirectory_CustomerSpecific.Text");
            // 
            // lblTasks_Add_FromDirectory_CustomerSpecific
            // 
            this.lblTasks_Add_FromDirectory_CustomerSpecific.AutoSize = true;
            this.lblTasks_Add_FromDirectory_CustomerSpecific.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTasks_Add_FromDirectory_CustomerSpecific.Location = new System.Drawing.Point(8, 145);
            this.lblTasks_Add_FromDirectory_CustomerSpecific.Name = "lblTasks_Add_FromDirectory_CustomerSpecific";
            this.lblTasks_Add_FromDirectory_CustomerSpecific.Size = new System.Drawing.Size(51, 39);
            this.lblTasks_Add_FromDirectory_CustomerSpecific.TabIndex = 98;
            this.lblTasks_Add_FromDirectory_CustomerSpecific.Text = "Customer\r\nspecific\r\n(JSON)";
            // 
            // chkTasks_Add_FromDirectory_IsLive
            // 
            this.chkTasks_Add_FromDirectory_IsLive.AutoSize = true;
            this.chkTasks_Add_FromDirectory_IsLive.Location = new System.Drawing.Point(826, 198);
            this.chkTasks_Add_FromDirectory_IsLive.Name = "chkTasks_Add_FromDirectory_IsLive";
            this.chkTasks_Add_FromDirectory_IsLive.Size = new System.Drawing.Size(95, 17);
            this.chkTasks_Add_FromDirectory_IsLive.TabIndex = 97;
            this.chkTasks_Add_FromDirectory_IsLive.Text = "Customer live?";
            this.chkTasks_Add_FromDirectory_IsLive.UseVisualStyleBackColor = true;
            // 
            // chkTasks_Add_FromDirectory_IsActive
            // 
            this.chkTasks_Add_FromDirectory_IsActive.AutoSize = true;
            this.chkTasks_Add_FromDirectory_IsActive.Location = new System.Drawing.Point(692, 198);
            this.chkTasks_Add_FromDirectory_IsActive.Name = "chkTasks_Add_FromDirectory_IsActive";
            this.chkTasks_Add_FromDirectory_IsActive.Size = new System.Drawing.Size(108, 17);
            this.chkTasks_Add_FromDirectory_IsActive.TabIndex = 96;
            this.chkTasks_Add_FromDirectory_IsActive.Text = "Customer active?";
            this.chkTasks_Add_FromDirectory_IsActive.UseVisualStyleBackColor = true;
            // 
            // txtTasks_Add_FromDirectory_Administration
            // 
            this.txtTasks_Add_FromDirectory_Administration.Location = new System.Drawing.Point(439, 90);
            this.txtTasks_Add_FromDirectory_Administration.Name = "txtTasks_Add_FromDirectory_Administration";
            this.txtTasks_Add_FromDirectory_Administration.Size = new System.Drawing.Size(194, 20);
            this.txtTasks_Add_FromDirectory_Administration.TabIndex = 95;
            // 
            // lblTasks_Add_FromDirectory_Administration
            // 
            this.lblTasks_Add_FromDirectory_Administration.AutoSize = true;
            this.lblTasks_Add_FromDirectory_Administration.Location = new System.Drawing.Point(350, 93);
            this.lblTasks_Add_FromDirectory_Administration.Name = "lblTasks_Add_FromDirectory_Administration";
            this.lblTasks_Add_FromDirectory_Administration.Size = new System.Drawing.Size(72, 13);
            this.lblTasks_Add_FromDirectory_Administration.TabIndex = 94;
            this.lblTasks_Add_FromDirectory_Administration.Text = "Administration";
            // 
            // txtTasks_Add_FromDirectory_EmailAddress
            // 
            this.txtTasks_Add_FromDirectory_EmailAddress.Location = new System.Drawing.Point(439, 116);
            this.txtTasks_Add_FromDirectory_EmailAddress.Name = "txtTasks_Add_FromDirectory_EmailAddress";
            this.txtTasks_Add_FromDirectory_EmailAddress.Size = new System.Drawing.Size(194, 20);
            this.txtTasks_Add_FromDirectory_EmailAddress.TabIndex = 93;
            // 
            // lblTasks_Add_FromDirectory_EmailAddress
            // 
            this.lblTasks_Add_FromDirectory_EmailAddress.AutoSize = true;
            this.lblTasks_Add_FromDirectory_EmailAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTasks_Add_FromDirectory_EmailAddress.Location = new System.Drawing.Point(350, 120);
            this.lblTasks_Add_FromDirectory_EmailAddress.Name = "lblTasks_Add_FromDirectory_EmailAddress";
            this.lblTasks_Add_FromDirectory_EmailAddress.Size = new System.Drawing.Size(72, 13);
            this.lblTasks_Add_FromDirectory_EmailAddress.TabIndex = 92;
            this.lblTasks_Add_FromDirectory_EmailAddress.Text = "Email address";
            // 
            // txtTasks_Add_FromDirectory_PORegEx
            // 
            this.txtTasks_Add_FromDirectory_PORegEx.Location = new System.Drawing.Point(782, 13);
            this.txtTasks_Add_FromDirectory_PORegEx.Name = "txtTasks_Add_FromDirectory_PORegEx";
            this.txtTasks_Add_FromDirectory_PORegEx.Size = new System.Drawing.Size(194, 20);
            this.txtTasks_Add_FromDirectory_PORegEx.TabIndex = 91;
            this.txtTasks_Add_FromDirectory_PORegEx.Text = "\\b[^>]*>(.*?)";
            // 
            // txtTasks_Add_FromDirectory_VAT
            // 
            this.txtTasks_Add_FromDirectory_VAT.Location = new System.Drawing.Point(96, 116);
            this.txtTasks_Add_FromDirectory_VAT.Name = "txtTasks_Add_FromDirectory_VAT";
            this.txtTasks_Add_FromDirectory_VAT.Size = new System.Drawing.Size(194, 20);
            this.txtTasks_Add_FromDirectory_VAT.TabIndex = 89;
            this.txtTasks_Add_FromDirectory_VAT.Text = "NL818382120B02,NL808683640B02";
            // 
            // txtTasks_Add_FromDirectory_IBAN
            // 
            this.txtTasks_Add_FromDirectory_IBAN.Location = new System.Drawing.Point(96, 90);
            this.txtTasks_Add_FromDirectory_IBAN.Name = "txtTasks_Add_FromDirectory_IBAN";
            this.txtTasks_Add_FromDirectory_IBAN.Size = new System.Drawing.Size(194, 20);
            this.txtTasks_Add_FromDirectory_IBAN.TabIndex = 87;
            this.txtTasks_Add_FromDirectory_IBAN.Text = "NL91INGB0659012308,NL80INGB0996114084";
            // 
            // txtTasks_Add_FromDirectory_TaskName
            // 
            this.txtTasks_Add_FromDirectory_TaskName.Location = new System.Drawing.Point(439, 64);
            this.txtTasks_Add_FromDirectory_TaskName.Name = "txtTasks_Add_FromDirectory_TaskName";
            this.txtTasks_Add_FromDirectory_TaskName.Size = new System.Drawing.Size(194, 20);
            this.txtTasks_Add_FromDirectory_TaskName.TabIndex = 85;
            this.txtTasks_Add_FromDirectory_TaskName.Text = "APIConnector";
            // 
            // txtTasks_Add_FromDirectory_Path
            // 
            this.txtTasks_Add_FromDirectory_Path.Location = new System.Drawing.Point(96, 12);
            this.txtTasks_Add_FromDirectory_Path.Name = "txtTasks_Add_FromDirectory_Path";
            this.txtTasks_Add_FromDirectory_Path.Size = new System.Drawing.Size(194, 20);
            this.txtTasks_Add_FromDirectory_Path.TabIndex = 80;
            // 
            // txtTasks_Add_FromDirectory_CustomerGuid
            // 
            this.txtTasks_Add_FromDirectory_CustomerGuid.Location = new System.Drawing.Point(439, 39);
            this.txtTasks_Add_FromDirectory_CustomerGuid.Name = "txtTasks_Add_FromDirectory_CustomerGuid";
            this.txtTasks_Add_FromDirectory_CustomerGuid.Size = new System.Drawing.Size(194, 20);
            this.txtTasks_Add_FromDirectory_CustomerGuid.TabIndex = 78;
            this.txtTasks_Add_FromDirectory_CustomerGuid.Text = "042E888C-E46C-4E19-B15F-D54AF243DADA";
            // 
            // txtTasks_Add_FromDirectory_Result
            // 
            this.txtTasks_Add_FromDirectory_Result.Location = new System.Drawing.Point(7, 260);
            this.txtTasks_Add_FromDirectory_Result.Multiline = true;
            this.txtTasks_Add_FromDirectory_Result.Name = "txtTasks_Add_FromDirectory_Result";
            this.txtTasks_Add_FromDirectory_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtTasks_Add_FromDirectory_Result.Size = new System.Drawing.Size(702, 177);
            this.txtTasks_Add_FromDirectory_Result.TabIndex = 75;
            this.txtTasks_Add_FromDirectory_Result.TabStop = false;
            // 
            // txtTasks_Add_FromDirectory_ProcessID
            // 
            this.txtTasks_Add_FromDirectory_ProcessID.Location = new System.Drawing.Point(96, 64);
            this.txtTasks_Add_FromDirectory_ProcessID.Name = "txtTasks_Add_FromDirectory_ProcessID";
            this.txtTasks_Add_FromDirectory_ProcessID.Size = new System.Drawing.Size(194, 20);
            this.txtTasks_Add_FromDirectory_ProcessID.TabIndex = 73;
            this.txtTasks_Add_FromDirectory_ProcessID.Text = "101";
            // 
            // txtTasks_Add_FromDirectory_ClassificationID
            // 
            this.txtTasks_Add_FromDirectory_ClassificationID.Location = new System.Drawing.Point(439, 13);
            this.txtTasks_Add_FromDirectory_ClassificationID.Name = "txtTasks_Add_FromDirectory_ClassificationID";
            this.txtTasks_Add_FromDirectory_ClassificationID.Size = new System.Drawing.Size(194, 20);
            this.txtTasks_Add_FromDirectory_ClassificationID.TabIndex = 72;
            // 
            // lblTasks_Add_FromDirectory_PORegEx
            // 
            this.lblTasks_Add_FromDirectory_PORegEx.AutoSize = true;
            this.lblTasks_Add_FromDirectory_PORegEx.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTasks_Add_FromDirectory_PORegEx.Location = new System.Drawing.Point(689, 16);
            this.lblTasks_Add_FromDirectory_PORegEx.Name = "lblTasks_Add_FromDirectory_PORegEx";
            this.lblTasks_Add_FromDirectory_PORegEx.Size = new System.Drawing.Size(57, 13);
            this.lblTasks_Add_FromDirectory_PORegEx.TabIndex = 90;
            this.lblTasks_Add_FromDirectory_PORegEx.Text = "PO RegEx";
            // 
            // lblTasks_Add_FromDirectory_VAT
            // 
            this.lblTasks_Add_FromDirectory_VAT.AutoSize = true;
            this.lblTasks_Add_FromDirectory_VAT.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTasks_Add_FromDirectory_VAT.Location = new System.Drawing.Point(7, 119);
            this.lblTasks_Add_FromDirectory_VAT.Name = "lblTasks_Add_FromDirectory_VAT";
            this.lblTasks_Add_FromDirectory_VAT.Size = new System.Drawing.Size(28, 13);
            this.lblTasks_Add_FromDirectory_VAT.TabIndex = 88;
            this.lblTasks_Add_FromDirectory_VAT.Text = "VAT";
            // 
            // lblTasks_Add_FromDirectory_IBAN
            // 
            this.lblTasks_Add_FromDirectory_IBAN.AutoSize = true;
            this.lblTasks_Add_FromDirectory_IBAN.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTasks_Add_FromDirectory_IBAN.Location = new System.Drawing.Point(7, 93);
            this.lblTasks_Add_FromDirectory_IBAN.Name = "lblTasks_Add_FromDirectory_IBAN";
            this.lblTasks_Add_FromDirectory_IBAN.Size = new System.Drawing.Size(32, 13);
            this.lblTasks_Add_FromDirectory_IBAN.TabIndex = 86;
            this.lblTasks_Add_FromDirectory_IBAN.Text = "IBAN";
            // 
            // lblTasks_Add_FromDirectory_TaskName
            // 
            this.lblTasks_Add_FromDirectory_TaskName.AutoSize = true;
            this.lblTasks_Add_FromDirectory_TaskName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTasks_Add_FromDirectory_TaskName.Location = new System.Drawing.Point(350, 67);
            this.lblTasks_Add_FromDirectory_TaskName.Name = "lblTasks_Add_FromDirectory_TaskName";
            this.lblTasks_Add_FromDirectory_TaskName.Size = new System.Drawing.Size(60, 13);
            this.lblTasks_Add_FromDirectory_TaskName.TabIndex = 84;
            this.lblTasks_Add_FromDirectory_TaskName.Text = "Task name";
            // 
            // btnTasks_Add_FromDirectory_Path
            // 
            this.btnTasks_Add_FromDirectory_Path.Location = new System.Drawing.Point(296, 12);
            this.btnTasks_Add_FromDirectory_Path.Name = "btnTasks_Add_FromDirectory_Path";
            this.btnTasks_Add_FromDirectory_Path.Size = new System.Drawing.Size(26, 20);
            this.btnTasks_Add_FromDirectory_Path.TabIndex = 81;
            this.btnTasks_Add_FromDirectory_Path.Text = "...";
            this.btnTasks_Add_FromDirectory_Path.UseVisualStyleBackColor = true;
            this.btnTasks_Add_FromDirectory_Path.Click += new System.EventHandler(this.btnTasks_Add_FromDirectory_Path_Click);
            // 
            // lblTasks_Add_FromDirectory_Path
            // 
            this.lblTasks_Add_FromDirectory_Path.AutoSize = true;
            this.lblTasks_Add_FromDirectory_Path.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTasks_Add_FromDirectory_Path.Location = new System.Drawing.Point(7, 15);
            this.lblTasks_Add_FromDirectory_Path.Name = "lblTasks_Add_FromDirectory_Path";
            this.lblTasks_Add_FromDirectory_Path.Size = new System.Drawing.Size(58, 13);
            this.lblTasks_Add_FromDirectory_Path.TabIndex = 79;
            this.lblTasks_Add_FromDirectory_Path.Text = "Directory";
            // 
            // lblTasks_Add_FromDirectory_CustomerGuid
            // 
            this.lblTasks_Add_FromDirectory_CustomerGuid.AutoSize = true;
            this.lblTasks_Add_FromDirectory_CustomerGuid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTasks_Add_FromDirectory_CustomerGuid.Location = new System.Drawing.Point(350, 42);
            this.lblTasks_Add_FromDirectory_CustomerGuid.Name = "lblTasks_Add_FromDirectory_CustomerGuid";
            this.lblTasks_Add_FromDirectory_CustomerGuid.Size = new System.Drawing.Size(73, 13);
            this.lblTasks_Add_FromDirectory_CustomerGuid.TabIndex = 77;
            this.lblTasks_Add_FromDirectory_CustomerGuid.Text = "CustomerGuid";
            // 
            // lblTasks_Add_FromDirectory_Result
            // 
            this.lblTasks_Add_FromDirectory_Result.AutoSize = true;
            this.lblTasks_Add_FromDirectory_Result.Location = new System.Drawing.Point(8, 244);
            this.lblTasks_Add_FromDirectory_Result.Name = "lblTasks_Add_FromDirectory_Result";
            this.lblTasks_Add_FromDirectory_Result.Size = new System.Drawing.Size(37, 13);
            this.lblTasks_Add_FromDirectory_Result.TabIndex = 76;
            this.lblTasks_Add_FromDirectory_Result.Text = "Result";
            // 
            // btnTasks_Add_FromDirectory_AddTasks
            // 
            this.btnTasks_Add_FromDirectory_AddTasks.Location = new System.Drawing.Point(729, 260);
            this.btnTasks_Add_FromDirectory_AddTasks.Name = "btnTasks_Add_FromDirectory_AddTasks";
            this.btnTasks_Add_FromDirectory_AddTasks.Size = new System.Drawing.Size(144, 23);
            this.btnTasks_Add_FromDirectory_AddTasks.TabIndex = 74;
            this.btnTasks_Add_FromDirectory_AddTasks.Text = "Add tasks (WebAPI)";
            this.btnTasks_Add_FromDirectory_AddTasks.UseVisualStyleBackColor = true;
            this.btnTasks_Add_FromDirectory_AddTasks.Click += new System.EventHandler(this.btnTasks_Add_FromDirectory_AddTasks_Click);
            // 
            // lblTasks_Add_FromDirectory_ProcessID
            // 
            this.lblTasks_Add_FromDirectory_ProcessID.AutoSize = true;
            this.lblTasks_Add_FromDirectory_ProcessID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTasks_Add_FromDirectory_ProcessID.Location = new System.Drawing.Point(7, 67);
            this.lblTasks_Add_FromDirectory_ProcessID.Name = "lblTasks_Add_FromDirectory_ProcessID";
            this.lblTasks_Add_FromDirectory_ProcessID.Size = new System.Drawing.Size(65, 13);
            this.lblTasks_Add_FromDirectory_ProcessID.TabIndex = 71;
            this.lblTasks_Add_FromDirectory_ProcessID.Text = "ProcessID";
            // 
            // lblTasks_Add_FromDirectory_ClassificationID
            // 
            this.lblTasks_Add_FromDirectory_ClassificationID.AutoSize = true;
            this.lblTasks_Add_FromDirectory_ClassificationID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTasks_Add_FromDirectory_ClassificationID.Location = new System.Drawing.Point(350, 16);
            this.lblTasks_Add_FromDirectory_ClassificationID.Name = "lblTasks_Add_FromDirectory_ClassificationID";
            this.lblTasks_Add_FromDirectory_ClassificationID.Size = new System.Drawing.Size(79, 13);
            this.lblTasks_Add_FromDirectory_ClassificationID.TabIndex = 70;
            this.lblTasks_Add_FromDirectory_ClassificationID.Text = "ClassificationID";
            // 
            // tabDataChanges
            // 
            this.tabDataChanges.Controls.Add(this.tabControl4);
            this.tabDataChanges.Location = new System.Drawing.Point(4, 22);
            this.tabDataChanges.Name = "tabDataChanges";
            this.tabDataChanges.Size = new System.Drawing.Size(1008, 592);
            this.tabDataChanges.TabIndex = 5;
            this.tabDataChanges.Text = "DataChanges";
            // 
            // tabControl4
            // 
            this.tabControl4.Controls.Add(this.tabChange_GetList);
            this.tabControl4.Controls.Add(this.tabDataChange_Create);
            this.tabControl4.Controls.Add(this.tabChange_GetByID);
            this.tabControl4.Controls.Add(this.tabChange_Update);
            this.tabControl4.Controls.Add(this.tabDataChange_AddLocal);
            this.tabControl4.Location = new System.Drawing.Point(8, 6);
            this.tabControl4.Name = "tabControl4";
            this.tabControl4.SelectedIndex = 0;
            this.tabControl4.Size = new System.Drawing.Size(858, 583);
            this.tabControl4.TabIndex = 0;
            // 
            // tabChange_GetList
            // 
            this.tabChange_GetList.Controls.Add(this.dgvChange_GetList_Result);
            this.tabChange_GetList.Controls.Add(this.lblChange_GetList_Result);
            this.tabChange_GetList.Controls.Add(this.txtChange_GetList_Result);
            this.tabChange_GetList.Controls.Add(this.txtChange_GetList_ChangeId);
            this.tabChange_GetList.Controls.Add(this.btnChange_GetList_SendRequest);
            this.tabChange_GetList.Controls.Add(this.lblChange_GetList_ChangeId);
            this.tabChange_GetList.Location = new System.Drawing.Point(4, 22);
            this.tabChange_GetList.Name = "tabChange_GetList";
            this.tabChange_GetList.Size = new System.Drawing.Size(850, 557);
            this.tabChange_GetList.TabIndex = 55;
            this.tabChange_GetList.Text = "List Changes";
            this.tabChange_GetList.UseVisualStyleBackColor = true;
            // 
            // dgvChange_GetList_Result
            // 
            this.dgvChange_GetList_Result.AllowUserToAddRows = false;
            this.dgvChange_GetList_Result.AllowUserToDeleteRows = false;
            this.dgvChange_GetList_Result.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChange_GetList_Result.Location = new System.Drawing.Point(6, 65);
            this.dgvChange_GetList_Result.Name = "dgvChange_GetList_Result";
            this.dgvChange_GetList_Result.ReadOnly = true;
            this.dgvChange_GetList_Result.Size = new System.Drawing.Size(702, 150);
            this.dgvChange_GetList_Result.TabIndex = 47;
            // 
            // lblChange_GetList_Result
            // 
            this.lblChange_GetList_Result.AutoSize = true;
            this.lblChange_GetList_Result.Location = new System.Drawing.Point(8, 49);
            this.lblChange_GetList_Result.Name = "lblChange_GetList_Result";
            this.lblChange_GetList_Result.Size = new System.Drawing.Size(37, 13);
            this.lblChange_GetList_Result.TabIndex = 46;
            this.lblChange_GetList_Result.Text = "Result";
            // 
            // txtChange_GetList_Result
            // 
            this.txtChange_GetList_Result.Location = new System.Drawing.Point(6, 221);
            this.txtChange_GetList_Result.Multiline = true;
            this.txtChange_GetList_Result.Name = "txtChange_GetList_Result";
            this.txtChange_GetList_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtChange_GetList_Result.Size = new System.Drawing.Size(702, 177);
            this.txtChange_GetList_Result.TabIndex = 45;
            // 
            // txtChange_GetList_ChangeId
            // 
            this.txtChange_GetList_ChangeId.Location = new System.Drawing.Point(95, 19);
            this.txtChange_GetList_ChangeId.Name = "txtChange_GetList_ChangeId";
            this.txtChange_GetList_ChangeId.Size = new System.Drawing.Size(194, 20);
            this.txtChange_GetList_ChangeId.TabIndex = 43;
            this.txtChange_GetList_ChangeId.Text = "0";
            // 
            // btnChange_GetList_SendRequest
            // 
            this.btnChange_GetList_SendRequest.Location = new System.Drawing.Point(345, 17);
            this.btnChange_GetList_SendRequest.Name = "btnChange_GetList_SendRequest";
            this.btnChange_GetList_SendRequest.Size = new System.Drawing.Size(136, 23);
            this.btnChange_GetList_SendRequest.TabIndex = 44;
            this.btnChange_GetList_SendRequest.Text = "Get list of Changes";
            this.btnChange_GetList_SendRequest.UseVisualStyleBackColor = true;
            this.btnChange_GetList_SendRequest.Click += new System.EventHandler(this.btnChange_GetList_SendRequest_Click);
            // 
            // lblChange_GetList_ChangeId
            // 
            this.lblChange_GetList_ChangeId.AutoSize = true;
            this.lblChange_GetList_ChangeId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChange_GetList_ChangeId.Location = new System.Drawing.Point(6, 22);
            this.lblChange_GetList_ChangeId.Name = "lblChange_GetList_ChangeId";
            this.lblChange_GetList_ChangeId.Size = new System.Drawing.Size(91, 13);
            this.lblChange_GetList_ChangeId.TabIndex = 42;
            this.lblChange_GetList_ChangeId.Text = "From changeId";
            // 
            // tabDataChange_Create
            // 
            this.tabDataChange_Create.Controls.Add(this.cboDataChange_Create_ChangeType);
            this.tabDataChange_Create.Controls.Add(this.lblDataChange_Create_ChangeType);
            this.tabDataChange_Create.Controls.Add(this.lblDataChange_Create_KeyValueExample);
            this.tabDataChange_Create.Controls.Add(this.lblDataChange_Create_KeyColumnExample);
            this.tabDataChange_Create.Controls.Add(this.txtDataChange_Create_KeyValue);
            this.tabDataChange_Create.Controls.Add(this.txtDataChange_Create_KeyColumn);
            this.tabDataChange_Create.Controls.Add(this.txtDataChange_Create_Result);
            this.tabDataChange_Create.Controls.Add(this.txtDataChange_Create_TableName);
            this.tabDataChange_Create.Controls.Add(this.lblDataChange_Create_KeyValue);
            this.tabDataChange_Create.Controls.Add(this.lblDataChange_Create_KeyColumn);
            this.tabDataChange_Create.Controls.Add(this.lblDataChange_Create_Result);
            this.tabDataChange_Create.Controls.Add(this.btnDataChange_Create_SendRequest);
            this.tabDataChange_Create.Controls.Add(this.lblDataChange_Create_TableName);
            this.tabDataChange_Create.Location = new System.Drawing.Point(4, 22);
            this.tabDataChange_Create.Name = "tabDataChange_Create";
            this.tabDataChange_Create.Size = new System.Drawing.Size(850, 557);
            this.tabDataChange_Create.TabIndex = 56;
            this.tabDataChange_Create.Text = "Create Change";
            this.tabDataChange_Create.UseVisualStyleBackColor = true;
            // 
            // cboDataChange_Create_ChangeType
            // 
            this.cboDataChange_Create_ChangeType.FormattingEnabled = true;
            this.cboDataChange_Create_ChangeType.Items.AddRange(new object[] {
            "New",
            "Updated",
            "Deleted"});
            this.cboDataChange_Create_ChangeType.Location = new System.Drawing.Point(107, 98);
            this.cboDataChange_Create_ChangeType.Name = "cboDataChange_Create_ChangeType";
            this.cboDataChange_Create_ChangeType.Size = new System.Drawing.Size(121, 21);
            this.cboDataChange_Create_ChangeType.TabIndex = 53;
            this.cboDataChange_Create_ChangeType.Text = "New";
            // 
            // lblDataChange_Create_ChangeType
            // 
            this.lblDataChange_Create_ChangeType.AutoSize = true;
            this.lblDataChange_Create_ChangeType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataChange_Create_ChangeType.Location = new System.Drawing.Point(7, 101);
            this.lblDataChange_Create_ChangeType.Name = "lblDataChange_Create_ChangeType";
            this.lblDataChange_Create_ChangeType.Size = new System.Drawing.Size(78, 13);
            this.lblDataChange_Create_ChangeType.TabIndex = 52;
            this.lblDataChange_Create_ChangeType.Text = "ChangeType";
            // 
            // lblDataChange_Create_KeyValueExample
            // 
            this.lblDataChange_Create_KeyValueExample.AutoSize = true;
            this.lblDataChange_Create_KeyValueExample.Location = new System.Drawing.Point(186, 74);
            this.lblDataChange_Create_KeyValueExample.Name = "lblDataChange_Create_KeyValueExample";
            this.lblDataChange_Create_KeyValueExample.Size = new System.Drawing.Size(65, 13);
            this.lblDataChange_Create_KeyValueExample.TabIndex = 51;
            this.lblDataChange_Create_KeyValueExample.Text = "Example: 12";
            // 
            // lblDataChange_Create_KeyColumnExample
            // 
            this.lblDataChange_Create_KeyColumnExample.AutoSize = true;
            this.lblDataChange_Create_KeyColumnExample.Location = new System.Drawing.Point(186, 48);
            this.lblDataChange_Create_KeyColumnExample.Name = "lblDataChange_Create_KeyColumnExample";
            this.lblDataChange_Create_KeyColumnExample.Size = new System.Drawing.Size(64, 13);
            this.lblDataChange_Create_KeyColumnExample.TabIndex = 50;
            this.lblDataChange_Create_KeyColumnExample.Text = "Example: ID";
            // 
            // txtDataChange_Create_KeyValue
            // 
            this.txtDataChange_Create_KeyValue.Location = new System.Drawing.Point(107, 71);
            this.txtDataChange_Create_KeyValue.Name = "txtDataChange_Create_KeyValue";
            this.txtDataChange_Create_KeyValue.Size = new System.Drawing.Size(73, 20);
            this.txtDataChange_Create_KeyValue.TabIndex = 49;
            // 
            // txtDataChange_Create_KeyColumn
            // 
            this.txtDataChange_Create_KeyColumn.Location = new System.Drawing.Point(107, 45);
            this.txtDataChange_Create_KeyColumn.Name = "txtDataChange_Create_KeyColumn";
            this.txtDataChange_Create_KeyColumn.Size = new System.Drawing.Size(73, 20);
            this.txtDataChange_Create_KeyColumn.TabIndex = 47;
            // 
            // txtDataChange_Create_Result
            // 
            this.txtDataChange_Create_Result.Location = new System.Drawing.Point(6, 221);
            this.txtDataChange_Create_Result.Multiline = true;
            this.txtDataChange_Create_Result.Name = "txtDataChange_Create_Result";
            this.txtDataChange_Create_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtDataChange_Create_Result.Size = new System.Drawing.Size(702, 177);
            this.txtDataChange_Create_Result.TabIndex = 44;
            // 
            // txtDataChange_Create_TableName
            // 
            this.txtDataChange_Create_TableName.Location = new System.Drawing.Point(107, 19);
            this.txtDataChange_Create_TableName.Name = "txtDataChange_Create_TableName";
            this.txtDataChange_Create_TableName.Size = new System.Drawing.Size(194, 20);
            this.txtDataChange_Create_TableName.TabIndex = 42;
            // 
            // lblDataChange_Create_KeyValue
            // 
            this.lblDataChange_Create_KeyValue.AutoSize = true;
            this.lblDataChange_Create_KeyValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataChange_Create_KeyValue.Location = new System.Drawing.Point(6, 74);
            this.lblDataChange_Create_KeyValue.Name = "lblDataChange_Create_KeyValue";
            this.lblDataChange_Create_KeyValue.Size = new System.Drawing.Size(60, 13);
            this.lblDataChange_Create_KeyValue.TabIndex = 48;
            this.lblDataChange_Create_KeyValue.Text = "KeyValue";
            // 
            // lblDataChange_Create_KeyColumn
            // 
            this.lblDataChange_Create_KeyColumn.AutoSize = true;
            this.lblDataChange_Create_KeyColumn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataChange_Create_KeyColumn.Location = new System.Drawing.Point(6, 48);
            this.lblDataChange_Create_KeyColumn.Name = "lblDataChange_Create_KeyColumn";
            this.lblDataChange_Create_KeyColumn.Size = new System.Drawing.Size(69, 13);
            this.lblDataChange_Create_KeyColumn.TabIndex = 46;
            this.lblDataChange_Create_KeyColumn.Text = "KeyColumn";
            // 
            // lblDataChange_Create_Result
            // 
            this.lblDataChange_Create_Result.AutoSize = true;
            this.lblDataChange_Create_Result.Location = new System.Drawing.Point(7, 205);
            this.lblDataChange_Create_Result.Name = "lblDataChange_Create_Result";
            this.lblDataChange_Create_Result.Size = new System.Drawing.Size(37, 13);
            this.lblDataChange_Create_Result.TabIndex = 45;
            this.lblDataChange_Create_Result.Text = "Result";
            // 
            // btnDataChange_Create_SendRequest
            // 
            this.btnDataChange_Create_SendRequest.Location = new System.Drawing.Point(345, 17);
            this.btnDataChange_Create_SendRequest.Name = "btnDataChange_Create_SendRequest";
            this.btnDataChange_Create_SendRequest.Size = new System.Drawing.Size(124, 23);
            this.btnDataChange_Create_SendRequest.TabIndex = 43;
            this.btnDataChange_Create_SendRequest.Text = "Add Change";
            this.btnDataChange_Create_SendRequest.UseVisualStyleBackColor = true;
            this.btnDataChange_Create_SendRequest.Click += new System.EventHandler(this.btnDataChange_Create_SendRequest_Click);
            // 
            // lblDataChange_Create_TableName
            // 
            this.lblDataChange_Create_TableName.AutoSize = true;
            this.lblDataChange_Create_TableName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataChange_Create_TableName.Location = new System.Drawing.Point(6, 22);
            this.lblDataChange_Create_TableName.Name = "lblDataChange_Create_TableName";
            this.lblDataChange_Create_TableName.Size = new System.Drawing.Size(75, 13);
            this.lblDataChange_Create_TableName.TabIndex = 41;
            this.lblDataChange_Create_TableName.Text = "Table Name";
            // 
            // tabChange_GetByID
            // 
            this.tabChange_GetByID.Controls.Add(this.txtChange_GetById_ID);
            this.tabChange_GetByID.Controls.Add(this.txtChange_GetById_Result);
            this.tabChange_GetByID.Controls.Add(this.lblChange_GetById_ID);
            this.tabChange_GetByID.Controls.Add(this.btnChange_GetById_SendRequest);
            this.tabChange_GetByID.Controls.Add(this.lblChange_GetById_Result);
            this.tabChange_GetByID.Location = new System.Drawing.Point(4, 22);
            this.tabChange_GetByID.Name = "tabChange_GetByID";
            this.tabChange_GetByID.Size = new System.Drawing.Size(850, 557);
            this.tabChange_GetByID.TabIndex = 57;
            this.tabChange_GetByID.Text = "Get Change";
            this.tabChange_GetByID.UseVisualStyleBackColor = true;
            // 
            // txtChange_GetById_ID
            // 
            this.txtChange_GetById_ID.Location = new System.Drawing.Point(95, 10);
            this.txtChange_GetById_ID.Name = "txtChange_GetById_ID";
            this.txtChange_GetById_ID.Size = new System.Drawing.Size(194, 20);
            this.txtChange_GetById_ID.TabIndex = 44;
            this.txtChange_GetById_ID.Text = "17";
            // 
            // txtChange_GetById_Result
            // 
            this.txtChange_GetById_Result.Location = new System.Drawing.Point(6, 229);
            this.txtChange_GetById_Result.Multiline = true;
            this.txtChange_GetById_Result.Name = "txtChange_GetById_Result";
            this.txtChange_GetById_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtChange_GetById_Result.Size = new System.Drawing.Size(702, 177);
            this.txtChange_GetById_Result.TabIndex = 40;
            // 
            // lblChange_GetById_ID
            // 
            this.lblChange_GetById_ID.AutoSize = true;
            this.lblChange_GetById_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChange_GetById_ID.Location = new System.Drawing.Point(6, 13);
            this.lblChange_GetById_ID.Name = "lblChange_GetById_ID";
            this.lblChange_GetById_ID.Size = new System.Drawing.Size(20, 13);
            this.lblChange_GetById_ID.TabIndex = 43;
            this.lblChange_GetById_ID.Text = "ID";
            // 
            // btnChange_GetById_SendRequest
            // 
            this.btnChange_GetById_SendRequest.Location = new System.Drawing.Point(345, 8);
            this.btnChange_GetById_SendRequest.Name = "btnChange_GetById_SendRequest";
            this.btnChange_GetById_SendRequest.Size = new System.Drawing.Size(119, 23);
            this.btnChange_GetById_SendRequest.TabIndex = 42;
            this.btnChange_GetById_SendRequest.Text = "Get Change";
            this.btnChange_GetById_SendRequest.UseVisualStyleBackColor = true;
            this.btnChange_GetById_SendRequest.Click += new System.EventHandler(this.btnChange_GetById_SendRequest_Click);
            // 
            // lblChange_GetById_Result
            // 
            this.lblChange_GetById_Result.AutoSize = true;
            this.lblChange_GetById_Result.Location = new System.Drawing.Point(7, 213);
            this.lblChange_GetById_Result.Name = "lblChange_GetById_Result";
            this.lblChange_GetById_Result.Size = new System.Drawing.Size(37, 13);
            this.lblChange_GetById_Result.TabIndex = 41;
            this.lblChange_GetById_Result.Text = "Result";
            // 
            // tabChange_Update
            // 
            this.tabChange_Update.Controls.Add(this.label2);
            this.tabChange_Update.Controls.Add(this.label1);
            this.tabChange_Update.Controls.Add(this.cboChange_Update_ChangeType);
            this.tabChange_Update.Controls.Add(this.lblChange_Update_Result);
            this.tabChange_Update.Controls.Add(this.txtChange_Update_Result);
            this.tabChange_Update.Controls.Add(this.txtChange_Update_ChangeId);
            this.tabChange_Update.Controls.Add(this.btnChange_Update_SendRequest);
            this.tabChange_Update.Controls.Add(this.lblChange_Update_ChangeType);
            this.tabChange_Update.Controls.Add(this.lblChange_Update_ChangeId);
            this.tabChange_Update.Location = new System.Drawing.Point(4, 22);
            this.tabChange_Update.Name = "tabChange_Update";
            this.tabChange_Update.Size = new System.Drawing.Size(850, 557);
            this.tabChange_Update.TabIndex = 58;
            this.tabChange_Update.Text = "Update Change";
            this.tabChange_Update.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(342, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(246, 13);
            this.label2.TabIndex = 45;
            this.label2.Text = "Method vereist debuggen om te kunnen gebruiken";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(342, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(249, 13);
            this.label1.TabIndex = 44;
            this.label1.Text = "NIET IN GEBRUIK IN LIBRARY UPDATER";
            // 
            // cboChange_Update_ChangeType
            // 
            this.cboChange_Update_ChangeType.FormattingEnabled = true;
            this.cboChange_Update_ChangeType.Items.AddRange(new object[] {
            "New",
            "Updated",
            "Deleted"});
            this.cboChange_Update_ChangeType.Location = new System.Drawing.Point(95, 44);
            this.cboChange_Update_ChangeType.Name = "cboChange_Update_ChangeType";
            this.cboChange_Update_ChangeType.Size = new System.Drawing.Size(121, 21);
            this.cboChange_Update_ChangeType.TabIndex = 43;
            this.cboChange_Update_ChangeType.Text = "New";
            // 
            // lblChange_Update_Result
            // 
            this.lblChange_Update_Result.AutoSize = true;
            this.lblChange_Update_Result.Location = new System.Drawing.Point(7, 205);
            this.lblChange_Update_Result.Name = "lblChange_Update_Result";
            this.lblChange_Update_Result.Size = new System.Drawing.Size(37, 13);
            this.lblChange_Update_Result.TabIndex = 42;
            this.lblChange_Update_Result.Text = "Result";
            // 
            // txtChange_Update_Result
            // 
            this.txtChange_Update_Result.Location = new System.Drawing.Point(6, 221);
            this.txtChange_Update_Result.Multiline = true;
            this.txtChange_Update_Result.Name = "txtChange_Update_Result";
            this.txtChange_Update_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtChange_Update_Result.Size = new System.Drawing.Size(702, 177);
            this.txtChange_Update_Result.TabIndex = 41;
            // 
            // txtChange_Update_ChangeId
            // 
            this.txtChange_Update_ChangeId.Location = new System.Drawing.Point(95, 19);
            this.txtChange_Update_ChangeId.Name = "txtChange_Update_ChangeId";
            this.txtChange_Update_ChangeId.Size = new System.Drawing.Size(194, 20);
            this.txtChange_Update_ChangeId.TabIndex = 39;
            // 
            // btnChange_Update_SendRequest
            // 
            this.btnChange_Update_SendRequest.Location = new System.Drawing.Point(345, 17);
            this.btnChange_Update_SendRequest.Name = "btnChange_Update_SendRequest";
            this.btnChange_Update_SendRequest.Size = new System.Drawing.Size(136, 23);
            this.btnChange_Update_SendRequest.TabIndex = 40;
            this.btnChange_Update_SendRequest.Text = "Update Change";
            this.btnChange_Update_SendRequest.UseVisualStyleBackColor = true;
            this.btnChange_Update_SendRequest.Click += new System.EventHandler(this.btnChange_Update_SendRequest_Click);
            // 
            // lblChange_Update_ChangeType
            // 
            this.lblChange_Update_ChangeType.AutoSize = true;
            this.lblChange_Update_ChangeType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChange_Update_ChangeType.Location = new System.Drawing.Point(6, 47);
            this.lblChange_Update_ChangeType.Name = "lblChange_Update_ChangeType";
            this.lblChange_Update_ChangeType.Size = new System.Drawing.Size(78, 13);
            this.lblChange_Update_ChangeType.TabIndex = 38;
            this.lblChange_Update_ChangeType.Text = "ChangeType";
            // 
            // lblChange_Update_ChangeId
            // 
            this.lblChange_Update_ChangeId.AutoSize = true;
            this.lblChange_Update_ChangeId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChange_Update_ChangeId.Location = new System.Drawing.Point(6, 22);
            this.lblChange_Update_ChangeId.Name = "lblChange_Update_ChangeId";
            this.lblChange_Update_ChangeId.Size = new System.Drawing.Size(61, 13);
            this.lblChange_Update_ChangeId.TabIndex = 37;
            this.lblChange_Update_ChangeId.Text = "ChangeId";
            // 
            // tabDataChange_AddLocal
            // 
            this.tabDataChange_AddLocal.Controls.Add(this.cboDataChange_AddLocalChange_ChangeType);
            this.tabDataChange_AddLocal.Controls.Add(this.lblDataChange_AddLocalChange_ChangeType);
            this.tabDataChange_AddLocal.Controls.Add(this.txtDataChange_AddLocalChange_Data);
            this.tabDataChange_AddLocal.Controls.Add(this.txtDataChange_AddLocalChange_TableName);
            this.tabDataChange_AddLocal.Controls.Add(this.txtDataChange_AddLocalChange_Result);
            this.tabDataChange_AddLocal.Controls.Add(this.txtDataChange_AddLocalChange_LocalID);
            this.tabDataChange_AddLocal.Controls.Add(this.lblDataChange_AddLocalChange_Data);
            this.tabDataChange_AddLocal.Controls.Add(this.lblDataChange_AddLocalChange_TableName);
            this.tabDataChange_AddLocal.Controls.Add(this.lblDataChange_AddLocalChange_Result);
            this.tabDataChange_AddLocal.Controls.Add(this.btnDataChange_AddLocalChange_SendRequest);
            this.tabDataChange_AddLocal.Controls.Add(this.lblDataChange_AddLocalChange_LocalID);
            this.tabDataChange_AddLocal.Location = new System.Drawing.Point(4, 22);
            this.tabDataChange_AddLocal.Name = "tabDataChange_AddLocal";
            this.tabDataChange_AddLocal.Size = new System.Drawing.Size(850, 557);
            this.tabDataChange_AddLocal.TabIndex = 59;
            this.tabDataChange_AddLocal.Text = "Add Local Change";
            this.tabDataChange_AddLocal.UseVisualStyleBackColor = true;
            // 
            // cboDataChange_AddLocalChange_ChangeType
            // 
            this.cboDataChange_AddLocalChange_ChangeType.FormattingEnabled = true;
            this.cboDataChange_AddLocalChange_ChangeType.Items.AddRange(new object[] {
            "New",
            "Updated",
            "Deleted"});
            this.cboDataChange_AddLocalChange_ChangeType.Location = new System.Drawing.Point(107, 71);
            this.cboDataChange_AddLocalChange_ChangeType.Name = "cboDataChange_AddLocalChange_ChangeType";
            this.cboDataChange_AddLocalChange_ChangeType.Size = new System.Drawing.Size(121, 21);
            this.cboDataChange_AddLocalChange_ChangeType.TabIndex = 66;
            this.cboDataChange_AddLocalChange_ChangeType.Text = "New";
            // 
            // lblDataChange_AddLocalChange_ChangeType
            // 
            this.lblDataChange_AddLocalChange_ChangeType.AutoSize = true;
            this.lblDataChange_AddLocalChange_ChangeType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataChange_AddLocalChange_ChangeType.Location = new System.Drawing.Point(6, 74);
            this.lblDataChange_AddLocalChange_ChangeType.Name = "lblDataChange_AddLocalChange_ChangeType";
            this.lblDataChange_AddLocalChange_ChangeType.Size = new System.Drawing.Size(78, 13);
            this.lblDataChange_AddLocalChange_ChangeType.TabIndex = 65;
            this.lblDataChange_AddLocalChange_ChangeType.Text = "ChangeType";
            // 
            // txtDataChange_AddLocalChange_Data
            // 
            this.txtDataChange_AddLocalChange_Data.Location = new System.Drawing.Point(107, 97);
            this.txtDataChange_AddLocalChange_Data.Multiline = true;
            this.txtDataChange_AddLocalChange_Data.Name = "txtDataChange_AddLocalChange_Data";
            this.txtDataChange_AddLocalChange_Data.Size = new System.Drawing.Size(362, 100);
            this.txtDataChange_AddLocalChange_Data.TabIndex = 62;
            // 
            // txtDataChange_AddLocalChange_TableName
            // 
            this.txtDataChange_AddLocalChange_TableName.Location = new System.Drawing.Point(107, 45);
            this.txtDataChange_AddLocalChange_TableName.Name = "txtDataChange_AddLocalChange_TableName";
            this.txtDataChange_AddLocalChange_TableName.Size = new System.Drawing.Size(194, 20);
            this.txtDataChange_AddLocalChange_TableName.TabIndex = 60;
            // 
            // txtDataChange_AddLocalChange_Result
            // 
            this.txtDataChange_AddLocalChange_Result.Location = new System.Drawing.Point(6, 221);
            this.txtDataChange_AddLocalChange_Result.Multiline = true;
            this.txtDataChange_AddLocalChange_Result.Name = "txtDataChange_AddLocalChange_Result";
            this.txtDataChange_AddLocalChange_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtDataChange_AddLocalChange_Result.Size = new System.Drawing.Size(702, 177);
            this.txtDataChange_AddLocalChange_Result.TabIndex = 57;
            // 
            // txtDataChange_AddLocalChange_LocalID
            // 
            this.txtDataChange_AddLocalChange_LocalID.Location = new System.Drawing.Point(107, 19);
            this.txtDataChange_AddLocalChange_LocalID.Name = "txtDataChange_AddLocalChange_LocalID";
            this.txtDataChange_AddLocalChange_LocalID.Size = new System.Drawing.Size(194, 20);
            this.txtDataChange_AddLocalChange_LocalID.TabIndex = 55;
            // 
            // lblDataChange_AddLocalChange_Data
            // 
            this.lblDataChange_AddLocalChange_Data.AutoSize = true;
            this.lblDataChange_AddLocalChange_Data.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataChange_AddLocalChange_Data.Location = new System.Drawing.Point(6, 99);
            this.lblDataChange_AddLocalChange_Data.Name = "lblDataChange_AddLocalChange_Data";
            this.lblDataChange_AddLocalChange_Data.Size = new System.Drawing.Size(78, 13);
            this.lblDataChange_AddLocalChange_Data.TabIndex = 61;
            this.lblDataChange_AddLocalChange_Data.Text = "Data (JSON)";
            // 
            // lblDataChange_AddLocalChange_TableName
            // 
            this.lblDataChange_AddLocalChange_TableName.AutoSize = true;
            this.lblDataChange_AddLocalChange_TableName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataChange_AddLocalChange_TableName.Location = new System.Drawing.Point(6, 48);
            this.lblDataChange_AddLocalChange_TableName.Name = "lblDataChange_AddLocalChange_TableName";
            this.lblDataChange_AddLocalChange_TableName.Size = new System.Drawing.Size(75, 13);
            this.lblDataChange_AddLocalChange_TableName.TabIndex = 59;
            this.lblDataChange_AddLocalChange_TableName.Text = "Table Name";
            // 
            // lblDataChange_AddLocalChange_Result
            // 
            this.lblDataChange_AddLocalChange_Result.AutoSize = true;
            this.lblDataChange_AddLocalChange_Result.Location = new System.Drawing.Point(7, 205);
            this.lblDataChange_AddLocalChange_Result.Name = "lblDataChange_AddLocalChange_Result";
            this.lblDataChange_AddLocalChange_Result.Size = new System.Drawing.Size(37, 13);
            this.lblDataChange_AddLocalChange_Result.TabIndex = 58;
            this.lblDataChange_AddLocalChange_Result.Text = "Result";
            // 
            // btnDataChange_AddLocalChange_SendRequest
            // 
            this.btnDataChange_AddLocalChange_SendRequest.Location = new System.Drawing.Point(345, 17);
            this.btnDataChange_AddLocalChange_SendRequest.Name = "btnDataChange_AddLocalChange_SendRequest";
            this.btnDataChange_AddLocalChange_SendRequest.Size = new System.Drawing.Size(124, 23);
            this.btnDataChange_AddLocalChange_SendRequest.TabIndex = 56;
            this.btnDataChange_AddLocalChange_SendRequest.Text = "Add Change";
            this.btnDataChange_AddLocalChange_SendRequest.UseVisualStyleBackColor = true;
            this.btnDataChange_AddLocalChange_SendRequest.Click += new System.EventHandler(this.btnDataChange_AddLocalChange_SendRequest_Click);
            // 
            // lblDataChange_AddLocalChange_LocalID
            // 
            this.lblDataChange_AddLocalChange_LocalID.AutoSize = true;
            this.lblDataChange_AddLocalChange_LocalID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataChange_AddLocalChange_LocalID.Location = new System.Drawing.Point(6, 22);
            this.lblDataChange_AddLocalChange_LocalID.Name = "lblDataChange_AddLocalChange_LocalID";
            this.lblDataChange_AddLocalChange_LocalID.Size = new System.Drawing.Size(89, 13);
            this.lblDataChange_AddLocalChange_LocalID.TabIndex = 54;
            this.lblDataChange_AddLocalChange_LocalID.Text = "LocalID (Guid)";
            // 
            // tabReports
            // 
            this.tabReports.BackColor = System.Drawing.SystemColors.Control;
            this.tabReports.Controls.Add(this.tcReports);
            this.tabReports.Location = new System.Drawing.Point(4, 22);
            this.tabReports.Name = "tabReports";
            this.tabReports.Size = new System.Drawing.Size(1008, 592);
            this.tabReports.TabIndex = 6;
            this.tabReports.Text = "Reports";
            // 
            // tcReports
            // 
            this.tcReports.Controls.Add(this.tabReports_GetReportList);
            this.tcReports.Controls.Add(this.tabReports_GetReport);
            this.tcReports.Location = new System.Drawing.Point(8, 6);
            this.tcReports.Name = "tcReports";
            this.tcReports.SelectedIndex = 0;
            this.tcReports.Size = new System.Drawing.Size(858, 583);
            this.tcReports.TabIndex = 1;
            // 
            // tabReports_GetReportList
            // 
            this.tabReports_GetReportList.Controls.Add(this.dgvReports_GetList_Result);
            this.tabReports_GetReportList.Controls.Add(this.lblReports_GetList_Result);
            this.tabReports_GetReportList.Controls.Add(this.txtReports_GetList_Result);
            this.tabReports_GetReportList.Controls.Add(this.btnReports_GetList_SendRequest);
            this.tabReports_GetReportList.Location = new System.Drawing.Point(4, 22);
            this.tabReports_GetReportList.Name = "tabReports_GetReportList";
            this.tabReports_GetReportList.Size = new System.Drawing.Size(850, 557);
            this.tabReports_GetReportList.TabIndex = 3;
            this.tabReports_GetReportList.Text = "Get report list";
            // 
            // dgvReports_GetList_Result
            // 
            this.dgvReports_GetList_Result.AllowUserToAddRows = false;
            this.dgvReports_GetList_Result.AllowUserToDeleteRows = false;
            this.dgvReports_GetList_Result.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReports_GetList_Result.Location = new System.Drawing.Point(6, 68);
            this.dgvReports_GetList_Result.Name = "dgvReports_GetList_Result";
            this.dgvReports_GetList_Result.ReadOnly = true;
            this.dgvReports_GetList_Result.Size = new System.Drawing.Size(702, 150);
            this.dgvReports_GetList_Result.TabIndex = 17;
            // 
            // lblReports_GetList_Result
            // 
            this.lblReports_GetList_Result.AutoSize = true;
            this.lblReports_GetList_Result.Location = new System.Drawing.Point(3, 52);
            this.lblReports_GetList_Result.Name = "lblReports_GetList_Result";
            this.lblReports_GetList_Result.Size = new System.Drawing.Size(37, 13);
            this.lblReports_GetList_Result.TabIndex = 16;
            this.lblReports_GetList_Result.Text = "Result";
            // 
            // txtReports_GetList_Result
            // 
            this.txtReports_GetList_Result.Location = new System.Drawing.Point(6, 224);
            this.txtReports_GetList_Result.Multiline = true;
            this.txtReports_GetList_Result.Name = "txtReports_GetList_Result";
            this.txtReports_GetList_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtReports_GetList_Result.Size = new System.Drawing.Size(702, 177);
            this.txtReports_GetList_Result.TabIndex = 15;
            // 
            // btnReports_GetList_SendRequest
            // 
            this.btnReports_GetList_SendRequest.Location = new System.Drawing.Point(6, 18);
            this.btnReports_GetList_SendRequest.Name = "btnReports_GetList_SendRequest";
            this.btnReports_GetList_SendRequest.Size = new System.Drawing.Size(98, 23);
            this.btnReports_GetList_SendRequest.TabIndex = 0;
            this.btnReports_GetList_SendRequest.Text = "Get report list";
            this.btnReports_GetList_SendRequest.UseVisualStyleBackColor = true;
            this.btnReports_GetList_SendRequest.Click += new System.EventHandler(this.btnReports_GetList_SendRequest_Click);
            // 
            // tabReports_GetReport
            // 
            this.tabReports_GetReport.Controls.Add(this.tcReports_GetReportByID_Result);
            this.tabReports_GetReport.Controls.Add(this.txtReports_GetByID_ARG05);
            this.tabReports_GetReport.Controls.Add(this.lblReports_GetByID_ARG05);
            this.tabReports_GetReport.Controls.Add(this.txtReports_GetByID_ARG04);
            this.tabReports_GetReport.Controls.Add(this.lblReports_GetByID_ARG04);
            this.tabReports_GetReport.Controls.Add(this.txtReports_GetByID_ARG03);
            this.tabReports_GetReport.Controls.Add(this.lblReports_GetByID_ARG03);
            this.tabReports_GetReport.Controls.Add(this.txtReports_GetByID_ARG02);
            this.tabReports_GetReport.Controls.Add(this.lblReports_GetByID_ARG02);
            this.tabReports_GetReport.Controls.Add(this.txtReports_GetByID_ARG01);
            this.tabReports_GetReport.Controls.Add(this.lblReports_GetByID_ARG01);
            this.tabReports_GetReport.Controls.Add(this.lblReports_GetByID_Result);
            this.tabReports_GetReport.Controls.Add(this.txtReports_GetByID_ReportID);
            this.tabReports_GetReport.Controls.Add(this.txtReports_GetByID_Result);
            this.tabReports_GetReport.Controls.Add(this.lblReports_GetByID_ReportID);
            this.tabReports_GetReport.Controls.Add(this.btnReports_GetByID_SendRequest);
            this.tabReports_GetReport.Location = new System.Drawing.Point(4, 22);
            this.tabReports_GetReport.Name = "tabReports_GetReport";
            this.tabReports_GetReport.Padding = new System.Windows.Forms.Padding(3);
            this.tabReports_GetReport.Size = new System.Drawing.Size(850, 557);
            this.tabReports_GetReport.TabIndex = 2;
            this.tabReports_GetReport.Text = "Get report";
            // 
            // tcReports_GetReportByID_Result
            // 
            this.tcReports_GetReportByID_Result.Location = new System.Drawing.Point(7, 189);
            this.tcReports_GetReportByID_Result.Name = "tcReports_GetReportByID_Result";
            this.tcReports_GetReportByID_Result.SelectedIndex = 0;
            this.tcReports_GetReportByID_Result.Size = new System.Drawing.Size(701, 171);
            this.tcReports_GetReportByID_Result.TabIndex = 50;
            // 
            // txtReports_GetByID_ARG05
            // 
            this.txtReports_GetByID_ARG05.Location = new System.Drawing.Point(95, 145);
            this.txtReports_GetByID_ARG05.Name = "txtReports_GetByID_ARG05";
            this.txtReports_GetByID_ARG05.Size = new System.Drawing.Size(194, 20);
            this.txtReports_GetByID_ARG05.TabIndex = 49;
            // 
            // lblReports_GetByID_ARG05
            // 
            this.lblReports_GetByID_ARG05.AutoSize = true;
            this.lblReports_GetByID_ARG05.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReports_GetByID_ARG05.Location = new System.Drawing.Point(6, 148);
            this.lblReports_GetByID_ARG05.Name = "lblReports_GetByID_ARG05";
            this.lblReports_GetByID_ARG05.Size = new System.Drawing.Size(67, 13);
            this.lblReports_GetByID_ARG05.TabIndex = 48;
            this.lblReports_GetByID_ARG05.Text = "Argument 05";
            // 
            // txtReports_GetByID_ARG04
            // 
            this.txtReports_GetByID_ARG04.Location = new System.Drawing.Point(95, 119);
            this.txtReports_GetByID_ARG04.Name = "txtReports_GetByID_ARG04";
            this.txtReports_GetByID_ARG04.Size = new System.Drawing.Size(194, 20);
            this.txtReports_GetByID_ARG04.TabIndex = 47;
            // 
            // lblReports_GetByID_ARG04
            // 
            this.lblReports_GetByID_ARG04.AutoSize = true;
            this.lblReports_GetByID_ARG04.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReports_GetByID_ARG04.Location = new System.Drawing.Point(6, 122);
            this.lblReports_GetByID_ARG04.Name = "lblReports_GetByID_ARG04";
            this.lblReports_GetByID_ARG04.Size = new System.Drawing.Size(67, 13);
            this.lblReports_GetByID_ARG04.TabIndex = 46;
            this.lblReports_GetByID_ARG04.Text = "Argument 04";
            // 
            // txtReports_GetByID_ARG03
            // 
            this.txtReports_GetByID_ARG03.Location = new System.Drawing.Point(95, 93);
            this.txtReports_GetByID_ARG03.Name = "txtReports_GetByID_ARG03";
            this.txtReports_GetByID_ARG03.Size = new System.Drawing.Size(194, 20);
            this.txtReports_GetByID_ARG03.TabIndex = 45;
            // 
            // lblReports_GetByID_ARG03
            // 
            this.lblReports_GetByID_ARG03.AutoSize = true;
            this.lblReports_GetByID_ARG03.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReports_GetByID_ARG03.Location = new System.Drawing.Point(6, 96);
            this.lblReports_GetByID_ARG03.Name = "lblReports_GetByID_ARG03";
            this.lblReports_GetByID_ARG03.Size = new System.Drawing.Size(67, 13);
            this.lblReports_GetByID_ARG03.TabIndex = 44;
            this.lblReports_GetByID_ARG03.Text = "Argument 03";
            // 
            // txtReports_GetByID_ARG02
            // 
            this.txtReports_GetByID_ARG02.Location = new System.Drawing.Point(95, 67);
            this.txtReports_GetByID_ARG02.Name = "txtReports_GetByID_ARG02";
            this.txtReports_GetByID_ARG02.Size = new System.Drawing.Size(194, 20);
            this.txtReports_GetByID_ARG02.TabIndex = 43;
            this.txtReports_GetByID_ARG02.Text = "master";
            // 
            // lblReports_GetByID_ARG02
            // 
            this.lblReports_GetByID_ARG02.AutoSize = true;
            this.lblReports_GetByID_ARG02.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReports_GetByID_ARG02.Location = new System.Drawing.Point(6, 70);
            this.lblReports_GetByID_ARG02.Name = "lblReports_GetByID_ARG02";
            this.lblReports_GetByID_ARG02.Size = new System.Drawing.Size(67, 13);
            this.lblReports_GetByID_ARG02.TabIndex = 42;
            this.lblReports_GetByID_ARG02.Text = "Argument 02";
            // 
            // txtReports_GetByID_ARG01
            // 
            this.txtReports_GetByID_ARG01.Location = new System.Drawing.Point(95, 41);
            this.txtReports_GetByID_ARG01.Name = "txtReports_GetByID_ARG01";
            this.txtReports_GetByID_ARG01.Size = new System.Drawing.Size(194, 20);
            this.txtReports_GetByID_ARG01.TabIndex = 41;
            this.txtReports_GetByID_ARG01.Text = "master";
            // 
            // lblReports_GetByID_ARG01
            // 
            this.lblReports_GetByID_ARG01.AutoSize = true;
            this.lblReports_GetByID_ARG01.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReports_GetByID_ARG01.Location = new System.Drawing.Point(6, 44);
            this.lblReports_GetByID_ARG01.Name = "lblReports_GetByID_ARG01";
            this.lblReports_GetByID_ARG01.Size = new System.Drawing.Size(67, 13);
            this.lblReports_GetByID_ARG01.TabIndex = 40;
            this.lblReports_GetByID_ARG01.Text = "Argument 01";
            // 
            // lblReports_GetByID_Result
            // 
            this.lblReports_GetByID_Result.AccessibleRole = System.Windows.Forms.AccessibleRole.ButtonMenu;
            this.lblReports_GetByID_Result.AutoSize = true;
            this.lblReports_GetByID_Result.Location = new System.Drawing.Point(6, 173);
            this.lblReports_GetByID_Result.Name = "lblReports_GetByID_Result";
            this.lblReports_GetByID_Result.Size = new System.Drawing.Size(37, 13);
            this.lblReports_GetByID_Result.TabIndex = 38;
            this.lblReports_GetByID_Result.Text = "Result";
            // 
            // txtReports_GetByID_ReportID
            // 
            this.txtReports_GetByID_ReportID.Location = new System.Drawing.Point(95, 15);
            this.txtReports_GetByID_ReportID.Name = "txtReports_GetByID_ReportID";
            this.txtReports_GetByID_ReportID.Size = new System.Drawing.Size(194, 20);
            this.txtReports_GetByID_ReportID.TabIndex = 37;
            this.txtReports_GetByID_ReportID.Text = "1";
            // 
            // txtReports_GetByID_Result
            // 
            this.txtReports_GetByID_Result.Location = new System.Drawing.Point(6, 366);
            this.txtReports_GetByID_Result.Multiline = true;
            this.txtReports_GetByID_Result.Name = "txtReports_GetByID_Result";
            this.txtReports_GetByID_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtReports_GetByID_Result.Size = new System.Drawing.Size(702, 177);
            this.txtReports_GetByID_Result.TabIndex = 33;
            // 
            // lblReports_GetByID_ReportID
            // 
            this.lblReports_GetByID_ReportID.AutoSize = true;
            this.lblReports_GetByID_ReportID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReports_GetByID_ReportID.Location = new System.Drawing.Point(6, 18);
            this.lblReports_GetByID_ReportID.Name = "lblReports_GetByID_ReportID";
            this.lblReports_GetByID_ReportID.Size = new System.Drawing.Size(62, 13);
            this.lblReports_GetByID_ReportID.TabIndex = 36;
            this.lblReports_GetByID_ReportID.Text = "Report ID";
            // 
            // btnReports_GetByID_SendRequest
            // 
            this.btnReports_GetByID_SendRequest.Location = new System.Drawing.Point(345, 13);
            this.btnReports_GetByID_SendRequest.Name = "btnReports_GetByID_SendRequest";
            this.btnReports_GetByID_SendRequest.Size = new System.Drawing.Size(113, 23);
            this.btnReports_GetByID_SendRequest.TabIndex = 35;
            this.btnReports_GetByID_SendRequest.Text = "Run report";
            this.btnReports_GetByID_SendRequest.UseVisualStyleBackColor = true;
            this.btnReports_GetByID_SendRequest.Click += new System.EventHandler(this.btnReports_GetByID_SendRequest_Click);
            // 
            // tabChecks
            // 
            this.tabChecks.BackColor = System.Drawing.SystemColors.Control;
            this.tabChecks.Controls.Add(this.tcChecks);
            this.tabChecks.Location = new System.Drawing.Point(4, 22);
            this.tabChecks.Name = "tabChecks";
            this.tabChecks.Size = new System.Drawing.Size(1008, 592);
            this.tabChecks.TabIndex = 7;
            this.tabChecks.Text = "Checks";
            // 
            // tcChecks
            // 
            this.tcChecks.Controls.Add(this.tabCheckListAll);
            this.tcChecks.Controls.Add(this.tabCheckListAllowed);
            this.tcChecks.Controls.Add(this.tabGetIsAllowed);
            this.tcChecks.Controls.Add(this.tabSetIsAllowed);
            this.tcChecks.Location = new System.Drawing.Point(8, 6);
            this.tcChecks.Name = "tcChecks";
            this.tcChecks.SelectedIndex = 0;
            this.tcChecks.Size = new System.Drawing.Size(858, 583);
            this.tcChecks.TabIndex = 2;
            // 
            // tabCheckListAll
            // 
            this.tabCheckListAll.BackColor = System.Drawing.SystemColors.Control;
            this.tabCheckListAll.Controls.Add(this.dgvChecks_ListAll_Result);
            this.tabCheckListAll.Controls.Add(this.lblChecks_ListAll_Result);
            this.tabCheckListAll.Controls.Add(this.txtChecks_ListAll_Result);
            this.tabCheckListAll.Controls.Add(this.btnChecks_ListAll_SendRequest);
            this.tabCheckListAll.Location = new System.Drawing.Point(4, 22);
            this.tabCheckListAll.Name = "tabCheckListAll";
            this.tabCheckListAll.Size = new System.Drawing.Size(850, 557);
            this.tabCheckListAll.TabIndex = 4;
            this.tabCheckListAll.Text = "List all";
            // 
            // dgvChecks_ListAll_Result
            // 
            this.dgvChecks_ListAll_Result.AllowUserToAddRows = false;
            this.dgvChecks_ListAll_Result.AllowUserToDeleteRows = false;
            this.dgvChecks_ListAll_Result.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChecks_ListAll_Result.Location = new System.Drawing.Point(8, 68);
            this.dgvChecks_ListAll_Result.Name = "dgvChecks_ListAll_Result";
            this.dgvChecks_ListAll_Result.ReadOnly = true;
            this.dgvChecks_ListAll_Result.Size = new System.Drawing.Size(702, 150);
            this.dgvChecks_ListAll_Result.TabIndex = 58;
            // 
            // lblChecks_ListAll_Result
            // 
            this.lblChecks_ListAll_Result.AutoSize = true;
            this.lblChecks_ListAll_Result.Location = new System.Drawing.Point(5, 52);
            this.lblChecks_ListAll_Result.Name = "lblChecks_ListAll_Result";
            this.lblChecks_ListAll_Result.Size = new System.Drawing.Size(37, 13);
            this.lblChecks_ListAll_Result.TabIndex = 57;
            this.lblChecks_ListAll_Result.Text = "Result";
            // 
            // txtChecks_ListAll_Result
            // 
            this.txtChecks_ListAll_Result.Location = new System.Drawing.Point(8, 224);
            this.txtChecks_ListAll_Result.Multiline = true;
            this.txtChecks_ListAll_Result.Name = "txtChecks_ListAll_Result";
            this.txtChecks_ListAll_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtChecks_ListAll_Result.Size = new System.Drawing.Size(702, 177);
            this.txtChecks_ListAll_Result.TabIndex = 56;
            // 
            // btnChecks_ListAll_SendRequest
            // 
            this.btnChecks_ListAll_SendRequest.Location = new System.Drawing.Point(8, 19);
            this.btnChecks_ListAll_SendRequest.Name = "btnChecks_ListAll_SendRequest";
            this.btnChecks_ListAll_SendRequest.Size = new System.Drawing.Size(113, 23);
            this.btnChecks_ListAll_SendRequest.TabIndex = 55;
            this.btnChecks_ListAll_SendRequest.Text = "Get list";
            this.btnChecks_ListAll_SendRequest.UseVisualStyleBackColor = true;
            this.btnChecks_ListAll_SendRequest.Click += new System.EventHandler(this.btnChecks_ListAll_SendRequest_Click);
            // 
            // tabCheckListAllowed
            // 
            this.tabCheckListAllowed.BackColor = System.Drawing.SystemColors.Control;
            this.tabCheckListAllowed.Controls.Add(this.cboChecks_ListAllowed_CheckType);
            this.tabCheckListAllowed.Controls.Add(this.lblChecks_ListAllowed_CheckType);
            this.tabCheckListAllowed.Controls.Add(this.dgvChecks_ListAllowed_Result);
            this.tabCheckListAllowed.Controls.Add(this.lblChecks_ListAllowed_Result);
            this.tabCheckListAllowed.Controls.Add(this.txtChecks_ListAllowed_Result);
            this.tabCheckListAllowed.Controls.Add(this.btnChecks_ListAllowed_SendRequest);
            this.tabCheckListAllowed.Location = new System.Drawing.Point(4, 22);
            this.tabCheckListAllowed.Name = "tabCheckListAllowed";
            this.tabCheckListAllowed.Size = new System.Drawing.Size(850, 557);
            this.tabCheckListAllowed.TabIndex = 5;
            this.tabCheckListAllowed.Text = "List allowed";
            // 
            // cboChecks_ListAllowed_CheckType
            // 
            this.cboChecks_ListAllowed_CheckType.FormattingEnabled = true;
            this.cboChecks_ListAllowed_CheckType.Location = new System.Drawing.Point(101, 21);
            this.cboChecks_ListAllowed_CheckType.Name = "cboChecks_ListAllowed_CheckType";
            this.cboChecks_ListAllowed_CheckType.Size = new System.Drawing.Size(194, 21);
            this.cboChecks_ListAllowed_CheckType.TabIndex = 54;
            // 
            // lblChecks_ListAllowed_CheckType
            // 
            this.lblChecks_ListAllowed_CheckType.AutoSize = true;
            this.lblChecks_ListAllowed_CheckType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChecks_ListAllowed_CheckType.Location = new System.Drawing.Point(12, 24);
            this.lblChecks_ListAllowed_CheckType.Name = "lblChecks_ListAllowed_CheckType";
            this.lblChecks_ListAllowed_CheckType.Size = new System.Drawing.Size(79, 13);
            this.lblChecks_ListAllowed_CheckType.TabIndex = 53;
            this.lblChecks_ListAllowed_CheckType.Text = "Allowed type";
            // 
            // dgvChecks_ListAllowed_Result
            // 
            this.dgvChecks_ListAllowed_Result.AllowUserToAddRows = false;
            this.dgvChecks_ListAllowed_Result.AllowUserToDeleteRows = false;
            this.dgvChecks_ListAllowed_Result.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChecks_ListAllowed_Result.Location = new System.Drawing.Point(8, 68);
            this.dgvChecks_ListAllowed_Result.Name = "dgvChecks_ListAllowed_Result";
            this.dgvChecks_ListAllowed_Result.ReadOnly = true;
            this.dgvChecks_ListAllowed_Result.Size = new System.Drawing.Size(702, 150);
            this.dgvChecks_ListAllowed_Result.TabIndex = 21;
            // 
            // lblChecks_ListAllowed_Result
            // 
            this.lblChecks_ListAllowed_Result.AutoSize = true;
            this.lblChecks_ListAllowed_Result.Location = new System.Drawing.Point(5, 52);
            this.lblChecks_ListAllowed_Result.Name = "lblChecks_ListAllowed_Result";
            this.lblChecks_ListAllowed_Result.Size = new System.Drawing.Size(37, 13);
            this.lblChecks_ListAllowed_Result.TabIndex = 20;
            this.lblChecks_ListAllowed_Result.Text = "Result";
            // 
            // txtChecks_ListAllowed_Result
            // 
            this.txtChecks_ListAllowed_Result.Location = new System.Drawing.Point(8, 224);
            this.txtChecks_ListAllowed_Result.Multiline = true;
            this.txtChecks_ListAllowed_Result.Name = "txtChecks_ListAllowed_Result";
            this.txtChecks_ListAllowed_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtChecks_ListAllowed_Result.Size = new System.Drawing.Size(702, 177);
            this.txtChecks_ListAllowed_Result.TabIndex = 19;
            // 
            // btnChecks_ListAllowed_SendRequest
            // 
            this.btnChecks_ListAllowed_SendRequest.Location = new System.Drawing.Point(342, 19);
            this.btnChecks_ListAllowed_SendRequest.Name = "btnChecks_ListAllowed_SendRequest";
            this.btnChecks_ListAllowed_SendRequest.Size = new System.Drawing.Size(113, 23);
            this.btnChecks_ListAllowed_SendRequest.TabIndex = 18;
            this.btnChecks_ListAllowed_SendRequest.Text = "Get list";
            this.btnChecks_ListAllowed_SendRequest.UseVisualStyleBackColor = true;
            this.btnChecks_ListAllowed_SendRequest.Click += new System.EventHandler(this.btnChecks_ListAllowed_SendRequest_Click);
            // 
            // tabGetIsAllowed
            // 
            this.tabGetIsAllowed.Controls.Add(this.cboChecks_GetIsAllowed_CheckType);
            this.tabGetIsAllowed.Controls.Add(this.lblChecks_GetIsAllowed_CheckType);
            this.tabGetIsAllowed.Controls.Add(this.txtChecks_GetIsAllowed_Name);
            this.tabGetIsAllowed.Controls.Add(this.lblChecks_GetIsAllowed_Name);
            this.tabGetIsAllowed.Controls.Add(this.btnChecks_GetIsAllowed_SendRequest);
            this.tabGetIsAllowed.Controls.Add(this.lblChecks_GetIsAllowed_Result);
            this.tabGetIsAllowed.Controls.Add(this.txtChecks_GetIsAllowed_Result);
            this.tabGetIsAllowed.Location = new System.Drawing.Point(4, 22);
            this.tabGetIsAllowed.Name = "tabGetIsAllowed";
            this.tabGetIsAllowed.Size = new System.Drawing.Size(850, 557);
            this.tabGetIsAllowed.TabIndex = 3;
            this.tabGetIsAllowed.Text = "Get IsAllowed";
            // 
            // cboChecks_GetIsAllowed_CheckType
            // 
            this.cboChecks_GetIsAllowed_CheckType.FormattingEnabled = true;
            this.cboChecks_GetIsAllowed_CheckType.Items.AddRange(new object[] {
            "Submit config request"});
            this.cboChecks_GetIsAllowed_CheckType.Location = new System.Drawing.Point(95, 41);
            this.cboChecks_GetIsAllowed_CheckType.Name = "cboChecks_GetIsAllowed_CheckType";
            this.cboChecks_GetIsAllowed_CheckType.Size = new System.Drawing.Size(194, 21);
            this.cboChecks_GetIsAllowed_CheckType.TabIndex = 56;
            // 
            // lblChecks_GetIsAllowed_CheckType
            // 
            this.lblChecks_GetIsAllowed_CheckType.AutoSize = true;
            this.lblChecks_GetIsAllowed_CheckType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChecks_GetIsAllowed_CheckType.Location = new System.Drawing.Point(6, 44);
            this.lblChecks_GetIsAllowed_CheckType.Name = "lblChecks_GetIsAllowed_CheckType";
            this.lblChecks_GetIsAllowed_CheckType.Size = new System.Drawing.Size(79, 13);
            this.lblChecks_GetIsAllowed_CheckType.TabIndex = 55;
            this.lblChecks_GetIsAllowed_CheckType.Text = "Allowed type";
            // 
            // txtChecks_GetIsAllowed_Name
            // 
            this.txtChecks_GetIsAllowed_Name.Location = new System.Drawing.Point(95, 15);
            this.txtChecks_GetIsAllowed_Name.Name = "txtChecks_GetIsAllowed_Name";
            this.txtChecks_GetIsAllowed_Name.Size = new System.Drawing.Size(194, 20);
            this.txtChecks_GetIsAllowed_Name.TabIndex = 54;
            this.txtChecks_GetIsAllowed_Name.Text = "KC Nederland";
            // 
            // lblChecks_GetIsAllowed_Name
            // 
            this.lblChecks_GetIsAllowed_Name.AutoSize = true;
            this.lblChecks_GetIsAllowed_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChecks_GetIsAllowed_Name.Location = new System.Drawing.Point(6, 18);
            this.lblChecks_GetIsAllowed_Name.Name = "lblChecks_GetIsAllowed_Name";
            this.lblChecks_GetIsAllowed_Name.Size = new System.Drawing.Size(39, 13);
            this.lblChecks_GetIsAllowed_Name.TabIndex = 53;
            this.lblChecks_GetIsAllowed_Name.Text = "Name";
            // 
            // btnChecks_GetIsAllowed_SendRequest
            // 
            this.btnChecks_GetIsAllowed_SendRequest.Location = new System.Drawing.Point(345, 13);
            this.btnChecks_GetIsAllowed_SendRequest.Name = "btnChecks_GetIsAllowed_SendRequest";
            this.btnChecks_GetIsAllowed_SendRequest.Size = new System.Drawing.Size(113, 23);
            this.btnChecks_GetIsAllowed_SendRequest.TabIndex = 52;
            this.btnChecks_GetIsAllowed_SendRequest.Text = "Get value";
            this.btnChecks_GetIsAllowed_SendRequest.UseVisualStyleBackColor = true;
            this.btnChecks_GetIsAllowed_SendRequest.Click += new System.EventHandler(this.btnChecks_GetIsAllowed_SendRequest_Click);
            // 
            // lblChecks_GetIsAllowed_Result
            // 
            this.lblChecks_GetIsAllowed_Result.AutoSize = true;
            this.lblChecks_GetIsAllowed_Result.Location = new System.Drawing.Point(6, 151);
            this.lblChecks_GetIsAllowed_Result.Name = "lblChecks_GetIsAllowed_Result";
            this.lblChecks_GetIsAllowed_Result.Size = new System.Drawing.Size(37, 13);
            this.lblChecks_GetIsAllowed_Result.TabIndex = 16;
            this.lblChecks_GetIsAllowed_Result.Text = "Result";
            // 
            // txtChecks_GetIsAllowed_Result
            // 
            this.txtChecks_GetIsAllowed_Result.Location = new System.Drawing.Point(9, 167);
            this.txtChecks_GetIsAllowed_Result.Multiline = true;
            this.txtChecks_GetIsAllowed_Result.Name = "txtChecks_GetIsAllowed_Result";
            this.txtChecks_GetIsAllowed_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtChecks_GetIsAllowed_Result.Size = new System.Drawing.Size(702, 177);
            this.txtChecks_GetIsAllowed_Result.TabIndex = 15;
            // 
            // tabSetIsAllowed
            // 
            this.tabSetIsAllowed.Controls.Add(this.chkChecks_SetIsAllowed_Allowed);
            this.tabSetIsAllowed.Controls.Add(this.cboChecks_SetIsAllowed_CheckType);
            this.tabSetIsAllowed.Controls.Add(this.lblChecks_SetIsAllowed_Allowed);
            this.tabSetIsAllowed.Controls.Add(this.lblChecks_SetIsAllowed_CheckType);
            this.tabSetIsAllowed.Controls.Add(this.lblChecks_SetIsAllowed_Result);
            this.tabSetIsAllowed.Controls.Add(this.txtChecks_SetIsAllowed_Name);
            this.tabSetIsAllowed.Controls.Add(this.txtChecks_SetIsAllowed_Result);
            this.tabSetIsAllowed.Controls.Add(this.lblChecks_SetIsAllowed_Name);
            this.tabSetIsAllowed.Controls.Add(this.btnChecks_SetIsAllowed_SendRequest);
            this.tabSetIsAllowed.Location = new System.Drawing.Point(4, 22);
            this.tabSetIsAllowed.Name = "tabSetIsAllowed";
            this.tabSetIsAllowed.Padding = new System.Windows.Forms.Padding(3);
            this.tabSetIsAllowed.Size = new System.Drawing.Size(850, 557);
            this.tabSetIsAllowed.TabIndex = 2;
            this.tabSetIsAllowed.Text = "Set IsAllowed";
            // 
            // chkChecks_SetIsAllowed_Allowed
            // 
            this.chkChecks_SetIsAllowed_Allowed.AutoSize = true;
            this.chkChecks_SetIsAllowed_Allowed.Location = new System.Drawing.Point(95, 70);
            this.chkChecks_SetIsAllowed_Allowed.Name = "chkChecks_SetIsAllowed_Allowed";
            this.chkChecks_SetIsAllowed_Allowed.Size = new System.Drawing.Size(15, 14);
            this.chkChecks_SetIsAllowed_Allowed.TabIndex = 52;
            this.chkChecks_SetIsAllowed_Allowed.UseVisualStyleBackColor = true;
            // 
            // cboChecks_SetIsAllowed_CheckType
            // 
            this.cboChecks_SetIsAllowed_CheckType.FormattingEnabled = true;
            this.cboChecks_SetIsAllowed_CheckType.Items.AddRange(new object[] {
            "Submit config request"});
            this.cboChecks_SetIsAllowed_CheckType.Location = new System.Drawing.Point(95, 41);
            this.cboChecks_SetIsAllowed_CheckType.Name = "cboChecks_SetIsAllowed_CheckType";
            this.cboChecks_SetIsAllowed_CheckType.Size = new System.Drawing.Size(194, 21);
            this.cboChecks_SetIsAllowed_CheckType.TabIndex = 51;
            // 
            // lblChecks_SetIsAllowed_Allowed
            // 
            this.lblChecks_SetIsAllowed_Allowed.AutoSize = true;
            this.lblChecks_SetIsAllowed_Allowed.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChecks_SetIsAllowed_Allowed.Location = new System.Drawing.Point(6, 70);
            this.lblChecks_SetIsAllowed_Allowed.Name = "lblChecks_SetIsAllowed_Allowed";
            this.lblChecks_SetIsAllowed_Allowed.Size = new System.Drawing.Size(58, 13);
            this.lblChecks_SetIsAllowed_Allowed.TabIndex = 42;
            this.lblChecks_SetIsAllowed_Allowed.Text = "Allowed?";
            // 
            // lblChecks_SetIsAllowed_CheckType
            // 
            this.lblChecks_SetIsAllowed_CheckType.AutoSize = true;
            this.lblChecks_SetIsAllowed_CheckType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChecks_SetIsAllowed_CheckType.Location = new System.Drawing.Point(6, 44);
            this.lblChecks_SetIsAllowed_CheckType.Name = "lblChecks_SetIsAllowed_CheckType";
            this.lblChecks_SetIsAllowed_CheckType.Size = new System.Drawing.Size(79, 13);
            this.lblChecks_SetIsAllowed_CheckType.TabIndex = 40;
            this.lblChecks_SetIsAllowed_CheckType.Text = "Allowed type";
            // 
            // lblChecks_SetIsAllowed_Result
            // 
            this.lblChecks_SetIsAllowed_Result.AccessibleRole = System.Windows.Forms.AccessibleRole.ButtonMenu;
            this.lblChecks_SetIsAllowed_Result.AutoSize = true;
            this.lblChecks_SetIsAllowed_Result.Location = new System.Drawing.Point(6, 151);
            this.lblChecks_SetIsAllowed_Result.Name = "lblChecks_SetIsAllowed_Result";
            this.lblChecks_SetIsAllowed_Result.Size = new System.Drawing.Size(37, 13);
            this.lblChecks_SetIsAllowed_Result.TabIndex = 38;
            this.lblChecks_SetIsAllowed_Result.Text = "Result";
            // 
            // txtChecks_SetIsAllowed_Name
            // 
            this.txtChecks_SetIsAllowed_Name.Location = new System.Drawing.Point(95, 15);
            this.txtChecks_SetIsAllowed_Name.Name = "txtChecks_SetIsAllowed_Name";
            this.txtChecks_SetIsAllowed_Name.Size = new System.Drawing.Size(194, 20);
            this.txtChecks_SetIsAllowed_Name.TabIndex = 37;
            this.txtChecks_SetIsAllowed_Name.Text = "KC Nederland";
            // 
            // txtChecks_SetIsAllowed_Result
            // 
            this.txtChecks_SetIsAllowed_Result.Location = new System.Drawing.Point(7, 167);
            this.txtChecks_SetIsAllowed_Result.Multiline = true;
            this.txtChecks_SetIsAllowed_Result.Name = "txtChecks_SetIsAllowed_Result";
            this.txtChecks_SetIsAllowed_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtChecks_SetIsAllowed_Result.Size = new System.Drawing.Size(702, 177);
            this.txtChecks_SetIsAllowed_Result.TabIndex = 33;
            // 
            // lblChecks_SetIsAllowed_Name
            // 
            this.lblChecks_SetIsAllowed_Name.AutoSize = true;
            this.lblChecks_SetIsAllowed_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChecks_SetIsAllowed_Name.Location = new System.Drawing.Point(6, 18);
            this.lblChecks_SetIsAllowed_Name.Name = "lblChecks_SetIsAllowed_Name";
            this.lblChecks_SetIsAllowed_Name.Size = new System.Drawing.Size(39, 13);
            this.lblChecks_SetIsAllowed_Name.TabIndex = 36;
            this.lblChecks_SetIsAllowed_Name.Text = "Name";
            // 
            // btnChecks_SetIsAllowed_SendRequest
            // 
            this.btnChecks_SetIsAllowed_SendRequest.Location = new System.Drawing.Point(345, 13);
            this.btnChecks_SetIsAllowed_SendRequest.Name = "btnChecks_SetIsAllowed_SendRequest";
            this.btnChecks_SetIsAllowed_SendRequest.Size = new System.Drawing.Size(113, 23);
            this.btnChecks_SetIsAllowed_SendRequest.TabIndex = 35;
            this.btnChecks_SetIsAllowed_SendRequest.Text = "Update";
            this.btnChecks_SetIsAllowed_SendRequest.UseVisualStyleBackColor = true;
            this.btnChecks_SetIsAllowed_SendRequest.Click += new System.EventHandler(this.btnChecks_SetIsAllowed_SendRequest_Click);
            // 
            // tabAITasks
            // 
            this.tabAITasks.Controls.Add(this.tabControl5);
            this.tabAITasks.Location = new System.Drawing.Point(4, 22);
            this.tabAITasks.Name = "tabAITasks";
            this.tabAITasks.Size = new System.Drawing.Size(1008, 592);
            this.tabAITasks.TabIndex = 8;
            this.tabAITasks.Text = "AI Tasks";
            this.tabAITasks.UseVisualStyleBackColor = true;
            // 
            // tabControl5
            // 
            this.tabControl5.Controls.Add(this.tabAIHelloWorld);
            this.tabControl5.Controls.Add(this.tabAIPdfRecognitionProcessPdf);
            this.tabControl5.Controls.Add(this.tabAIStatus);
            this.tabControl5.Controls.Add(this.tabAIData);
            this.tabControl5.Controls.Add(this.tabAICreditorRecognition);
            this.tabControl5.Controls.Add(this.tabAICreditorSave);
            this.tabControl5.Location = new System.Drawing.Point(7, 5);
            this.tabControl5.Name = "tabControl5";
            this.tabControl5.SelectedIndex = 0;
            this.tabControl5.Size = new System.Drawing.Size(994, 583);
            this.tabControl5.TabIndex = 1;
            // 
            // tabAIHelloWorld
            // 
            this.tabAIHelloWorld.Controls.Add(this.txtAITask_HelloWorld_Result);
            this.tabAIHelloWorld.Controls.Add(this.lblAITask_HelloWorld_Result);
            this.tabAIHelloWorld.Controls.Add(this.btnAITask_HelloWorld_SendRequest);
            this.tabAIHelloWorld.Location = new System.Drawing.Point(4, 22);
            this.tabAIHelloWorld.Name = "tabAIHelloWorld";
            this.tabAIHelloWorld.Size = new System.Drawing.Size(986, 557);
            this.tabAIHelloWorld.TabIndex = 58;
            this.tabAIHelloWorld.Text = "Hello World";
            this.tabAIHelloWorld.UseVisualStyleBackColor = true;
            // 
            // txtAITask_HelloWorld_Result
            // 
            this.txtAITask_HelloWorld_Result.Location = new System.Drawing.Point(14, 191);
            this.txtAITask_HelloWorld_Result.Multiline = true;
            this.txtAITask_HelloWorld_Result.Name = "txtAITask_HelloWorld_Result";
            this.txtAITask_HelloWorld_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtAITask_HelloWorld_Result.Size = new System.Drawing.Size(702, 177);
            this.txtAITask_HelloWorld_Result.TabIndex = 71;
            // 
            // lblAITask_HelloWorld_Result
            // 
            this.lblAITask_HelloWorld_Result.AutoSize = true;
            this.lblAITask_HelloWorld_Result.Location = new System.Drawing.Point(11, 175);
            this.lblAITask_HelloWorld_Result.Name = "lblAITask_HelloWorld_Result";
            this.lblAITask_HelloWorld_Result.Size = new System.Drawing.Size(37, 13);
            this.lblAITask_HelloWorld_Result.TabIndex = 72;
            this.lblAITask_HelloWorld_Result.Text = "Result";
            // 
            // btnAITask_HelloWorld_SendRequest
            // 
            this.btnAITask_HelloWorld_SendRequest.Location = new System.Drawing.Point(14, 15);
            this.btnAITask_HelloWorld_SendRequest.Name = "btnAITask_HelloWorld_SendRequest";
            this.btnAITask_HelloWorld_SendRequest.Size = new System.Drawing.Size(75, 23);
            this.btnAITask_HelloWorld_SendRequest.TabIndex = 70;
            this.btnAITask_HelloWorld_SendRequest.Text = "Say hello";
            this.btnAITask_HelloWorld_SendRequest.UseVisualStyleBackColor = true;
            this.btnAITask_HelloWorld_SendRequest.Click += new System.EventHandler(this.btnAITask_HelloWorld_SendRequest_Click);
            // 
            // tabAIPdfRecognitionProcessPdf
            // 
            this.tabAIPdfRecognitionProcessPdf.Controls.Add(this.txtAITask_TableRecognProcessPdf_Exclusions);
            this.tabAIPdfRecognitionProcessPdf.Controls.Add(this.lblAITask_TableRecognProcessPdf_Exclusions);
            this.tabAIPdfRecognitionProcessPdf.Controls.Add(this.txtAITask_TableRecognProcessPdf_Selections);
            this.tabAIPdfRecognitionProcessPdf.Controls.Add(this.lblAITask_TableRecognProcessPdf_Selections);
            this.tabAIPdfRecognitionProcessPdf.Controls.Add(this.chkAITask_TableRecognProcessPdf_Header);
            this.tabAIPdfRecognitionProcessPdf.Controls.Add(this.txtAITask_TableRecognProcessPdf_File);
            this.tabAIPdfRecognitionProcessPdf.Controls.Add(this.txtAITask_TableRecognProcessPdf_Result);
            this.tabAIPdfRecognitionProcessPdf.Controls.Add(this.btnAITask_TableRecognProcessPdf_File);
            this.tabAIPdfRecognitionProcessPdf.Controls.Add(this.lblAITask_TableRecognProcessPdf_File);
            this.tabAIPdfRecognitionProcessPdf.Controls.Add(this.lblAITask_TableRecognProcessPdf_Result);
            this.tabAIPdfRecognitionProcessPdf.Controls.Add(this.btnAITask_TableRecognProcessPdf_SendRequest);
            this.tabAIPdfRecognitionProcessPdf.Location = new System.Drawing.Point(4, 22);
            this.tabAIPdfRecognitionProcessPdf.Name = "tabAIPdfRecognitionProcessPdf";
            this.tabAIPdfRecognitionProcessPdf.Size = new System.Drawing.Size(986, 557);
            this.tabAIPdfRecognitionProcessPdf.TabIndex = 42;
            this.tabAIPdfRecognitionProcessPdf.Text = "Table Recognition - Process PDF";
            this.tabAIPdfRecognitionProcessPdf.UseVisualStyleBackColor = true;
            // 
            // txtAITask_TableRecognProcessPdf_Exclusions
            // 
            this.txtAITask_TableRecognProcessPdf_Exclusions.Location = new System.Drawing.Point(438, 30);
            this.txtAITask_TableRecognProcessPdf_Exclusions.Multiline = true;
            this.txtAITask_TableRecognProcessPdf_Exclusions.Name = "txtAITask_TableRecognProcessPdf_Exclusions";
            this.txtAITask_TableRecognProcessPdf_Exclusions.Size = new System.Drawing.Size(238, 177);
            this.txtAITask_TableRecognProcessPdf_Exclusions.TabIndex = 58;
            this.txtAITask_TableRecognProcessPdf_Exclusions.Text = "    [\r\n        [\r\n            0,\r\n            [\r\n                64,\r\n           " +
    "     338,\r\n                490,\r\n                288\r\n            ]\r\n        ]\r\n" +
    "    ]";
            // 
            // lblAITask_TableRecognProcessPdf_Exclusions
            // 
            this.lblAITask_TableRecognProcessPdf_Exclusions.AutoSize = true;
            this.lblAITask_TableRecognProcessPdf_Exclusions.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAITask_TableRecognProcessPdf_Exclusions.Location = new System.Drawing.Point(354, 33);
            this.lblAITask_TableRecognProcessPdf_Exclusions.Name = "lblAITask_TableRecognProcessPdf_Exclusions";
            this.lblAITask_TableRecognProcessPdf_Exclusions.Size = new System.Drawing.Size(57, 13);
            this.lblAITask_TableRecognProcessPdf_Exclusions.TabIndex = 57;
            this.lblAITask_TableRecognProcessPdf_Exclusions.Text = "Exclusions";
            // 
            // txtAITask_TableRecognProcessPdf_Selections
            // 
            this.txtAITask_TableRecognProcessPdf_Selections.Location = new System.Drawing.Point(95, 30);
            this.txtAITask_TableRecognProcessPdf_Selections.Multiline = true;
            this.txtAITask_TableRecognProcessPdf_Selections.Name = "txtAITask_TableRecognProcessPdf_Selections";
            this.txtAITask_TableRecognProcessPdf_Selections.Size = new System.Drawing.Size(238, 177);
            this.txtAITask_TableRecognProcessPdf_Selections.TabIndex = 56;
            this.txtAITask_TableRecognProcessPdf_Selections.Text = "    [\r\n        [\r\n            0,\r\n            [\r\n                157,\r\n          " +
    "      485,\r\n                363,\r\n                128\r\n            ]\r\n        ]\r" +
    "\n    ]";
            // 
            // lblAITask_TableRecognProcessPdf_Selections
            // 
            this.lblAITask_TableRecognProcessPdf_Selections.AutoSize = true;
            this.lblAITask_TableRecognProcessPdf_Selections.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAITask_TableRecognProcessPdf_Selections.Location = new System.Drawing.Point(6, 33);
            this.lblAITask_TableRecognProcessPdf_Selections.Name = "lblAITask_TableRecognProcessPdf_Selections";
            this.lblAITask_TableRecognProcessPdf_Selections.Size = new System.Drawing.Size(56, 13);
            this.lblAITask_TableRecognProcessPdf_Selections.TabIndex = 55;
            this.lblAITask_TableRecognProcessPdf_Selections.Text = "Selections";
            // 
            // chkAITask_TableRecognProcessPdf_Header
            // 
            this.chkAITask_TableRecognProcessPdf_Header.AutoSize = true;
            this.chkAITask_TableRecognProcessPdf_Header.Location = new System.Drawing.Point(728, 7);
            this.chkAITask_TableRecognProcessPdf_Header.Name = "chkAITask_TableRecognProcessPdf_Header";
            this.chkAITask_TableRecognProcessPdf_Header.Size = new System.Drawing.Size(61, 17);
            this.chkAITask_TableRecognProcessPdf_Header.TabIndex = 54;
            this.chkAITask_TableRecognProcessPdf_Header.Text = "Header";
            this.chkAITask_TableRecognProcessPdf_Header.UseVisualStyleBackColor = true;
            // 
            // txtAITask_TableRecognProcessPdf_File
            // 
            this.txtAITask_TableRecognProcessPdf_File.Location = new System.Drawing.Point(95, 4);
            this.txtAITask_TableRecognProcessPdf_File.Name = "txtAITask_TableRecognProcessPdf_File";
            this.txtAITask_TableRecognProcessPdf_File.Size = new System.Drawing.Size(581, 20);
            this.txtAITask_TableRecognProcessPdf_File.TabIndex = 37;
            // 
            // txtAITask_TableRecognProcessPdf_Result
            // 
            this.txtAITask_TableRecognProcessPdf_Result.Location = new System.Drawing.Point(6, 251);
            this.txtAITask_TableRecognProcessPdf_Result.Multiline = true;
            this.txtAITask_TableRecognProcessPdf_Result.Name = "txtAITask_TableRecognProcessPdf_Result";
            this.txtAITask_TableRecognProcessPdf_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtAITask_TableRecognProcessPdf_Result.Size = new System.Drawing.Size(702, 177);
            this.txtAITask_TableRecognProcessPdf_Result.TabIndex = 32;
            this.txtAITask_TableRecognProcessPdf_Result.TabStop = false;
            // 
            // btnAITask_TableRecognProcessPdf_File
            // 
            this.btnAITask_TableRecognProcessPdf_File.Location = new System.Drawing.Point(682, 3);
            this.btnAITask_TableRecognProcessPdf_File.Name = "btnAITask_TableRecognProcessPdf_File";
            this.btnAITask_TableRecognProcessPdf_File.Size = new System.Drawing.Size(26, 20);
            this.btnAITask_TableRecognProcessPdf_File.TabIndex = 38;
            this.btnAITask_TableRecognProcessPdf_File.Text = "...";
            this.btnAITask_TableRecognProcessPdf_File.UseVisualStyleBackColor = true;
            this.btnAITask_TableRecognProcessPdf_File.Click += new System.EventHandler(this.btnAITask_TableRecognProcessPdf_File_Click);
            // 
            // lblAITask_TableRecognProcessPdf_File
            // 
            this.lblAITask_TableRecognProcessPdf_File.AutoSize = true;
            this.lblAITask_TableRecognProcessPdf_File.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAITask_TableRecognProcessPdf_File.Location = new System.Drawing.Point(6, 7);
            this.lblAITask_TableRecognProcessPdf_File.Name = "lblAITask_TableRecognProcessPdf_File";
            this.lblAITask_TableRecognProcessPdf_File.Size = new System.Drawing.Size(23, 13);
            this.lblAITask_TableRecognProcessPdf_File.TabIndex = 36;
            this.lblAITask_TableRecognProcessPdf_File.Text = "File";
            // 
            // lblAITask_TableRecognProcessPdf_Result
            // 
            this.lblAITask_TableRecognProcessPdf_Result.AutoSize = true;
            this.lblAITask_TableRecognProcessPdf_Result.Location = new System.Drawing.Point(7, 235);
            this.lblAITask_TableRecognProcessPdf_Result.Name = "lblAITask_TableRecognProcessPdf_Result";
            this.lblAITask_TableRecognProcessPdf_Result.Size = new System.Drawing.Size(37, 13);
            this.lblAITask_TableRecognProcessPdf_Result.TabIndex = 33;
            this.lblAITask_TableRecognProcessPdf_Result.Text = "Result";
            // 
            // btnAITask_TableRecognProcessPdf_SendRequest
            // 
            this.btnAITask_TableRecognProcessPdf_SendRequest.Location = new System.Drawing.Point(728, 251);
            this.btnAITask_TableRecognProcessPdf_SendRequest.Name = "btnAITask_TableRecognProcessPdf_SendRequest";
            this.btnAITask_TableRecognProcessPdf_SendRequest.Size = new System.Drawing.Size(75, 23);
            this.btnAITask_TableRecognProcessPdf_SendRequest.TabIndex = 31;
            this.btnAITask_TableRecognProcessPdf_SendRequest.Text = "Process Pdf";
            this.btnAITask_TableRecognProcessPdf_SendRequest.UseVisualStyleBackColor = true;
            this.btnAITask_TableRecognProcessPdf_SendRequest.Click += new System.EventHandler(this.btnAITask_TableRecognProcessPdf_SendRequest_Click);
            // 
            // tabAIStatus
            // 
            this.tabAIStatus.Controls.Add(this.txtAITask_TableRecognStatus_Key);
            this.tabAIStatus.Controls.Add(this.txtAITask_TableRecognStatus_Result);
            this.tabAIStatus.Controls.Add(this.lblAITask_TableRecognStatus_Key);
            this.tabAIStatus.Controls.Add(this.lblAITask_TableRecognStatus_Result);
            this.tabAIStatus.Controls.Add(this.btnAITask_TableRecognStatus_SendRequest);
            this.tabAIStatus.Location = new System.Drawing.Point(4, 22);
            this.tabAIStatus.Name = "tabAIStatus";
            this.tabAIStatus.Size = new System.Drawing.Size(986, 557);
            this.tabAIStatus.TabIndex = 57;
            this.tabAIStatus.Text = "Table Recognition - Status";
            this.tabAIStatus.UseVisualStyleBackColor = true;
            // 
            // txtAITask_TableRecognStatus_Key
            // 
            this.txtAITask_TableRecognStatus_Key.Location = new System.Drawing.Point(95, 4);
            this.txtAITask_TableRecognStatus_Key.Name = "txtAITask_TableRecognStatus_Key";
            this.txtAITask_TableRecognStatus_Key.Size = new System.Drawing.Size(369, 20);
            this.txtAITask_TableRecognStatus_Key.TabIndex = 45;
            // 
            // txtAITask_TableRecognStatus_Result
            // 
            this.txtAITask_TableRecognStatus_Result.Location = new System.Drawing.Point(6, 206);
            this.txtAITask_TableRecognStatus_Result.Multiline = true;
            this.txtAITask_TableRecognStatus_Result.Name = "txtAITask_TableRecognStatus_Result";
            this.txtAITask_TableRecognStatus_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtAITask_TableRecognStatus_Result.Size = new System.Drawing.Size(702, 177);
            this.txtAITask_TableRecognStatus_Result.TabIndex = 42;
            this.txtAITask_TableRecognStatus_Result.TabStop = false;
            // 
            // lblAITask_TableRecognStatus_Key
            // 
            this.lblAITask_TableRecognStatus_Key.AutoSize = true;
            this.lblAITask_TableRecognStatus_Key.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAITask_TableRecognStatus_Key.Location = new System.Drawing.Point(6, 7);
            this.lblAITask_TableRecognStatus_Key.Name = "lblAITask_TableRecognStatus_Key";
            this.lblAITask_TableRecognStatus_Key.Size = new System.Drawing.Size(25, 13);
            this.lblAITask_TableRecognStatus_Key.TabIndex = 44;
            this.lblAITask_TableRecognStatus_Key.Text = "Key";
            // 
            // lblAITask_TableRecognStatus_Result
            // 
            this.lblAITask_TableRecognStatus_Result.AutoSize = true;
            this.lblAITask_TableRecognStatus_Result.Location = new System.Drawing.Point(7, 190);
            this.lblAITask_TableRecognStatus_Result.Name = "lblAITask_TableRecognStatus_Result";
            this.lblAITask_TableRecognStatus_Result.Size = new System.Drawing.Size(37, 13);
            this.lblAITask_TableRecognStatus_Result.TabIndex = 43;
            this.lblAITask_TableRecognStatus_Result.Text = "Result";
            // 
            // btnAITask_TableRecognStatus_SendRequest
            // 
            this.btnAITask_TableRecognStatus_SendRequest.Location = new System.Drawing.Point(633, 166);
            this.btnAITask_TableRecognStatus_SendRequest.Name = "btnAITask_TableRecognStatus_SendRequest";
            this.btnAITask_TableRecognStatus_SendRequest.Size = new System.Drawing.Size(75, 23);
            this.btnAITask_TableRecognStatus_SendRequest.TabIndex = 41;
            this.btnAITask_TableRecognStatus_SendRequest.Text = "Check key";
            this.btnAITask_TableRecognStatus_SendRequest.UseVisualStyleBackColor = true;
            this.btnAITask_TableRecognStatus_SendRequest.Click += new System.EventHandler(this.btnAITask_TableRecognStatus_SendRequest_Click);
            // 
            // tabAIData
            // 
            this.tabAIData.Controls.Add(this.txtAITask_TableRecognData_Key);
            this.tabAIData.Controls.Add(this.lblAITask_TableRecognData_Key);
            this.tabAIData.Controls.Add(this.btnAITask_TableRecognData_SendRequest);
            this.tabAIData.Controls.Add(this.txtAITask_TableRecognData_Result);
            this.tabAIData.Controls.Add(this.lblAITask_TableRecognData_Result);
            this.tabAIData.Location = new System.Drawing.Point(4, 22);
            this.tabAIData.Name = "tabAIData";
            this.tabAIData.Size = new System.Drawing.Size(986, 557);
            this.tabAIData.TabIndex = 47;
            this.tabAIData.Text = "Table Recognition - Data";
            this.tabAIData.UseVisualStyleBackColor = true;
            // 
            // txtAITask_TableRecognData_Key
            // 
            this.txtAITask_TableRecognData_Key.Location = new System.Drawing.Point(95, 4);
            this.txtAITask_TableRecognData_Key.Name = "txtAITask_TableRecognData_Key";
            this.txtAITask_TableRecognData_Key.Size = new System.Drawing.Size(369, 20);
            this.txtAITask_TableRecognData_Key.TabIndex = 48;
            // 
            // lblAITask_TableRecognData_Key
            // 
            this.lblAITask_TableRecognData_Key.AutoSize = true;
            this.lblAITask_TableRecognData_Key.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAITask_TableRecognData_Key.Location = new System.Drawing.Point(6, 7);
            this.lblAITask_TableRecognData_Key.Name = "lblAITask_TableRecognData_Key";
            this.lblAITask_TableRecognData_Key.Size = new System.Drawing.Size(25, 13);
            this.lblAITask_TableRecognData_Key.TabIndex = 47;
            this.lblAITask_TableRecognData_Key.Text = "Key";
            // 
            // btnAITask_TableRecognData_SendRequest
            // 
            this.btnAITask_TableRecognData_SendRequest.Location = new System.Drawing.Point(633, 166);
            this.btnAITask_TableRecognData_SendRequest.Name = "btnAITask_TableRecognData_SendRequest";
            this.btnAITask_TableRecognData_SendRequest.Size = new System.Drawing.Size(75, 23);
            this.btnAITask_TableRecognData_SendRequest.TabIndex = 46;
            this.btnAITask_TableRecognData_SendRequest.Text = "Get data";
            this.btnAITask_TableRecognData_SendRequest.UseVisualStyleBackColor = true;
            this.btnAITask_TableRecognData_SendRequest.Click += new System.EventHandler(this.btnAITask_TableRecognData_SendRequest_Click);
            // 
            // txtAITask_TableRecognData_Result
            // 
            this.txtAITask_TableRecognData_Result.Location = new System.Drawing.Point(6, 207);
            this.txtAITask_TableRecognData_Result.Multiline = true;
            this.txtAITask_TableRecognData_Result.Name = "txtAITask_TableRecognData_Result";
            this.txtAITask_TableRecognData_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtAITask_TableRecognData_Result.Size = new System.Drawing.Size(702, 177);
            this.txtAITask_TableRecognData_Result.TabIndex = 27;
            // 
            // lblAITask_TableRecognData_Result
            // 
            this.lblAITask_TableRecognData_Result.AutoSize = true;
            this.lblAITask_TableRecognData_Result.Location = new System.Drawing.Point(7, 191);
            this.lblAITask_TableRecognData_Result.Name = "lblAITask_TableRecognData_Result";
            this.lblAITask_TableRecognData_Result.Size = new System.Drawing.Size(37, 13);
            this.lblAITask_TableRecognData_Result.TabIndex = 28;
            this.lblAITask_TableRecognData_Result.Text = "Result";
            // 
            // tabAICreditorRecognition
            // 
            this.tabAICreditorRecognition.Controls.Add(this.button1);
            this.tabAICreditorRecognition.Controls.Add(this.btnAITask_CredRecognProcessPdfBytes_SendRequest);
            this.tabAICreditorRecognition.Controls.Add(this.btnAITask_CredRecognProcessPdf_SendRequest);
            this.tabAICreditorRecognition.Controls.Add(this.txtAITask_CredRecognProcessPdf_File);
            this.tabAICreditorRecognition.Controls.Add(this.btnAITask_CredRecognProcessPdf_File);
            this.tabAICreditorRecognition.Controls.Add(this.lblAITask_CredRecognProcessPdf_File);
            this.tabAICreditorRecognition.Controls.Add(this.txtAITask_CredRecognProcessPdf_Result);
            this.tabAICreditorRecognition.Controls.Add(this.lblAITask_CredRecognProcessPdf_Result);
            this.tabAICreditorRecognition.Location = new System.Drawing.Point(4, 22);
            this.tabAICreditorRecognition.Name = "tabAICreditorRecognition";
            this.tabAICreditorRecognition.Size = new System.Drawing.Size(986, 557);
            this.tabAICreditorRecognition.TabIndex = 56;
            this.tabAICreditorRecognition.Text = "Creditor Recognition - Process PDF";
            this.tabAICreditorRecognition.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(739, 275);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 44;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnAITask_CredRecognProcessPdfBytes_SendRequest
            // 
            this.btnAITask_CredRecognProcessPdfBytes_SendRequest.Location = new System.Drawing.Point(726, 236);
            this.btnAITask_CredRecognProcessPdfBytes_SendRequest.Name = "btnAITask_CredRecognProcessPdfBytes_SendRequest";
            this.btnAITask_CredRecognProcessPdfBytes_SendRequest.Size = new System.Drawing.Size(108, 23);
            this.btnAITask_CredRecognProcessPdfBytes_SendRequest.TabIndex = 43;
            this.btnAITask_CredRecognProcessPdfBytes_SendRequest.Text = "Process Pdf (bytes)";
            this.btnAITask_CredRecognProcessPdfBytes_SendRequest.UseVisualStyleBackColor = true;
            this.btnAITask_CredRecognProcessPdfBytes_SendRequest.Click += new System.EventHandler(this.btnAITask_CredRecognProcessPdfBytes_SendRequest_Click);
            // 
            // btnAITask_CredRecognProcessPdf_SendRequest
            // 
            this.btnAITask_CredRecognProcessPdf_SendRequest.Location = new System.Drawing.Point(726, 207);
            this.btnAITask_CredRecognProcessPdf_SendRequest.Name = "btnAITask_CredRecognProcessPdf_SendRequest";
            this.btnAITask_CredRecognProcessPdf_SendRequest.Size = new System.Drawing.Size(108, 23);
            this.btnAITask_CredRecognProcessPdf_SendRequest.TabIndex = 42;
            this.btnAITask_CredRecognProcessPdf_SendRequest.Text = "Process Pdf (file)";
            this.btnAITask_CredRecognProcessPdf_SendRequest.UseVisualStyleBackColor = true;
            this.btnAITask_CredRecognProcessPdf_SendRequest.Click += new System.EventHandler(this.btnAITask_CredRecognProcessPdf_SendRequest_Click);
            // 
            // txtAITask_CredRecognProcessPdf_File
            // 
            this.txtAITask_CredRecognProcessPdf_File.Location = new System.Drawing.Point(95, 4);
            this.txtAITask_CredRecognProcessPdf_File.Name = "txtAITask_CredRecognProcessPdf_File";
            this.txtAITask_CredRecognProcessPdf_File.Size = new System.Drawing.Size(581, 20);
            this.txtAITask_CredRecognProcessPdf_File.TabIndex = 40;
            this.txtAITask_CredRecognProcessPdf_File.Text = "C:\\Temp\\52984-original.pdf";
            // 
            // btnAITask_CredRecognProcessPdf_File
            // 
            this.btnAITask_CredRecognProcessPdf_File.Location = new System.Drawing.Point(682, 3);
            this.btnAITask_CredRecognProcessPdf_File.Name = "btnAITask_CredRecognProcessPdf_File";
            this.btnAITask_CredRecognProcessPdf_File.Size = new System.Drawing.Size(26, 20);
            this.btnAITask_CredRecognProcessPdf_File.TabIndex = 41;
            this.btnAITask_CredRecognProcessPdf_File.Text = "...";
            this.btnAITask_CredRecognProcessPdf_File.UseVisualStyleBackColor = true;
            this.btnAITask_CredRecognProcessPdf_File.Click += new System.EventHandler(this.btnAITask_CredRecognProcessPdf_File_Click);
            // 
            // lblAITask_CredRecognProcessPdf_File
            // 
            this.lblAITask_CredRecognProcessPdf_File.AutoSize = true;
            this.lblAITask_CredRecognProcessPdf_File.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAITask_CredRecognProcessPdf_File.Location = new System.Drawing.Point(6, 7);
            this.lblAITask_CredRecognProcessPdf_File.Name = "lblAITask_CredRecognProcessPdf_File";
            this.lblAITask_CredRecognProcessPdf_File.Size = new System.Drawing.Size(23, 13);
            this.lblAITask_CredRecognProcessPdf_File.TabIndex = 39;
            this.lblAITask_CredRecognProcessPdf_File.Text = "File";
            // 
            // txtAITask_CredRecognProcessPdf_Result
            // 
            this.txtAITask_CredRecognProcessPdf_Result.Location = new System.Drawing.Point(6, 207);
            this.txtAITask_CredRecognProcessPdf_Result.Multiline = true;
            this.txtAITask_CredRecognProcessPdf_Result.Name = "txtAITask_CredRecognProcessPdf_Result";
            this.txtAITask_CredRecognProcessPdf_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtAITask_CredRecognProcessPdf_Result.Size = new System.Drawing.Size(702, 177);
            this.txtAITask_CredRecognProcessPdf_Result.TabIndex = 33;
            // 
            // lblAITask_CredRecognProcessPdf_Result
            // 
            this.lblAITask_CredRecognProcessPdf_Result.AutoSize = true;
            this.lblAITask_CredRecognProcessPdf_Result.Location = new System.Drawing.Point(7, 191);
            this.lblAITask_CredRecognProcessPdf_Result.Name = "lblAITask_CredRecognProcessPdf_Result";
            this.lblAITask_CredRecognProcessPdf_Result.Size = new System.Drawing.Size(37, 13);
            this.lblAITask_CredRecognProcessPdf_Result.TabIndex = 34;
            this.lblAITask_CredRecognProcessPdf_Result.Text = "Result";
            // 
            // tabAICreditorSave
            // 
            this.tabAICreditorSave.Controls.Add(this.btnAITask_CredRecognSave_SendRequest);
            this.tabAICreditorSave.Controls.Add(this.txtAITask_CredRecognSave_CreditorName);
            this.tabAICreditorSave.Controls.Add(this.lblAITask_CredRecognSave_CreditorName);
            this.tabAICreditorSave.Controls.Add(this.txtAITask_CredRecognSave_Exclusions);
            this.tabAICreditorSave.Controls.Add(this.lblAITask_CredRecognSave_Exclusions);
            this.tabAICreditorSave.Controls.Add(this.txtAITask_CredRecognSave_Selections);
            this.tabAICreditorSave.Controls.Add(this.lblAITask_CredRecognSave_Selections);
            this.tabAICreditorSave.Controls.Add(this.txtAITask_CredRecognSave_File);
            this.tabAICreditorSave.Controls.Add(this.btnAITask_CredRecognSave_File);
            this.tabAICreditorSave.Controls.Add(this.lblAITask_CredRecognSave_File);
            this.tabAICreditorSave.Controls.Add(this.txtAITask_CredRecognSave_Result);
            this.tabAICreditorSave.Controls.Add(this.lblAITask_CredRecognSave_Result);
            this.tabAICreditorSave.Location = new System.Drawing.Point(4, 22);
            this.tabAICreditorSave.Name = "tabAICreditorSave";
            this.tabAICreditorSave.Size = new System.Drawing.Size(986, 557);
            this.tabAICreditorSave.TabIndex = 51;
            this.tabAICreditorSave.Text = "Creditor Recognition - Save";
            this.tabAICreditorSave.UseVisualStyleBackColor = true;
            // 
            // btnAITask_CredRecognSave_SendRequest
            // 
            this.btnAITask_CredRecognSave_SendRequest.Location = new System.Drawing.Point(728, 251);
            this.btnAITask_CredRecognSave_SendRequest.Name = "btnAITask_CredRecognSave_SendRequest";
            this.btnAITask_CredRecognSave_SendRequest.Size = new System.Drawing.Size(75, 23);
            this.btnAITask_CredRecognSave_SendRequest.TabIndex = 69;
            this.btnAITask_CredRecognSave_SendRequest.Text = "Process Pdf";
            this.btnAITask_CredRecognSave_SendRequest.UseVisualStyleBackColor = true;
            this.btnAITask_CredRecognSave_SendRequest.Click += new System.EventHandler(this.btnAITask_CredRecognSave_SendRequest_Click);
            // 
            // txtAITask_CredRecognSave_CreditorName
            // 
            this.txtAITask_CredRecognSave_CreditorName.Location = new System.Drawing.Point(95, 30);
            this.txtAITask_CredRecognSave_CreditorName.Name = "txtAITask_CredRecognSave_CreditorName";
            this.txtAITask_CredRecognSave_CreditorName.Size = new System.Drawing.Size(194, 20);
            this.txtAITask_CredRecognSave_CreditorName.TabIndex = 68;
            // 
            // lblAITask_CredRecognSave_CreditorName
            // 
            this.lblAITask_CredRecognSave_CreditorName.AutoSize = true;
            this.lblAITask_CredRecognSave_CreditorName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAITask_CredRecognSave_CreditorName.Location = new System.Drawing.Point(6, 33);
            this.lblAITask_CredRecognSave_CreditorName.Name = "lblAITask_CredRecognSave_CreditorName";
            this.lblAITask_CredRecognSave_CreditorName.Size = new System.Drawing.Size(72, 13);
            this.lblAITask_CredRecognSave_CreditorName.TabIndex = 67;
            this.lblAITask_CredRecognSave_CreditorName.Text = "Creditor name";
            // 
            // txtAITask_CredRecognSave_Exclusions
            // 
            this.txtAITask_CredRecognSave_Exclusions.Location = new System.Drawing.Point(438, 56);
            this.txtAITask_CredRecognSave_Exclusions.Multiline = true;
            this.txtAITask_CredRecognSave_Exclusions.Name = "txtAITask_CredRecognSave_Exclusions";
            this.txtAITask_CredRecognSave_Exclusions.Size = new System.Drawing.Size(238, 177);
            this.txtAITask_CredRecognSave_Exclusions.TabIndex = 66;
            this.txtAITask_CredRecognSave_Exclusions.Text = "    [\r\n        [\r\n            0,\r\n            [\r\n                64,\r\n           " +
    "     338,\r\n                490,\r\n                288\r\n            ]\r\n        ]\r\n" +
    "    ]";
            // 
            // lblAITask_CredRecognSave_Exclusions
            // 
            this.lblAITask_CredRecognSave_Exclusions.AutoSize = true;
            this.lblAITask_CredRecognSave_Exclusions.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAITask_CredRecognSave_Exclusions.Location = new System.Drawing.Point(351, 59);
            this.lblAITask_CredRecognSave_Exclusions.Name = "lblAITask_CredRecognSave_Exclusions";
            this.lblAITask_CredRecognSave_Exclusions.Size = new System.Drawing.Size(60, 26);
            this.lblAITask_CredRecognSave_Exclusions.TabIndex = 65;
            this.lblAITask_CredRecognSave_Exclusions.Text = "Exclusions \r\n(JSON)";
            // 
            // txtAITask_CredRecognSave_Selections
            // 
            this.txtAITask_CredRecognSave_Selections.Location = new System.Drawing.Point(95, 56);
            this.txtAITask_CredRecognSave_Selections.Multiline = true;
            this.txtAITask_CredRecognSave_Selections.Name = "txtAITask_CredRecognSave_Selections";
            this.txtAITask_CredRecognSave_Selections.Size = new System.Drawing.Size(238, 177);
            this.txtAITask_CredRecognSave_Selections.TabIndex = 64;
            this.txtAITask_CredRecognSave_Selections.Text = "    [\r\n        [\r\n            0,\r\n            [\r\n                157,\r\n          " +
    "      485,\r\n                363,\r\n                128\r\n            ]\r\n        ]\r" +
    "\n    ]";
            // 
            // lblAITask_CredRecognSave_Selections
            // 
            this.lblAITask_CredRecognSave_Selections.AutoSize = true;
            this.lblAITask_CredRecognSave_Selections.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAITask_CredRecognSave_Selections.Location = new System.Drawing.Point(6, 59);
            this.lblAITask_CredRecognSave_Selections.Name = "lblAITask_CredRecognSave_Selections";
            this.lblAITask_CredRecognSave_Selections.Size = new System.Drawing.Size(56, 26);
            this.lblAITask_CredRecognSave_Selections.TabIndex = 63;
            this.lblAITask_CredRecognSave_Selections.Text = "Selections\r\n(JSON)";
            // 
            // txtAITask_CredRecognSave_File
            // 
            this.txtAITask_CredRecognSave_File.Location = new System.Drawing.Point(95, 4);
            this.txtAITask_CredRecognSave_File.Name = "txtAITask_CredRecognSave_File";
            this.txtAITask_CredRecognSave_File.Size = new System.Drawing.Size(581, 20);
            this.txtAITask_CredRecognSave_File.TabIndex = 60;
            // 
            // btnAITask_CredRecognSave_File
            // 
            this.btnAITask_CredRecognSave_File.Location = new System.Drawing.Point(682, 3);
            this.btnAITask_CredRecognSave_File.Name = "btnAITask_CredRecognSave_File";
            this.btnAITask_CredRecognSave_File.Size = new System.Drawing.Size(26, 20);
            this.btnAITask_CredRecognSave_File.TabIndex = 61;
            this.btnAITask_CredRecognSave_File.Text = "...";
            this.btnAITask_CredRecognSave_File.UseVisualStyleBackColor = true;
            this.btnAITask_CredRecognSave_File.Click += new System.EventHandler(this.btnAITask_CredRecognSave_File_Click);
            // 
            // lblAITask_CredRecognSave_File
            // 
            this.lblAITask_CredRecognSave_File.AutoSize = true;
            this.lblAITask_CredRecognSave_File.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAITask_CredRecognSave_File.Location = new System.Drawing.Point(6, 7);
            this.lblAITask_CredRecognSave_File.Name = "lblAITask_CredRecognSave_File";
            this.lblAITask_CredRecognSave_File.Size = new System.Drawing.Size(23, 13);
            this.lblAITask_CredRecognSave_File.TabIndex = 59;
            this.lblAITask_CredRecognSave_File.Text = "File";
            // 
            // txtAITask_CredRecognSave_Result
            // 
            this.txtAITask_CredRecognSave_Result.Location = new System.Drawing.Point(6, 251);
            this.txtAITask_CredRecognSave_Result.Multiline = true;
            this.txtAITask_CredRecognSave_Result.Name = "txtAITask_CredRecognSave_Result";
            this.txtAITask_CredRecognSave_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtAITask_CredRecognSave_Result.Size = new System.Drawing.Size(702, 177);
            this.txtAITask_CredRecognSave_Result.TabIndex = 32;
            // 
            // lblAITask_CredRecognSave_Result
            // 
            this.lblAITask_CredRecognSave_Result.AutoSize = true;
            this.lblAITask_CredRecognSave_Result.Location = new System.Drawing.Point(3, 235);
            this.lblAITask_CredRecognSave_Result.Name = "lblAITask_CredRecognSave_Result";
            this.lblAITask_CredRecognSave_Result.Size = new System.Drawing.Size(37, 13);
            this.lblAITask_CredRecognSave_Result.TabIndex = 33;
            this.lblAITask_CredRecognSave_Result.Text = "Result";
            // 
            // lblUsers_Authenticate_UserName
            // 
            this.lblUsers_Authenticate_UserName.AutoSize = true;
            this.lblUsers_Authenticate_UserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsers_Authenticate_UserName.Location = new System.Drawing.Point(9, 80);
            this.lblUsers_Authenticate_UserName.Name = "lblUsers_Authenticate_UserName";
            this.lblUsers_Authenticate_UserName.Size = new System.Drawing.Size(63, 13);
            this.lblUsers_Authenticate_UserName.TabIndex = 15;
            this.lblUsers_Authenticate_UserName.Text = "Username";
            // 
            // lblUsers_Authenticate_Password
            // 
            this.lblUsers_Authenticate_Password.AutoSize = true;
            this.lblUsers_Authenticate_Password.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsers_Authenticate_Password.Location = new System.Drawing.Point(9, 104);
            this.lblUsers_Authenticate_Password.Name = "lblUsers_Authenticate_Password";
            this.lblUsers_Authenticate_Password.Size = new System.Drawing.Size(61, 13);
            this.lblUsers_Authenticate_Password.TabIndex = 16;
            this.lblUsers_Authenticate_Password.Text = "Password";
            // 
            // btnUsers_Authenticate_SendRequest
            // 
            this.btnUsers_Authenticate_SendRequest.Location = new System.Drawing.Point(301, 79);
            this.btnUsers_Authenticate_SendRequest.Name = "btnUsers_Authenticate_SendRequest";
            this.btnUsers_Authenticate_SendRequest.Size = new System.Drawing.Size(75, 45);
            this.btnUsers_Authenticate_SendRequest.TabIndex = 19;
            this.btnUsers_Authenticate_SendRequest.Text = "Authenticate";
            this.btnUsers_Authenticate_SendRequest.UseVisualStyleBackColor = true;
            this.btnUsers_Authenticate_SendRequest.Click += new System.EventHandler(this.btnUsers_Authenticate_SendRequest_Click);
            // 
            // txtUsers_Authenticate_UserName
            // 
            this.txtUsers_Authenticate_UserName.Location = new System.Drawing.Point(101, 79);
            this.txtUsers_Authenticate_UserName.Name = "txtUsers_Authenticate_UserName";
            this.txtUsers_Authenticate_UserName.Size = new System.Drawing.Size(194, 20);
            this.txtUsers_Authenticate_UserName.TabIndex = 17;
            this.txtUsers_Authenticate_UserName.Text = "kcadmin";
            // 
            // txtUsers_Authenticate_Password
            // 
            this.txtUsers_Authenticate_Password.Location = new System.Drawing.Point(101, 104);
            this.txtUsers_Authenticate_Password.Name = "txtUsers_Authenticate_Password";
            this.txtUsers_Authenticate_Password.Size = new System.Drawing.Size(194, 20);
            this.txtUsers_Authenticate_Password.TabIndex = 18;
            this.txtUsers_Authenticate_Password.Text = "VdzjPY8!zKV9d(Tu";
            // 
            // txtUsers_Authenticate_Result
            // 
            this.txtUsers_Authenticate_Result.Location = new System.Drawing.Point(457, 38);
            this.txtUsers_Authenticate_Result.Multiline = true;
            this.txtUsers_Authenticate_Result.Name = "txtUsers_Authenticate_Result";
            this.txtUsers_Authenticate_Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtUsers_Authenticate_Result.Size = new System.Drawing.Size(545, 86);
            this.txtUsers_Authenticate_Result.TabIndex = 20;
            // 
            // lblUsers_Authenticate_Result
            // 
            this.lblUsers_Authenticate_Result.AutoSize = true;
            this.lblUsers_Authenticate_Result.Location = new System.Drawing.Point(454, 22);
            this.lblUsers_Authenticate_Result.Name = "lblUsers_Authenticate_Result";
            this.lblUsers_Authenticate_Result.Size = new System.Drawing.Size(61, 13);
            this.lblUsers_Authenticate_Result.TabIndex = 21;
            this.lblUsers_Authenticate_Result.Text = "Login result";
            // 
            // cboUsers_AuthenticateBuiltInUser
            // 
            this.cboUsers_AuthenticateBuiltInUser.FormattingEnabled = true;
            this.cboUsers_AuthenticateBuiltInUser.Items.AddRange(new object[] {
            "KC Administrator",
            "KC Dispatcher",
            "KC Engine user",
            "KC Editor user",
            "KC Template Library",
            "KC Customer",
            "Contimeta",
            "user"});
            this.cboUsers_AuthenticateBuiltInUser.Location = new System.Drawing.Point(101, 53);
            this.cboUsers_AuthenticateBuiltInUser.Name = "cboUsers_AuthenticateBuiltInUser";
            this.cboUsers_AuthenticateBuiltInUser.Size = new System.Drawing.Size(194, 21);
            this.cboUsers_AuthenticateBuiltInUser.TabIndex = 30;
            this.cboUsers_AuthenticateBuiltInUser.SelectedIndexChanged += new System.EventHandler(this.cboUsers_AuthenticateBuiltInUser_SelectedIndexChanged);
            // 
            // lblUsers_Authenticate_BuiltInUser
            // 
            this.lblUsers_Authenticate_BuiltInUser.AutoSize = true;
            this.lblUsers_Authenticate_BuiltInUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsers_Authenticate_BuiltInUser.Location = new System.Drawing.Point(9, 56);
            this.lblUsers_Authenticate_BuiltInUser.Name = "lblUsers_Authenticate_BuiltInUser";
            this.lblUsers_Authenticate_BuiltInUser.Size = new System.Drawing.Size(61, 13);
            this.lblUsers_Authenticate_BuiltInUser.TabIndex = 31;
            this.lblUsers_Authenticate_BuiltInUser.Text = "Built-in user";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cboApiUrl);
            this.groupBox1.Controls.Add(this.lblUsers_Authenticate_BuiltInUser);
            this.groupBox1.Controls.Add(this.lblUsers_Authenticate_Result);
            this.groupBox1.Controls.Add(this.lblApiUrl);
            this.groupBox1.Controls.Add(this.txtUsers_Authenticate_Result);
            this.groupBox1.Controls.Add(this.txtUsers_Authenticate_UserName);
            this.groupBox1.Controls.Add(this.cboUsers_AuthenticateBuiltInUser);
            this.groupBox1.Controls.Add(this.lblUsers_Authenticate_Password);
            this.groupBox1.Controls.Add(this.btnUsers_Authenticate_SendRequest);
            this.groupBox1.Controls.Add(this.lblUsers_Authenticate_UserName);
            this.groupBox1.Controls.Add(this.txtUsers_Authenticate_Password);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1012, 133);
            this.groupBox1.TabIndex = 32;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "URL and Login";
            // 
            // btnTasks_Add_FromDirectory_AddTasks_DirectDBInsert
            // 
            this.btnTasks_Add_FromDirectory_AddTasks_DirectDBInsert.Location = new System.Drawing.Point(729, 289);
            this.btnTasks_Add_FromDirectory_AddTasks_DirectDBInsert.Name = "btnTasks_Add_FromDirectory_AddTasks_DirectDBInsert";
            this.btnTasks_Add_FromDirectory_AddTasks_DirectDBInsert.Size = new System.Drawing.Size(144, 23);
            this.btnTasks_Add_FromDirectory_AddTasks_DirectDBInsert.TabIndex = 113;
            this.btnTasks_Add_FromDirectory_AddTasks_DirectDBInsert.Text = "Add tasks (database)";
            this.btnTasks_Add_FromDirectory_AddTasks_DirectDBInsert.UseVisualStyleBackColor = true;
            this.btnTasks_Add_FromDirectory_AddTasks_DirectDBInsert.Click += new System.EventHandler(this.btnTasks_Add_FromDirectory_AddTasks_DirectDBInsert_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1038, 768);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.tcMain);
            this.Name = "Form1";
            this.Text = "Glyder Invoice Processor API Tester";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tcMain.ResumeLayout(false);
            this.tabUsers.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabUsers_Create.ResumeLayout(false);
            this.tabUsers_Create.PerformLayout();
            this.tabUsers_GetList.ResumeLayout(false);
            this.tabUsers_GetList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers_GetList_Result)).EndInit();
            this.tabUsers_GetById.ResumeLayout(false);
            this.tabUsers_GetById.PerformLayout();
            this.tabUsersResetPassword.ResumeLayout(false);
            this.tabUsersResetPassword.PerformLayout();
            this.tabCertificate.ResumeLayout(false);
            this.tabControl2.ResumeLayout(false);
            this.tabCertificate_GetByEmailAddress.ResumeLayout(false);
            this.tabCertificate_GetByEmailAddress.PerformLayout();
            this.tabTasks.ResumeLayout(false);
            this.tabControl3.ResumeLayout(false);
            this.tabTask_Add.ResumeLayout(false);
            this.tabTask_Add.PerformLayout();
            this.tabTask_CheckHash.ResumeLayout(false);
            this.tabTask_CheckHash.PerformLayout();
            this.tabTask_GetByID.ResumeLayout(false);
            this.tabTask_GetByID.PerformLayout();
            this.tabTask_GetById_Simple.ResumeLayout(false);
            this.tabTask_GetById_Simple.PerformLayout();
            this.tabTask_GetTaskXml.ResumeLayout(false);
            this.tabTask_GetTaskXml.PerformLayout();
            this.tabTask_SetAsRetrieved.ResumeLayout(false);
            this.tabTask_SetAsRetrieved.PerformLayout();
            this.tabTask_ListOpen.ResumeLayout(false);
            this.tabTask_ListOpen.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTask_ListOpen_Result)).EndInit();
            this.tabTask_ListFinished.ResumeLayout(false);
            this.tabTask_ListFinished.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTask_ListFinished_Result)).EndInit();
            this.tabTask_Remove.ResumeLayout(false);
            this.tabTask_Remove.PerformLayout();
            this.tabTask_Add_FromDirectory.ResumeLayout(false);
            this.tabTask_Add_FromDirectory.PerformLayout();
            this.tabDataChanges.ResumeLayout(false);
            this.tabControl4.ResumeLayout(false);
            this.tabChange_GetList.ResumeLayout(false);
            this.tabChange_GetList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChange_GetList_Result)).EndInit();
            this.tabDataChange_Create.ResumeLayout(false);
            this.tabDataChange_Create.PerformLayout();
            this.tabChange_GetByID.ResumeLayout(false);
            this.tabChange_GetByID.PerformLayout();
            this.tabChange_Update.ResumeLayout(false);
            this.tabChange_Update.PerformLayout();
            this.tabDataChange_AddLocal.ResumeLayout(false);
            this.tabDataChange_AddLocal.PerformLayout();
            this.tabReports.ResumeLayout(false);
            this.tcReports.ResumeLayout(false);
            this.tabReports_GetReportList.ResumeLayout(false);
            this.tabReports_GetReportList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports_GetList_Result)).EndInit();
            this.tabReports_GetReport.ResumeLayout(false);
            this.tabReports_GetReport.PerformLayout();
            this.tabChecks.ResumeLayout(false);
            this.tcChecks.ResumeLayout(false);
            this.tabCheckListAll.ResumeLayout(false);
            this.tabCheckListAll.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChecks_ListAll_Result)).EndInit();
            this.tabCheckListAllowed.ResumeLayout(false);
            this.tabCheckListAllowed.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChecks_ListAllowed_Result)).EndInit();
            this.tabGetIsAllowed.ResumeLayout(false);
            this.tabGetIsAllowed.PerformLayout();
            this.tabSetIsAllowed.ResumeLayout(false);
            this.tabSetIsAllowed.PerformLayout();
            this.tabAITasks.ResumeLayout(false);
            this.tabControl5.ResumeLayout(false);
            this.tabAIHelloWorld.ResumeLayout(false);
            this.tabAIHelloWorld.PerformLayout();
            this.tabAIPdfRecognitionProcessPdf.ResumeLayout(false);
            this.tabAIPdfRecognitionProcessPdf.PerformLayout();
            this.tabAIStatus.ResumeLayout(false);
            this.tabAIStatus.PerformLayout();
            this.tabAIData.ResumeLayout(false);
            this.tabAIData.PerformLayout();
            this.tabAICreditorRecognition.ResumeLayout(false);
            this.tabAICreditorRecognition.PerformLayout();
            this.tabAICreditorSave.ResumeLayout(false);
            this.tabAICreditorSave.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblApiUrl;
        private System.Windows.Forms.ComboBox cboApiUrl;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.TabControl tcMain;
        private System.Windows.Forms.TabPage tabUsers;
        private System.Windows.Forms.TabPage tabCertificate;
        private System.Windows.Forms.TabPage tabTasks;
        private System.Windows.Forms.TabPage tabDataChanges;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabUsers_Create;
        private System.Windows.Forms.ComboBox cboUsers_Create_UserType;
        private System.Windows.Forms.Label lblUsers_Create_Result;
        private System.Windows.Forms.TextBox txtUsers_Create_Result;
        private System.Windows.Forms.TextBox txtUsers_Create_EmailAddress;
        private System.Windows.Forms.TextBox txtUsers_Create_FirstName;
        private System.Windows.Forms.TextBox txtUsers_Create_LastName;
        private System.Windows.Forms.TextBox txtUsers_Create_Password;
        private System.Windows.Forms.TextBox txtUsers_Create_UserName;
        private System.Windows.Forms.Label lblUsers_Create_UserType;
        private System.Windows.Forms.Label lblUsers_Create_EmailAddress;
        private System.Windows.Forms.Label lblUsers_Create_FirstName;
        private System.Windows.Forms.Label lblUsers_Create_LastName;
        private System.Windows.Forms.Button btnUsers_Create_SendRequest;
        private System.Windows.Forms.Label lblUsers_Create_Password;
        private System.Windows.Forms.Label lblUsers_Create_Username;
        private System.Windows.Forms.TabPage tabUsers_GetList;
        private System.Windows.Forms.DataGridView dgvUsers_GetList_Result;
        private System.Windows.Forms.Label lblUsers_GetList_Result;
        private System.Windows.Forms.TextBox txtUsers_GetList_Result;
        private System.Windows.Forms.Button btnUsers_GetList_SendRequest;
        private System.Windows.Forms.TabPage tabUsers_GetById;
        private System.Windows.Forms.TextBox txtUsers_GetById_ID;
        private System.Windows.Forms.TextBox txtUsers_GetById_Result;
        private System.Windows.Forms.Label lblUsers_GetById_ID;
        private System.Windows.Forms.Button btnUsers_GetById_SendRequest;
        private System.Windows.Forms.Label lblUsers_GetById_Result;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabCertificate_GetByEmailAddress;
        private System.Windows.Forms.TextBox txtCertificate_GetByEmailAddress_EmailAddress;
        private System.Windows.Forms.TextBox txtCertificate_GetByEmailAddress_Result;
        private System.Windows.Forms.Label lblCertificate_GetByEmailAddress_EmailAddress;
        private System.Windows.Forms.Button btnCertificate_GetByEmailAddress_SendRequest;
        private System.Windows.Forms.Label lblCertificate_GetByEmailAddress_Result;
        private System.Windows.Forms.TabControl tabControl3;
        private System.Windows.Forms.TabPage tabTask_Add;
        private System.Windows.Forms.TextBox txtTask_Add_PORegEx;
        private System.Windows.Forms.TextBox txtTask_Add_VAT;
        private System.Windows.Forms.TextBox txtTask_Add_IBAN;
        private System.Windows.Forms.TextBox txtTask_Add_TaskName;
        private System.Windows.Forms.TextBox txtTask_Add_FileName;
        private System.Windows.Forms.TextBox txtTask_Add_File;
        private System.Windows.Forms.TextBox txtTask_Add_CustomerID;
        private System.Windows.Forms.TextBox txtTask_Add_Result;
        private System.Windows.Forms.TextBox txtTask_Add_ProcessID;
        private System.Windows.Forms.TextBox txtTask_Add_ClassificationID;
        private System.Windows.Forms.Label lblTask_Add_PORegEx;
        private System.Windows.Forms.Label lblTask_Add_VAT;
        private System.Windows.Forms.Label lblTask_Add_IBAN;
        private System.Windows.Forms.Label lblTask_Add_TaskName;
        private System.Windows.Forms.Label lblTask_Add_FileName;
        private System.Windows.Forms.Button btnTask_Add_File;
        private System.Windows.Forms.Label lblTask_Add_File;
        private System.Windows.Forms.Label lblTask_Add_CustomerID;
        private System.Windows.Forms.Label lblTask_Add_Result;
        private System.Windows.Forms.Button btnTask_Add_SendRequest;
        private System.Windows.Forms.Label lblTask_Add_ProcessID;
        private System.Windows.Forms.Label lblTask_Add_ClassificationID;
        private System.Windows.Forms.TabPage tabTask_GetByID;
        private System.Windows.Forms.Button btnTask_GetTask_SavePdf;
        private System.Windows.Forms.TextBox txtTask_GetByID_TaskID;
        private System.Windows.Forms.TextBox txtTask_GetByID_Result;
        private System.Windows.Forms.Label lblTask_GetByID_TaskID;
        private System.Windows.Forms.Button btnTask_GetByID_SendRequest;
        private System.Windows.Forms.Label lblTask_GetByID_Result;
        private System.Windows.Forms.TabPage tabTask_GetTaskXml;
        private System.Windows.Forms.TextBox txtTask_GetTaskXml_TaskID;
        private System.Windows.Forms.TextBox txtTask_GetTaskXml_Result;
        private System.Windows.Forms.Label lblTask_GetTaskXml_TaskID;
        private System.Windows.Forms.Button btnTask_GetTaskXml_SendRequest;
        private System.Windows.Forms.Label lblTask_GetTaskXml_Result;
        private System.Windows.Forms.TabPage tabTask_SetAsRetrieved;
        private System.Windows.Forms.TextBox txtTask_SetAsRetrieved_TaskID;
        private System.Windows.Forms.TextBox txtTask_SetAsRetrieved_Result;
        private System.Windows.Forms.Label lblTask_SetAsRetrieved_TaskID;
        private System.Windows.Forms.Button btnTask_SetAsRetrieved_SendRequest;
        private System.Windows.Forms.Label lblTask_SetAsRetrieved_Result;
        private System.Windows.Forms.TabPage tabTask_ListOpen;
        private System.Windows.Forms.DataGridView dgvTask_ListOpen_Result;
        private System.Windows.Forms.Label lblTask_ListOpen_Result;
        private System.Windows.Forms.TextBox txtTask_ListOpen_Result;
        private System.Windows.Forms.Button btnTask_ListOpen_SendRequest;
        private System.Windows.Forms.TabPage tabTask_ListFinished;
        private System.Windows.Forms.DataGridView dgvTask_ListFinished_Result;
        private System.Windows.Forms.Label lblTask_ListFinished_Result;
        private System.Windows.Forms.TextBox txtTask_ListFinished_Result;
        private System.Windows.Forms.Button btnTask_ListFinished_SendRequest;
        private System.Windows.Forms.TabPage tabTask_Remove;
        private System.Windows.Forms.TextBox txtTask_Remove_TaskID;
        private System.Windows.Forms.TextBox txtTask_Remove_Result;
        private System.Windows.Forms.Label lblTask_Remove_TaskID;
        private System.Windows.Forms.Button btnTask_Remove_SendRequest;
        private System.Windows.Forms.Label lblTask_Remove_Result;
        private System.Windows.Forms.TabControl tabControl4;
        private System.Windows.Forms.TabPage tabChange_GetList;
        private System.Windows.Forms.DataGridView dgvChange_GetList_Result;
        private System.Windows.Forms.Label lblChange_GetList_Result;
        private System.Windows.Forms.TextBox txtChange_GetList_Result;
        private System.Windows.Forms.TextBox txtChange_GetList_ChangeId;
        private System.Windows.Forms.Button btnChange_GetList_SendRequest;
        private System.Windows.Forms.Label lblChange_GetList_ChangeId;
        private System.Windows.Forms.TabPage tabDataChange_Create;
        private System.Windows.Forms.ComboBox cboDataChange_Create_ChangeType;
        private System.Windows.Forms.Label lblDataChange_Create_ChangeType;
        private System.Windows.Forms.Label lblDataChange_Create_KeyValueExample;
        private System.Windows.Forms.Label lblDataChange_Create_KeyColumnExample;
        private System.Windows.Forms.TextBox txtDataChange_Create_KeyValue;
        private System.Windows.Forms.TextBox txtDataChange_Create_KeyColumn;
        private System.Windows.Forms.TextBox txtDataChange_Create_Result;
        private System.Windows.Forms.TextBox txtDataChange_Create_TableName;
        private System.Windows.Forms.Label lblDataChange_Create_KeyValue;
        private System.Windows.Forms.Label lblDataChange_Create_KeyColumn;
        private System.Windows.Forms.Label lblDataChange_Create_Result;
        private System.Windows.Forms.Button btnDataChange_Create_SendRequest;
        private System.Windows.Forms.Label lblDataChange_Create_TableName;
        private System.Windows.Forms.TabPage tabChange_GetByID;
        private System.Windows.Forms.TextBox txtChange_GetById_ID;
        private System.Windows.Forms.TextBox txtChange_GetById_Result;
        private System.Windows.Forms.Label lblChange_GetById_ID;
        private System.Windows.Forms.Button btnChange_GetById_SendRequest;
        private System.Windows.Forms.Label lblChange_GetById_Result;
        private System.Windows.Forms.TabPage tabChange_Update;
        private System.Windows.Forms.ComboBox cboChange_Update_ChangeType;
        private System.Windows.Forms.Label lblChange_Update_Result;
        private System.Windows.Forms.TextBox txtChange_Update_Result;
        private System.Windows.Forms.TextBox txtChange_Update_ChangeId;
        private System.Windows.Forms.Button btnChange_Update_SendRequest;
        private System.Windows.Forms.Label lblChange_Update_ChangeType;
        private System.Windows.Forms.Label lblChange_Update_ChangeId;
        private System.Windows.Forms.Label lblUsers_Authenticate_BuiltInUser;
        private System.Windows.Forms.ComboBox cboUsers_AuthenticateBuiltInUser;
        private System.Windows.Forms.Label lblUsers_Authenticate_Result;
        private System.Windows.Forms.TextBox txtUsers_Authenticate_Result;
        private System.Windows.Forms.TextBox txtUsers_Authenticate_Password;
        private System.Windows.Forms.TextBox txtUsers_Authenticate_UserName;
        private System.Windows.Forms.Button btnUsers_Authenticate_SendRequest;
        private System.Windows.Forms.Label lblUsers_Authenticate_Password;
        private System.Windows.Forms.Label lblUsers_Authenticate_UserName;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TabPage tabTask_GetById_Simple;
        private System.Windows.Forms.TextBox txtTask_GetByID_Simple_TaskID;
        private System.Windows.Forms.TextBox txtTask_GetByID_Simple_Result;
        private System.Windows.Forms.Label lblTask_GetByID_Simple_TaskID;
        private System.Windows.Forms.Button btnTask_GetByID_Simple_SendRequest;
        private System.Windows.Forms.Label lblTask_GetByID_Simple_Result;
        private System.Windows.Forms.TextBox txtTask_Add_EmailAddress;
        private System.Windows.Forms.Label lblTask_Add_EmailAddress;
        private System.Windows.Forms.TabPage tabDataChange_AddLocal;
        private System.Windows.Forms.ComboBox cboDataChange_AddLocalChange_ChangeType;
        private System.Windows.Forms.Label lblDataChange_AddLocalChange_ChangeType;
        private System.Windows.Forms.TextBox txtDataChange_AddLocalChange_Data;
        private System.Windows.Forms.TextBox txtDataChange_AddLocalChange_TableName;
        private System.Windows.Forms.TextBox txtDataChange_AddLocalChange_Result;
        private System.Windows.Forms.TextBox txtDataChange_AddLocalChange_LocalID;
        private System.Windows.Forms.Label lblDataChange_AddLocalChange_TableName;
        private System.Windows.Forms.Label lblDataChange_AddLocalChange_Result;
        private System.Windows.Forms.Button btnDataChange_AddLocalChange_SendRequest;
        private System.Windows.Forms.Label lblDataChange_AddLocalChange_LocalID;
        private System.Windows.Forms.Label lblDataChange_AddLocalChange_Data;
        private System.Windows.Forms.TextBox txtTask_Add_Administration;
        private System.Windows.Forms.Label lblAdministration;
        private System.Windows.Forms.CheckBox chkIsLive;
        private System.Windows.Forms.CheckBox chkIsActive;
        private System.Windows.Forms.TabPage tabTask_CheckHash;
        private System.Windows.Forms.TextBox txtTask_CheckHash_File;
        private System.Windows.Forms.TextBox txtTask_CheckHash_Result;
        private System.Windows.Forms.TextBox txtTask_CheckHash_Hash;
        private System.Windows.Forms.Button btnTask_CheckHash_File;
        private System.Windows.Forms.Label lblTask_CheckHash_File;
        private System.Windows.Forms.Label lblTask_CheckHash_Result;
        private System.Windows.Forms.Button btnTask_CheckHash_SendRequest;
        private System.Windows.Forms.Label lblTask_CheckHash_Hash;
        private System.Windows.Forms.TextBox txtTask_CheckHash_FileName;
        private System.Windows.Forms.Label lblTask_CheckHash_FileName;
        private System.Windows.Forms.Label lblTask_Add_CustomerSpecific;
        private System.Windows.Forms.TextBox txtTask_Add_CustomerSpecific;
        private System.Windows.Forms.Button btnTask_GetTaskInternalXml_SendRequest;
        private System.Windows.Forms.Button btnTask_GetTaskResultXml_SendRequest;
        private System.Windows.Forms.TextBox txtTask_Add_ExportInfo;
        private System.Windows.Forms.Label lblTask_Add_ExportInfo;
        private System.Windows.Forms.TextBox txtTask_Add_ProjectNrRegEx;
        private System.Windows.Forms.Label lblTask_Add_ProjectNrRegEx;
        private System.Windows.Forms.TextBox txtTask_Add_CustomRegEx3;
        private System.Windows.Forms.TextBox txtTask_Add_CustomRegEx2;
        private System.Windows.Forms.Label lblTask_Add_CustomRegEx3;
        private System.Windows.Forms.TextBox txtTask_Add_CustomRegEx1;
        private System.Windows.Forms.Label lblTask_Add_CustomRegEx2;
        private System.Windows.Forms.Label lblTask_Add_CustomRegEx1;
        private System.Windows.Forms.Label lblTask_Add_ContractNrRegEx;
        private System.Windows.Forms.TextBox txtTask_Add_ContractNrRegEx;
        private System.Windows.Forms.LinkLabel llRegExTester;
        private System.Windows.Forms.TabPage tabUsersResetPassword;
        private System.Windows.Forms.TextBox txtUsers_ResetPassword_Password;
        private System.Windows.Forms.TextBox txtUsers_ResetPassword_Username;
        private System.Windows.Forms.Button btnUsers_ResetPassword_SendRequest;
        private System.Windows.Forms.Label lblUsers_ResetPassword_Password;
        private System.Windows.Forms.Label lblUsers_ResetPassword_Username;
        private System.Windows.Forms.Label lblUsers_ResetPassword_Result;
        private System.Windows.Forms.TextBox txtUsers_ResetPassword_Result;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabReports;
        private System.Windows.Forms.TabControl tcReports;
        private System.Windows.Forms.TabPage tabReports_GetReport;
        private System.Windows.Forms.TabPage tabReports_GetReportList;
        private System.Windows.Forms.DataGridView dgvReports_GetList_Result;
        private System.Windows.Forms.Label lblReports_GetList_Result;
        private System.Windows.Forms.TextBox txtReports_GetList_Result;
        private System.Windows.Forms.Button btnReports_GetList_SendRequest;
        private System.Windows.Forms.Label lblReports_GetByID_Result;
        private System.Windows.Forms.TextBox txtReports_GetByID_ReportID;
        private System.Windows.Forms.TextBox txtReports_GetByID_Result;
        private System.Windows.Forms.Label lblReports_GetByID_ReportID;
        private System.Windows.Forms.Button btnReports_GetByID_SendRequest;
        private System.Windows.Forms.TextBox txtReports_GetByID_ARG05;
        private System.Windows.Forms.Label lblReports_GetByID_ARG05;
        private System.Windows.Forms.TextBox txtReports_GetByID_ARG04;
        private System.Windows.Forms.Label lblReports_GetByID_ARG04;
        private System.Windows.Forms.TextBox txtReports_GetByID_ARG03;
        private System.Windows.Forms.Label lblReports_GetByID_ARG03;
        private System.Windows.Forms.TextBox txtReports_GetByID_ARG02;
        private System.Windows.Forms.Label lblReports_GetByID_ARG02;
        private System.Windows.Forms.TextBox txtReports_GetByID_ARG01;
        private System.Windows.Forms.Label lblReports_GetByID_ARG01;
        private System.Windows.Forms.TabControl tcReports_GetReportByID_Result;
        private System.Windows.Forms.TabPage tabChecks;
        private System.Windows.Forms.TabControl tcChecks;
        private System.Windows.Forms.TabPage tabGetIsAllowed;
        private System.Windows.Forms.Label lblChecks_GetIsAllowed_Result;
        private System.Windows.Forms.TextBox txtChecks_GetIsAllowed_Result;
        private System.Windows.Forms.TabPage tabSetIsAllowed;
        private System.Windows.Forms.Label lblChecks_SetIsAllowed_Allowed;
        private System.Windows.Forms.Label lblChecks_SetIsAllowed_CheckType;
        private System.Windows.Forms.Label lblChecks_SetIsAllowed_Result;
        private System.Windows.Forms.TextBox txtChecks_SetIsAllowed_Name;
        private System.Windows.Forms.TextBox txtChecks_SetIsAllowed_Result;
        private System.Windows.Forms.Label lblChecks_SetIsAllowed_Name;
        private System.Windows.Forms.Button btnChecks_SetIsAllowed_SendRequest;
        private System.Windows.Forms.TabPage tabCheckListAll;
        private System.Windows.Forms.TabPage tabCheckListAllowed;
        private System.Windows.Forms.ComboBox cboChecks_SetIsAllowed_CheckType;
        private System.Windows.Forms.CheckBox chkChecks_SetIsAllowed_Allowed;
        private System.Windows.Forms.DataGridView dgvChecks_ListAllowed_Result;
        private System.Windows.Forms.Label lblChecks_ListAllowed_Result;
        private System.Windows.Forms.TextBox txtChecks_ListAllowed_Result;
        private System.Windows.Forms.Button btnChecks_ListAllowed_SendRequest;
        private System.Windows.Forms.ComboBox cboChecks_ListAllowed_CheckType;
        private System.Windows.Forms.Label lblChecks_ListAllowed_CheckType;
        private System.Windows.Forms.DataGridView dgvChecks_ListAll_Result;
        private System.Windows.Forms.Label lblChecks_ListAll_Result;
        private System.Windows.Forms.TextBox txtChecks_ListAll_Result;
        private System.Windows.Forms.Button btnChecks_ListAll_SendRequest;
        private System.Windows.Forms.ComboBox cboChecks_GetIsAllowed_CheckType;
        private System.Windows.Forms.Label lblChecks_GetIsAllowed_CheckType;
        private System.Windows.Forms.TextBox txtChecks_GetIsAllowed_Name;
        private System.Windows.Forms.Label lblChecks_GetIsAllowed_Name;
        private System.Windows.Forms.Button btnChecks_GetIsAllowed_SendRequest;
        private System.Windows.Forms.TabPage tabAITasks;
        private System.Windows.Forms.TabControl tabControl5;
        private System.Windows.Forms.TabPage tabAIPdfRecognitionProcessPdf;
        private System.Windows.Forms.TextBox txtAITask_TableRecognProcessPdf_Exclusions;
        private System.Windows.Forms.Label lblAITask_TableRecognProcessPdf_Exclusions;
        private System.Windows.Forms.TextBox txtAITask_TableRecognProcessPdf_Selections;
        private System.Windows.Forms.Label lblAITask_TableRecognProcessPdf_Selections;
        private System.Windows.Forms.CheckBox chkAITask_TableRecognProcessPdf_Header;
        private System.Windows.Forms.TextBox txtAITask_TableRecognProcessPdf_File;
        private System.Windows.Forms.TextBox txtAITask_TableRecognProcessPdf_Result;
        private System.Windows.Forms.Button btnAITask_TableRecognProcessPdf_File;
        private System.Windows.Forms.Label lblAITask_TableRecognProcessPdf_File;
        private System.Windows.Forms.Label lblAITask_TableRecognProcessPdf_Result;
        private System.Windows.Forms.Button btnAITask_TableRecognProcessPdf_SendRequest;
        private System.Windows.Forms.TabPage tabAIStatus;
        private System.Windows.Forms.TextBox txtAITask_TableRecognStatus_Key;
        private System.Windows.Forms.TextBox txtAITask_TableRecognStatus_Result;
        private System.Windows.Forms.Label lblAITask_TableRecognStatus_Key;
        private System.Windows.Forms.Label lblAITask_TableRecognStatus_Result;
        private System.Windows.Forms.Button btnAITask_TableRecognStatus_SendRequest;
        private System.Windows.Forms.TabPage tabAIData;
        private System.Windows.Forms.TextBox txtAITask_TableRecognData_Result;
        private System.Windows.Forms.Label lblAITask_TableRecognData_Result;
        private System.Windows.Forms.TabPage tabAICreditorRecognition;
        private System.Windows.Forms.TextBox txtAITask_CredRecognProcessPdf_Result;
        private System.Windows.Forms.Label lblAITask_CredRecognProcessPdf_Result;
        private System.Windows.Forms.TabPage tabAICreditorSave;
        private System.Windows.Forms.TextBox txtAITask_CredRecognSave_Result;
        private System.Windows.Forms.Label lblAITask_CredRecognSave_Result;
        private System.Windows.Forms.TextBox txtAITask_TableRecognData_Key;
        private System.Windows.Forms.Label lblAITask_TableRecognData_Key;
        private System.Windows.Forms.Button btnAITask_TableRecognData_SendRequest;
        private System.Windows.Forms.Button btnAITask_CredRecognProcessPdf_SendRequest;
        private System.Windows.Forms.TextBox txtAITask_CredRecognProcessPdf_File;
        private System.Windows.Forms.Button btnAITask_CredRecognProcessPdf_File;
        private System.Windows.Forms.Label lblAITask_CredRecognProcessPdf_File;
        private System.Windows.Forms.TextBox txtAITask_CredRecognSave_Exclusions;
        private System.Windows.Forms.Label lblAITask_CredRecognSave_Exclusions;
        private System.Windows.Forms.TextBox txtAITask_CredRecognSave_Selections;
        private System.Windows.Forms.Label lblAITask_CredRecognSave_Selections;
        private System.Windows.Forms.TextBox txtAITask_CredRecognSave_File;
        private System.Windows.Forms.Button btnAITask_CredRecognSave_File;
        private System.Windows.Forms.Label lblAITask_CredRecognSave_File;
        private System.Windows.Forms.Button btnAITask_CredRecognSave_SendRequest;
        private System.Windows.Forms.TextBox txtAITask_CredRecognSave_CreditorName;
        private System.Windows.Forms.Label lblAITask_CredRecognSave_CreditorName;
        private System.Windows.Forms.TabPage tabAIHelloWorld;
        private System.Windows.Forms.Button btnAITask_HelloWorld_SendRequest;
        private System.Windows.Forms.TextBox txtAITask_HelloWorld_Result;
        private System.Windows.Forms.Label lblAITask_HelloWorld_Result;
        private System.Windows.Forms.Button btnAITask_CredRecognProcessPdfBytes_SendRequest;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TabPage tabTask_Add_FromDirectory;
        private System.Windows.Forms.LinkLabel llTasks_Add_FromDirectory_RegExTester;
        private System.Windows.Forms.Label lblTasks_Add_FromDirectory_ContractNrRegEx;
        private System.Windows.Forms.TextBox txtTasks_Add_FromDirectory_ContractNrRegEx;
        private System.Windows.Forms.TextBox txtTasks_Add_FromDirectory_ProjectNrRegEx;
        private System.Windows.Forms.Label lblTasks_Add_FromDirectory_ProjectNrRegEx;
        private System.Windows.Forms.TextBox txtTasks_Add_FromDirectory_CustomRegEx3;
        private System.Windows.Forms.TextBox txtTasks_Add_FromDirectory_CustomRegEx2;
        private System.Windows.Forms.Label lblTasks_Add_FromDirectory_CustomRegEx3;
        private System.Windows.Forms.TextBox txtTasks_Add_FromDirectory_CustomRegEx1;
        private System.Windows.Forms.Label lblTasks_Add_FromDirectory_CustomRegEx2;
        private System.Windows.Forms.Label lblTasks_Add_FromDirectory_CustomRegEx1;
        private System.Windows.Forms.TextBox txtTasks_Add_FromDirectory_ExportInfo;
        private System.Windows.Forms.Label lblTasks_Add_FromDirectory_ExportInfo;
        private System.Windows.Forms.TextBox txtTasks_Add_FromDirectory_CustomerSpecific;
        private System.Windows.Forms.Label lblTasks_Add_FromDirectory_CustomerSpecific;
        private System.Windows.Forms.CheckBox chkTasks_Add_FromDirectory_IsLive;
        private System.Windows.Forms.CheckBox chkTasks_Add_FromDirectory_IsActive;
        private System.Windows.Forms.TextBox txtTasks_Add_FromDirectory_Administration;
        private System.Windows.Forms.Label lblTasks_Add_FromDirectory_Administration;
        private System.Windows.Forms.TextBox txtTasks_Add_FromDirectory_EmailAddress;
        private System.Windows.Forms.Label lblTasks_Add_FromDirectory_EmailAddress;
        private System.Windows.Forms.TextBox txtTasks_Add_FromDirectory_PORegEx;
        private System.Windows.Forms.TextBox txtTasks_Add_FromDirectory_VAT;
        private System.Windows.Forms.TextBox txtTasks_Add_FromDirectory_IBAN;
        private System.Windows.Forms.TextBox txtTasks_Add_FromDirectory_TaskName;
        private System.Windows.Forms.TextBox txtTasks_Add_FromDirectory_Path;
        private System.Windows.Forms.TextBox txtTasks_Add_FromDirectory_CustomerGuid;
        private System.Windows.Forms.TextBox txtTasks_Add_FromDirectory_Result;
        private System.Windows.Forms.TextBox txtTasks_Add_FromDirectory_ProcessID;
        private System.Windows.Forms.TextBox txtTasks_Add_FromDirectory_ClassificationID;
        private System.Windows.Forms.Label lblTasks_Add_FromDirectory_PORegEx;
        private System.Windows.Forms.Label lblTasks_Add_FromDirectory_VAT;
        private System.Windows.Forms.Label lblTasks_Add_FromDirectory_IBAN;
        private System.Windows.Forms.Label lblTasks_Add_FromDirectory_TaskName;
        private System.Windows.Forms.Button btnTasks_Add_FromDirectory_Path;
        private System.Windows.Forms.Label lblTasks_Add_FromDirectory_Path;
        private System.Windows.Forms.Label lblTasks_Add_FromDirectory_CustomerGuid;
        private System.Windows.Forms.Label lblTasks_Add_FromDirectory_Result;
        private System.Windows.Forms.Button btnTasks_Add_FromDirectory_AddTasks;
        private System.Windows.Forms.Label lblTasks_Add_FromDirectory_ProcessID;
        private System.Windows.Forms.Label lblTasks_Add_FromDirectory_ClassificationID;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.Button btnTask_Add_DirectDBInsert;
        private System.Windows.Forms.Button btnTasks_Add_FromDirectory_AddTasks_DirectDBInsert;
    }
}

