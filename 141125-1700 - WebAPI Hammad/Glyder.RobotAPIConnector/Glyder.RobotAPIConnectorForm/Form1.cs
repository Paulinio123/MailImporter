using Glyder.Common.Extensions;
using Glyder.RobotAPIConnector;
using Glyder.RobotAPIConnector.Dtos;
using Glyder.RobotAPIConnector.Enums;
using Glyder.RobotAPIConnectorForm.Extensions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PdfSharp.Pdf;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Glyder.RobotAPIConnectorForm
{
    public partial class Form1 : Form
    {
        private GlyderRobotAPIConnector _robotAPIConnector;
        private Helpers.DatabaseHelper _databaseHelper;
        DataTable _dtCheckTypes = new DataTable();

        public Form1()
        {
            InitializeComponent();

            //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

            _databaseHelper = new Helpers.DatabaseHelper();

            // URL 1: https://gip-api.demo-server.ml/ --> Glyder Invoice Processor WebAPI (online)
            // URL 2: https://localhost:44363/ --> Glyder Invoice Processor WebAPI
            // URL 3: https://localhost:44364/ --> RobotTemplateLibrary WebAPI

            // Select the first URL in the list and create a GlyderRobotAPIConnector instance


            cboApiUrl.Items.Add("http://localhost:888/");
            cboApiUrl.Items.Add("https://localhost:888/");
            //cboApiUrl.Items.Add("http://localhost:889/");
            cboApiUrl.Items.Add("http://localhost:8000/");
            // WebAPI via Visual Studio
            cboApiUrl.Items.Add("https://localhost:44366/");
            cboApiUrl.Items.Add("https://localhost:44367/");
            cboApiUrl.Items.Add("https://localhost:44370/");
            // Robot Live
            cboApiUrl.Items.Add("http://173.249.25.128:888/");
            cboApiUrl.Items.Add("http://173.249.25.128:889/");
            // SMI Live
            cboApiUrl.Items.Add("http://5.189.182.244:889/");
            cboApiUrl.Items.Add("https://5.189.182.244:889/");
            //
            cboApiUrl.Items.Add("http://5.189.161.38:888/");
            cboApiUrl.Items.Add("http://5.189.161.38:889/");
            // Central Library
            cboApiUrl.Items.Add("http://207.180.218.80:889/");
            // Robot Test
            cboApiUrl.Items.Add("http://5.189.184.135:888/");
            cboApiUrl.Items.Add("http://62.171.147.244:888/");
            // DICO 1
            cboApiUrl.Items.Add("http://5.189.171.128:888/");
            // DICO 2
            cboApiUrl.Items.Add("http://75.119.153.149:888/");
            // Almere
            cboApiUrl.Items.Add("http://213.136.79.217:888/");
            cboApiUrl.Items.Add("https://overheid.cimonline.eu:888/");
            //
            cboApiUrl.Items.Add("https://test.cimonline.eu:888/");
            cboApiUrl.Items.Add("http://test.cimonline.eu:888/");

            cboApiUrl.SelectedItem = 0;
            cboApiUrl.SelectedIndex = 0;
            _robotAPIConnector = new GlyderRobotAPIConnector(cboApiUrl.Text);

            //tabAICreditorSave.RemoveFromUI();

            // Hide main tabs
            //tabTasks.RemoveFromUI(); // tcMain.TabPages.Remove(tabTasks);
            //tabUsers.RemoveFromUI();// tcMain.TabPages.Remove(tabUsers);
            //tabDataChanges.RemoveFromUI(); // tcMain.TabPages.Remove(tabDataChanges);
            //tabAITasks.RemoveFromUI(); //tcMain.TabPages.Remove(tabAITasks);
            //tabChecks.RemoveFromUI(); // tcMain.TabPages.Remove(tabChecks);
            //tabReports.RemoveFromUI(); // tcMain.TabPages.Remove(tabReports);
            //tabCertificate.RemoveFromUI(); // Hide the Certificate tab... not in use right now

            // Hide sub tabs
            //tabTask_CheckHash.RemoveFromUI();
            //tabTask_GetByID.RemoveFromUI();
            //tabTask_GetById_Simple.RemoveFromUI();
            //tabTask_GetTaskXml.RemoveFromUI();
            //tabTask_ListFinished.RemoveFromUI();
            //tabTask_ListOpen.RemoveFromUI();
            //tabTask_Remove.RemoveFromUI();
            //tabTask_SetAsRetrieved.RemoveFromUI();
            //tabAIHelloWorld.RemoveFromUI(); // tabControl5.TabPages.Remove(tabAIHelloWorld);
            //tabAIStatus.RemoveFromUI(); // tabControl5.TabPages.Remove(tabAIStatus);
            //tabAIData.RemoveFromUI(); // tabControl5.TabPages.Remove(tabAIData);
            //tabAIPdfRecognitionProcessPdf.RemoveFromUI(); // tabControl5.TabPages.Remove(tabAIPdfRecognitionProcessPdf);

            // Verwijderen op naam
            //tabControl5.TabPages.RemoveByKey("tabAIHelloWorld");

            // Define datatable with CheckTypes
            _dtCheckTypes.Columns.Add("Name", Type.GetType("System.String"));
            _dtCheckTypes.Columns.Add("Value", Type.GetType("System.String"));

            // Fill datatable with CheckTypes
            DataRow newRow = _dtCheckTypes.NewRow();
            newRow["Name"] = "Submit config request";
            newRow["Value"] = "AllowedToSubmitConfigRequests";
            _dtCheckTypes.Rows.Add(newRow);

            // Set datatable with CheckTypes as datasource
            cboChecks_ListAllowed_CheckType.DataSource = _dtCheckTypes.Copy();
            cboChecks_ListAllowed_CheckType.DisplayMember = "Name";
            cboChecks_ListAllowed_CheckType.ValueMember = "Value";
            cboChecks_GetIsAllowed_CheckType.DataSource = _dtCheckTypes.Copy();
            cboChecks_GetIsAllowed_CheckType.DisplayMember = "Name";
            cboChecks_GetIsAllowed_CheckType.ValueMember = "Value";
            cboChecks_SetIsAllowed_CheckType.DataSource = _dtCheckTypes.Copy();
            cboChecks_SetIsAllowed_CheckType.DisplayMember = "Name";
            cboChecks_SetIsAllowed_CheckType.ValueMember = "Value";

            // Select the Authenticate tab
            //tcUsers.SelectedIndex = 1;
        }

        /// <summary>
        /// Creates a new GlyderRobotAPIConnector instance when another URL is selected
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cboApiUrl_SelectedIndexChanged(object sender, EventArgs e)
        {
            _robotAPIConnector = new GlyderRobotAPIConnector(((ComboBox)sender).Text);
        }

        #region Users methods
        /// <summary>
        /// Register new user
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnUsers_Create_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtUsers_Create_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            UserType userType = UserType.NotSet;
            if (!Enum.TryParse<UserType>(cboUsers_Create_UserType.Text, out userType))
            {
                userType = UserType.NotSet;
            }

            // Send the request
            RestResponse response = _robotAPIConnector.Users.Create(new UserDto
            {
                username = txtUsers_Create_UserName.Text,
                password = txtUsers_Create_Password.Text,
                firstName = string.IsNullOrWhiteSpace(txtUsers_Create_FirstName.Text) ? null : txtUsers_Create_FirstName.Text,
                lastName = string.IsNullOrWhiteSpace(txtUsers_Create_LastName.Text) ? null : txtUsers_Create_LastName.Text,
                userType = userType
            });

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        /// <summary>
        /// Authenticate a user
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnUsers_Authenticate_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtUsers_Authenticate_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Send the request
            RestResponse response = _robotAPIConnector.Users.Authenticate(new UserDto
            {
                username = txtUsers_Authenticate_UserName.Text,
                password = txtUsers_Authenticate_Password.Text
            });

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        /// <summary>
        /// Get the users list
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnUsers_GetList_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtUsers_GetList_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Send the request
            RestResponse response = _robotAPIConnector.Users.GetList();

            // Display the result
            SetResultTextBox(txtResult, response);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                List<UserListResultDto> UserList = JsonConvert.DeserializeObject<List<UserListResultDto>>(response.Content);
                DataTable dtUsers = UserList.ToDataTable<UserListResultDto>();
                dgvUsers_GetList_Result.DataSource = dtUsers;
            }
            else
            {
                dgvUsers_GetList_Result.DataSource = new DataTable();
            }
        }

        /// <summary>
        /// Get a user by ID
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnUsers_GetById_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtUsers_GetById_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            int id = -1;

            // Validate input
            if (!Int32.TryParse(txtUsers_GetById_ID.Text, out id))
            {
                txtResult.Text = "No/invalid ID";
                return;
            }
            if (id < 0)
            {
                txtResult.Text = "ID must be a positive number";
                return;
            }

            // Send the request
            RestResponse response = _robotAPIConnector.Users.GetByID(id);

            // Display the result
            SetResultTextBox(txtResult, response);
        }
        #endregion Users methods


        #region Certificate methods
        /// <summary>
        /// Get a certificate for an email address
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCertificate_GetByEmailAddress_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtCertificate_GetByEmailAddress_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Prepare parameters
            string email = txtCertificate_GetByEmailAddress_EmailAddress.Text;

            // Validate input
            if (string.IsNullOrWhiteSpace(email))
            {
                txtResult.Text = "No email address";
                return;
            }
            // TODO: Add email address validation

            // Send the request
            RestResponse response = _robotAPIConnector.Certificate.GetByEmailAddress(email);

            // Display the result
            SetResultTextBox(txtResult, response);
        }
        #endregion Certificate methods

        #region Helper methods
        /// <summary>
        /// Adds some metadata on a new page at the end of the pdf
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="email"></param>
        /// <param name="mbDto"></param>
        /// <param name="mcd"></param>
        /// <param name="md5"></param>
        /// <returns></returns>
        private PdfDocument editPDF(PdfDocument doc, string md5, string sender, string ibanNumber, string vatNumber, string poRegEx)
        {
            // Try to set ClassificationId
            try
            {
                if (!string.IsNullOrWhiteSpace(md5))
                {
                    doc.Info.Elements.SetValue("/ClassificationId", new PdfString(md5));
                }
            }
            catch
            {
                // Cannot edit, leave as is
            }

            // Try to set Sender
            try
            {
                doc.Info.Elements.SetValue("/Sender", new PdfString(sender));
            }
            catch
            {
                // Cannot edit, leave as is
            }

            // Try to set IBAN number
            try
            {
                doc.Info.Elements.SetValue("/IBANNummer", new PdfString(ibanNumber));
            }
            catch
            {
                // Cannot edit, leave as is
            }

            // Try to set VAT number
            try
            {
                doc.Info.Elements.SetValue("/VatNumber", new PdfString(vatNumber));
            }
            catch
            {
                // Cannot edit, leave as is
            }

            // Try to set Purchase Order regular expression
            try
            {
                doc.Info.Elements.SetValue("/PORegEx", new PdfString(poRegEx));
            }
            catch
            {
                // Cannot edit, leave as is
            }

            return doc;
        }


        /// <summary>
        /// Checks if the API URL is not null or empty
        /// </summary>
        /// <param name="ResultTextBox">The TextBox for the error message if there is no/empty URL for the API</param>
        /// <returns></returns>
        private bool IsApiUrlEmpty(TextBox ResultTextBox)
        {
            if (string.IsNullOrEmpty(cboApiUrl.Text))
            {
                ResultTextBox.Text = "No/empty URL for the API";
                return true;
            }

            return false;
        }

        /// <summary>
        /// Displays the StatusCode and Content of a RestResponse object
        /// </summary>
        /// <param name="ResultTextBox"></param>
        /// <param name="response"></param>
        private void SetResultTextBox(TextBox ResultTextBox, RestResponse response)
        {
            string errorMessage = "";
            if (!string.IsNullOrEmpty(response.ErrorMessage))
            {
                errorMessage = $"{Environment.NewLine}Error message: {response.ErrorMessage}";
            }

            string timeOut = "";
            if (response.ResponseStatus == ResponseStatus.TimedOut)
            {
                timeOut = $"{Environment.NewLine}Response TimeOut: {response.ErrorMessage}";
            }

            // Display the result
            ResultTextBox.Text = $@"StatusCode: {response.StatusCode}{errorMessage}{timeOut}
Content: 
{response.Content}

";
        }

        /// <summary>
        /// Displays the StatusCode and Content of a RestResponse object
        /// </summary>
        /// <param name="ResultTextBox"></param>
        /// <param name="response"></param>
        private void AppendResultTextBox(TextBox ResultTextBox, RestResponse response)
        {
            string errorMessage = "";
            if (!string.IsNullOrEmpty(response.ErrorMessage))
            {
                errorMessage = $"{Environment.NewLine}Error message: {response.ErrorMessage}";
            }

            string timeOut = "";
            if (response.ResponseStatus == ResponseStatus.TimedOut)
            {
                timeOut = $"{Environment.NewLine}Response TimeOut: {response.ErrorMessage}";
            }

            // Display the result
            ResultTextBox.Text += $@"StatusCode: {response.StatusCode}{errorMessage}{timeOut}
Content: 
{response.Content}

";
        }

        #endregion Helper methods

        private void cboUsers_AuthenticateBuiltInUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            string buildInUser = cboUsers_AuthenticateBuiltInUser.Text;
            switch (buildInUser)
            {
                case "KC Administrator":
                    txtUsers_Authenticate_UserName.Text = "kcadmin";
                    txtUsers_Authenticate_Password.Text = "VdzjPY8!zKV9d(Tu";
                    break;
                case "KC Dispatcher":
                    txtUsers_Authenticate_UserName.Text = "kcdispatcher";
                    txtUsers_Authenticate_Password.Text = "zGX3Pws@Y8Sh$6c2";
                    break;
                case "KC Engine user":
                    txtUsers_Authenticate_UserName.Text = "kcengineuser";
                    txtUsers_Authenticate_Password.Text = "m5zDABQ@)E7oFMxR";
                    break;
                case "KC Editor user":
                    txtUsers_Authenticate_UserName.Text = "kceditoruser";
                    txtUsers_Authenticate_Password.Text = "(g6cc$Qn6#q2mCk2";
                    break;
                case "KC Template Library":
                    txtUsers_Authenticate_UserName.Text = "kctemplatelibrary";
                    txtUsers_Authenticate_Password.Text = "kCv4HM$v8vC*fwWZ";
                    break;
                case "KC Customer":
                    txtUsers_Authenticate_UserName.Text = "kccustomer";
                    txtUsers_Authenticate_Password.Text = "g7kp(bwm!v5EipGF";
                    break;
                case "Contimeta":
                    txtUsers_Authenticate_UserName.Text = "Contimeta";
                    txtUsers_Authenticate_Password.Text = "u5Ud9@sgdv3^p*jh";
                    break;
                case "user":
                    txtUsers_Authenticate_UserName.Text = "user";
                    txtUsers_Authenticate_Password.Text = "Welcome123";
                    break;
            }
        }

        private void btnTask_Add_File_Click(object sender, EventArgs e)
        {
            openFileDialog1.AddExtension = true;
            openFileDialog1.DefaultExt = ".pdf";
            DialogResult result = openFileDialog1.ShowDialog();
            if (result == DialogResult.OK)
            {
                txtTask_Add_File.Text = openFileDialog1.FileName;
                txtTask_Add_FileName.Text = Path.GetFileName(openFileDialog1.FileName);
            }
        }

        private void btnTask_Add_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtTask_Add_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Validate input
            //if (string.IsNullOrWhiteSpace(txtTask_Add_File.Text)) throw new Exception("No file selected");
            if (!string.IsNullOrWhiteSpace(txtTask_Add_File.Text) && Path.GetExtension(txtTask_Add_File.Text).ToLower() != ".pdf") throw new Exception("Choose a pdf file");

            string fileName = txtTask_Add_FileName.Text;
            string filePath = txtTask_Add_File.Text;
            string customerGuid = txtTask_Add_CustomerID.Text;
            Guid customerID = Guid.Empty;
            Guid.TryParse(customerGuid, out customerID);
            int processID = txtTask_Add_ProcessID.Text.ConvertToInt32();
            string classificationID = txtTask_Add_ClassificationID.Text;
            string poRegEx = txtTask_Add_PORegEx.Text;
            string projectnrRegEx = txtTask_Add_ProjectNrRegEx.Text;
            string contractnrRegEx = txtTask_Add_ContractNrRegEx.Text;
            string customRegEx1 = txtTask_Add_CustomRegEx1.Text;
            string customRegEx2 = txtTask_Add_CustomRegEx2.Text;
            string customRegEx3 = txtTask_Add_CustomRegEx3.Text;
            string vat = txtTask_Add_VAT.Text;
            string iban = txtTask_Add_IBAN.Text;
            string name = txtTask_Add_TaskName.Text;
            string administration = txtTask_Add_Administration.Text;
            string emailAddress = txtTask_Add_EmailAddress.Text;
            bool isActive = chkIsActive.Checked;
            bool isLive = chkIsLive.Checked;
            string customerSpecific = txtTask_Add_CustomerSpecific.Text;

            // Load file
            string fileHash = "";
            byte[] pdfBytes = new byte[] { };
            if (!string.IsNullOrEmpty(filePath))
            {
                pdfBytes = File.ReadAllBytes(filePath);
                //byte[] pdfBytes = File.ReadAllBytes(filePath);

                // Calculate the file hash
                using (MD5 md5 = MD5.Create())
                {
                    using (MemoryStream stream = new MemoryStream(pdfBytes))
                    {
                        byte[] hash = md5.ComputeHash(stream);
                        fileHash = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                    }
                }
            }

            // Send the request
            RestResponse response = _robotAPIConnector.Task.AddTask(new TaskAddDto
            {
                PDF = pdfBytes,
                FileName = fileName,
                CustomerID = customerID,
                ProcessID = processID,
                Name = name,
                IBAN = iban,
                VAT = vat,
                PORegex = poRegEx,
                ProjectNrRegex = projectnrRegEx,
                ContractNrRegex = contractnrRegEx,
                CustomRegex1 = customRegEx1,
                CustomRegex2 = customRegEx2,
                CustomRegex3 = customRegEx3,
                Administration = administration,
                EmailAddress = emailAddress,
                IsActive = isActive,
                IsLive = isLive,
                FileHash = fileHash,
                CustomerSpecific = customerSpecific,
            });

            //// Deserialize using anonymous type
            //var definition = new
            //{
            //    message = ""
            //};
            //var deserializer = JsonConvert.DeserializeAnonymousType(response.Content, definition);
            //string errMsg = deserializer.message;

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void btnTask_Add_DirectDBInsert_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtTask_Add_Result;

            // Validate input
            //if (string.IsNullOrWhiteSpace(txtTask_Add_File.Text)) throw new Exception("No file selected");
            if (!string.IsNullOrWhiteSpace(txtTask_Add_File.Text) && Path.GetExtension(txtTask_Add_File.Text).ToLower() != ".pdf") throw new Exception("Choose a pdf file");

            string fileName = txtTask_Add_FileName.Text;
            string filePath = txtTask_Add_File.Text;
            string customerGuid = txtTask_Add_CustomerID.Text;
            Guid customerID = Guid.Empty;
            Guid.TryParse(customerGuid, out customerID);
            int processID = txtTask_Add_ProcessID.Text.ConvertToInt32();
            string classificationID = txtTask_Add_ClassificationID.Text;
            string poRegEx = txtTask_Add_PORegEx.Text;
            string projectnrRegEx = txtTask_Add_ProjectNrRegEx.Text;
            string contractnrRegEx = txtTask_Add_ContractNrRegEx.Text;
            string customRegEx1 = txtTask_Add_CustomRegEx1.Text;
            string customRegEx2 = txtTask_Add_CustomRegEx2.Text;
            string customRegEx3 = txtTask_Add_CustomRegEx3.Text;
            string vat = txtTask_Add_VAT.Text;
            string iban = txtTask_Add_IBAN.Text;
            string name = txtTask_Add_TaskName.Text;
            string administration = txtTask_Add_Administration.Text;
            string emailAddress = txtTask_Add_EmailAddress.Text;
            bool isActive = chkIsActive.Checked;
            bool isLive = chkIsLive.Checked;
            string customerSpecific = txtTask_Add_CustomerSpecific.Text;

            // Load file
            string fileHash = "";
            byte[] pdfBytes = new byte[] { };
            if (!string.IsNullOrEmpty(filePath))
            {
                pdfBytes = File.ReadAllBytes(filePath);
                //byte[] pdfBytes = File.ReadAllBytes(filePath);

                // Calculate the file hash
                using (MD5 md5 = MD5.Create())
                {
                    using (MemoryStream stream = new MemoryStream(pdfBytes))
                    {
                        byte[] hash = md5.ComputeHash(stream);
                        fileHash = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                    }
                }
            }

            // Do some checks
            txtResult.Clear();
            if (string.IsNullOrEmpty(iban)) txtResult.AppendText("IBAN cannot be empty" + Environment.NewLine);
            if (string.IsNullOrEmpty(vat)) txtResult.AppendText("VAT cannot be empty" + Environment.NewLine);
            if (string.IsNullOrEmpty(poRegEx)) txtResult.AppendText("PORegEx cannot be empty" + Environment.NewLine);
            if (!string.IsNullOrWhiteSpace(txtResult.Text)) return;

            txtResult.AppendText("Adding task into the database" + Environment.NewLine);

            // Add the task in the database
            var taskAddDto = new TaskAddDto
            {
                PDF = pdfBytes,
                FileName = fileName,
                CustomerID = customerID,
                ProcessID = processID,
                Name = name,
                IBAN = iban,
                VAT = vat,
                PORegex = poRegEx,
                ProjectNrRegex = projectnrRegEx,
                ContractNrRegex = contractnrRegEx,
                CustomRegex1 = customRegEx1,
                CustomRegex2 = customRegEx2,
                CustomRegex3 = customRegEx3,
                Administration = administration,
                EmailAddress = emailAddress,
                IsActive = isActive,
                IsLive = isLive,
                FileHash = fileHash,
                CustomerSpecific = customerSpecific,
            };
            int taskID = _databaseHelper.AddTask(taskAddDto);

            // Add the first tasttrail
            _databaseHelper.AddFirstTaskTrail(taskID);

            // Display the result
            txtResult.AppendText($"Added Task {taskID}");
        }

        private void btnTask_GetByID_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtTask_GetByID_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Task ID
            int taskId = txtTask_GetByID_TaskID.Text.ConvertToInt32();

            // Send the request
            RestResponse response = _robotAPIConnector.Task.GetById(taskId);

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void btnTask_ListOpen_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtTask_ListOpen_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Send the request
            RestResponse response = _robotAPIConnector.Task.GetListOpen();

            // Display the result
            SetResultTextBox(txtResult, response);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                List<int> taskIdList = JsonConvert.DeserializeObject<List<int>>(response.Content);
                DataTable dtTaskIdList = taskIdList.ToDataTable<int>();
                dgvTask_ListOpen_Result.DataSource = dtTaskIdList;
            }
            else
            {
                dgvTask_ListOpen_Result.DataSource = new DataTable();
            }
        }

        private void btnTask_ListFinished_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtTask_ListFinished_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Send the request
            RestResponse response = _robotAPIConnector.Task.GetListFinished();

            // Display the result
            SetResultTextBox(txtResult, response);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                List<int> taskIdList = JsonConvert.DeserializeObject<List<int>>(response.Content);
                DataTable dtTaskIdList = taskIdList.ToDataTable<int>();
                dgvTask_ListFinished_Result.DataSource = dtTaskIdList;
            }
            else
            {
                dgvTask_ListFinished_Result.DataSource = new DataTable();
            }
        }

        private void btnTask_Remove_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtTask_Remove_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Parameters
            int taskId = txtTask_Remove_TaskID.Text.ConvertToInt32();

            // Send the request
            RestResponse response = _robotAPIConnector.Task.Delete(taskId);

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void btnTask_GetTaskXml_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtTask_GetTaskXml_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Task ID
            int taskId = txtTask_GetTaskXml_TaskID.Text.ConvertToInt32();

            // Send the request
            RestResponse response = _robotAPIConnector.Task.GetTaskXml(taskId);

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void btnTask_SetAsRetrieved_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtTask_SetAsRetrieved_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Task ID
            int id = txtTask_SetAsRetrieved_TaskID.Text.ConvertToInt32();

            // Send the request
            RestResponse response = _robotAPIConnector.Task.SetAsRetrievedByClient(id);

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void btnTask_GetTask_SavePdf_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtTask_GetByID_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Task ID
            int taskId = txtTask_GetByID_TaskID.Text.ConvertToInt32();

            // Send the request
            RestResponse response = _robotAPIConnector.Task.GetById(taskId);

            TaskDto dto = JsonConvert.DeserializeObject<TaskDto>(response.Content);

            File.WriteAllBytes($@"C:\Temp\{dto.Id}.pdf", dto.PDF);
        }

        private void btnChange_GetById_SendRequest_Click(object sender, EventArgs e)
        {
            //TextBox txtResult = txtChange_GetById_Result;
            //if (IsApiUrlEmpty(txtResult)) return;

            //// TemplateId and ChangeType
            //int id = txtChange_GetById_ID.Text.ConvertToInt32();

            //// Send the request
            //RestResponse response = _robotAPIConnector.DataChange.GetById(id);

            //// Display the result
            //SetResultTextBox(txtResult, response);

            TextBox txtResult = txtChange_GetById_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // ChangeId
            int id = txtChange_GetById_ID.Text.ConvertToInt32();

            // Send the request
            RestResponse response = _robotAPIConnector.DataChange.GetDataByChangeId(id);

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void btnChange_Update_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtChange_Update_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // ChangeId and ChangeType
            int changeId = txtChange_Update_ChangeId.Text.ConvertToInt32();
            string changeType = cboChange_Update_ChangeType.Text;

            // Send the request
            RestResponse response = _robotAPIConnector.DataChange.Update(new ChangeUpdateDto
            {
                changeType = changeType
            });

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void btnChange_GetList_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtChange_GetList_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // ChangeId
            int changeId = txtChange_GetList_ChangeId.Text.ConvertToInt32();

            RestResponse response = _robotAPIConnector.DataChange.GetList(changeId);

            // Display the result
            SetResultTextBox(txtResult, response);
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                List<ChangeListResultDto> ChangeList = JsonConvert.DeserializeObject<List<ChangeListResultDto>>(response.Content);
                DataTable dtChanges = ChangeList.ToDataTable<ChangeListResultDto>();
                dgvChange_GetList_Result.DataSource = dtChanges;
            }
            else
            {
                dgvChange_GetList_Result.DataSource = new DataTable();
            }
        }

        private void btnDataChange_Create_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtDataChange_Create_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Get the input values
            string tableName = txtDataChange_Create_TableName.Text;
            string keyColumn = txtDataChange_Create_KeyColumn.Text;
            string keyValue = txtDataChange_Create_KeyValue.Text;
            string changeType = cboDataChange_Create_ChangeType.Text;

            // Send the request
            RestResponse response = _robotAPIConnector.DataChange.CreateNew(new ChangeCreateDto
            {
                TableName = tableName,
                KeyColumn = keyColumn,
                KeyValue = keyValue,
                ChangeType = changeType
            });

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void btnTask_GetByID_Simple_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtTask_GetByID_Simple_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Task ID
            int taskId = txtTask_GetByID_Simple_TaskID.Text.ConvertToInt32();

            // Send the request
            RestResponse response = _robotAPIConnector.Task.GetByIdSimple(taskId);

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void btnDataChange_AddLocalChange_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtDataChange_AddLocalChange_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Get the input values
            string localID = txtDataChange_AddLocalChange_LocalID.Text;
            string tableName = txtDataChange_AddLocalChange_TableName.Text;
            string changeTypeString = cboDataChange_AddLocalChange_ChangeType.Text;
            string data = txtDataChange_AddLocalChange_Data.Text;

            int changeType = 0;
            if (changeTypeString.Equals("New", StringComparison.InvariantCultureIgnoreCase)) changeType = 0;
            if (changeTypeString.Equals("Updated", StringComparison.InvariantCultureIgnoreCase)) changeType = 1;
            if (changeTypeString.Equals("Deleted", StringComparison.InvariantCultureIgnoreCase)) changeType = 2;

            Guid parsedLocalID = Guid.Empty;
            bool isValidLocalID = Guid.TryParse(localID, out parsedLocalID);
            if (!isValidLocalID)
            {
                txtResult.Text = "Invalid LocalID";
                return;
            }

            // Send the request
            RestResponse response = _robotAPIConnector.DataChange.AddLocalChange(new AddLocalChangeDto
            {
                LocalID = parsedLocalID,
                TableName = tableName,
                ChangeType = Convert.ToInt32(changeType),
                Data = data
            });

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Create the ToolTip and associate with the Form container.
            ToolTip toolTip1 = new ToolTip();

            // Set up the delays for the ToolTip.
            toolTip1.AutoPopDelay = 5000;
            toolTip1.InitialDelay = 1000;
            toolTip1.ReshowDelay = 500;
            // Force the ToolTip text to be displayed whether or not the form is active.
            toolTip1.ShowAlways = true;

            // Set up the ToolTip text for the Button and Checkbox.
            toolTip1.SetToolTip(this.chkIsActive, $"Is the customer active or not?{Environment.NewLine}If not active, then the XML returned will state that the document will not be processed. The document can still be used for building up the library.");
            toolTip1.SetToolTip(this.chkIsLive, $"Is the customer live or not?{Environment.NewLine}If not live, then the XML returned will state that the document will be processed and used to build up the library.");

            // Remove tab from DataChanges tabcontrol - method not used and not needed right now
            tabControl4.TabPages.RemoveByKey("tabChange_Update");
        }

        private void btnTask_CheckHash_File_Click(object sender, EventArgs e)
        {
            openFileDialog1.AddExtension = true;
            openFileDialog1.DefaultExt = ".pdf";
            DialogResult result = openFileDialog1.ShowDialog();
            if (result == DialogResult.OK)
            {
                txtTask_CheckHash_File.Text = openFileDialog1.FileName;
                txtTask_CheckHash_FileName.Text = Path.GetFileName(openFileDialog1.FileName);

                // Calculate the file hash
                string fileHash = "";
                using (MD5 md5 = MD5.Create())
                {
                    using (var stream = File.OpenRead(openFileDialog1.FileName))
                    {
                        byte[] hash = md5.ComputeHash(stream);
                        fileHash = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                    }
                }
                txtTask_CheckHash_Hash.Text = fileHash;
            }
        }

        private void btnTask_CheckHash_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtTask_CheckHash_Result;

            // Calculate the file hash
            string fileHash = "";
            using (MD5 md5 = MD5.Create())
            {
                using (var stream = File.OpenRead(openFileDialog1.FileName))
                {
                    byte[] hash = md5.ComputeHash(stream);
                    fileHash = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                }
            }

            // Send the request
            RestResponse response = _robotAPIConnector.Task.CheckHash(new TaskCheckFileHashDto
            {
                FileHash = fileHash,
            });

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void btnTask_GetTaskResultXml_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtTask_GetTaskXml_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Task ID
            int taskId = txtTask_GetTaskXml_TaskID.Text.ConvertToInt32();

            // Send the request
            RestResponse response = _robotAPIConnector.Task.GetTaskResultXml(taskId);

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void btnTask_GetTaskInternalXml_SendRequest_Click_1(object sender, EventArgs e)
        {
            TextBox txtResult = txtTask_GetTaskXml_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Task ID
            int taskId = txtTask_GetTaskXml_TaskID.Text.ConvertToInt32();

            // Send the request
            RestResponse response = _robotAPIConnector.Task.GetTaskInternalXml(taskId);

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void llRegExTester_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("http://regexstorm.net/tester");
        }

        private void btnUsers_ResetPassword_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtUsers_ResetPassword_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Send the request
            RestResponse response = _robotAPIConnector.Users.ChangePassword(new UserDto
            {
                username = txtUsers_ResetPassword_Username.Text,
                password = txtUsers_ResetPassword_Password.Text,
            });

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void btnReports_GetList_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtReports_GetList_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Send the request
            RestResponse response = _robotAPIConnector.Report.GetList();

            // Display the result
            SetResultTextBox(txtResult, response);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                List<ReportListDto> ReportList = JsonConvert.DeserializeObject<List<ReportListDto>>(response.Content);
                DataTable dtReports = ReportList.ToDataTable<ReportListDto>();
                dgvReports_GetList_Result.DataSource = dtReports;

                //string dtJson = JsonConvert.SerializeObject(dtReports);
            }
            else
            {
                dgvUsers_GetList_Result.DataSource = new DataTable();
            }
        }

        private void btnReports_GetByID_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtReports_GetByID_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Get the reportID
            int reportId = -1;
            bool reportIdParsable = int.TryParse(txtReports_GetByID_ReportID.Text, out reportId);
            if (!reportIdParsable)
            {
                MessageBox.Show("Not a valid report ID!");
                return;
            }

            // Get the arguments
            string arg01 = txtReports_GetByID_ARG01.Text;
            string arg02 = txtReports_GetByID_ARG02.Text;
            string arg03 = txtReports_GetByID_ARG03.Text;
            string arg04 = txtReports_GetByID_ARG04.Text;
            string arg05 = txtReports_GetByID_ARG05.Text;

            // Send the request
            RestResponse response = _robotAPIConnector.Report.GetByID(new GetReportDto
            {
                ReportId = reportId,
                ARG01 = arg01,
                ARG02 = arg02,
                ARG03 = arg03,
                ARG04 = arg04,
                ARG05 = arg05,
            });

            // Display the result
            SetResultTextBox(txtResult, response);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                DataSet dataSet = JsonConvert.DeserializeObject<DataSet>(response.Content);

                // Remove all existing tabpages containing report results
                tcReports_GetReportByID_Result.TabPages.Clear();

                // Dynamically add a tab per table
                foreach (DataTable table in dataSet.Tables)
                {
                    // Create the tab
                    TabPage tab = new TabPage
                    {
                        Name = $"tabReportResult{tcReports_GetReportByID_Result.TabPages.Count}",
                        Text = table.TableName,
                    };

                    // Create the gridview to add the data to
                    DataGridView dgvResult = new DataGridView
                    {
                        Name = $"dgvReportResult{tcReports_GetReportByID_Result.TabPages.Count}",
                        Width = tcReports_GetReportByID_Result.Width - 13,
                        Height = tcReports_GetReportByID_Result.Height - 34,
                        Location = new System.Drawing.Point(2, 5),
                        ScrollBars = ScrollBars.Both,
                        DataSource = table
                    };

                    // Add the gridview to the tab
                    tab.Controls.Add(dgvResult);

                    // Add the tab to the tabcontrol
                    tcReports_GetReportByID_Result.TabPages.Add(tab);
                }
            }
            else
            {
                // Remove all existing tabpages containing report results
                tcReports_GetReportByID_Result.TabPages.Clear();

                // Create the tab
                TabPage tab = new TabPage
                {
                    Name = $"tabReportResult0",
                    Text = "table",
                };

                // Create the gridview to add the data to
                DataGridView dgvResult = new DataGridView
                {
                    Name = $"dgvReportResult0",
                    Width = tcReports_GetReportByID_Result.Width - 13,
                    Height = tcReports_GetReportByID_Result.Height - 34,
                    Location = new System.Drawing.Point(2, 5),
                    ScrollBars = ScrollBars.None,
                    DataSource = new DataTable() // Empty table: no result
                };

                // Add the gridview to the tab
                tab.Controls.Add(dgvResult);

                // Add the tab to the tabcontrol
                tcReports_GetReportByID_Result.TabPages.Add(tab);
            }
        }

        private void btnChecks_ListAll_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtChecks_ListAll_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Send the request
            RestResponse response = _robotAPIConnector.Checks.GetListAll();

            // Display the result
            SetResultTextBox(txtResult, response);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                DataTable dtList = (DataTable)JsonConvert.DeserializeObject(response.Content, (typeof(DataTable)));
                dtList.RenameColumn("name", "Name");
                dtList.RenameColumn("isAllowedToSubmitConfigRequests", "Is allowed to submit config requests?");
                AutoSizeGridView(dgvChecks_ListAll_Result, dtList);
            }
            else
            {
                dgvChecks_ListAll_Result.DataSource = new DataTable();
            }
        }

        private void btnChecks_ListAllowed_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtChecks_ListAllowed_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Send the request
            RestResponse response = _robotAPIConnector.Checks.GetListAllowed(new CheckDto { CheckType = CheckType.AllowedToSubmitConfigRequests });

            // Display the result
            SetResultTextBox(txtResult, response);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                DataTable dtList = (DataTable)JsonConvert.DeserializeObject(response.Content, (typeof(DataTable)));
                dtList.RenameColumn("name", "Name");
                dtList.RenameColumn("isAllowedToSubmitConfigRequests", "Is allowed to submit config requests?");
                AutoSizeGridView(dgvChecks_ListAllowed_Result, dtList);
            }
            else
            {
                dgvChecks_ListAllowed_Result.DataSource = new DataTable();
            }
        }

        private void btnChecks_GetIsAllowed_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtChecks_GetIsAllowed_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Check if Name was set
            if (string.IsNullOrEmpty(txtChecks_GetIsAllowed_Name.Text))
            {
                txtResult.Text = "No name entered.";
                return;
            }

            // Get the values for the WebAPI method
            string name = txtChecks_GetIsAllowed_Name.Text;
            CheckType checkType = CheckType.None;
            Enum.TryParse(cboChecks_SetIsAllowed_CheckType.SelectedValue.ToString(), out checkType);

            // Send the request
            RestResponse response = _robotAPIConnector.Checks.GetIsAllowed(new CheckDto { Name = name, CheckType = checkType });

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void btnChecks_SetIsAllowed_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtChecks_SetIsAllowed_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Check if Name was set
            if (string.IsNullOrEmpty(txtChecks_SetIsAllowed_Name.Text))
            {
                txtResult.Text = "No name entered.";
                return;
            }

            // Get the values for the WebAPI method
            string name = txtChecks_SetIsAllowed_Name.Text;
            bool allowed = chkChecks_SetIsAllowed_Allowed.Checked;
            CheckType checkType = CheckType.None;
            Enum.TryParse(cboChecks_SetIsAllowed_CheckType.SelectedValue.ToString(), out checkType);

            // Send the request
            RestResponse response = _robotAPIConnector.Checks.SetIsAllowed(new CheckDto { Name = name, CheckType = checkType, Allowed = allowed });

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void AutoSizeGridView(DataGridView gridView, DataTable dataTable)
        {
            gridView.DataSource = dataTable;

            // Set autosize mode
            for (int i = 0; i < gridView.Columns.Count - 1; i++)
            {
                gridView.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            if (gridView.Columns.Count >= 1)
            {
                gridView.Columns[gridView.Columns.Count - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            // Datagrid has calculated it's widths so we can store them
            for (int i = 0; i <= gridView.Columns.Count - 1; i++)
            {
                //store autosized widths
                int colw = gridView.Columns[i].Width;
                if (colw > 400) colw = 400; // Fix for very long content... you can still resize manually
                //remove autosizing
                gridView.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                //set width to calculated by autosize
                gridView.Columns[i].Width = colw;
            }
        }

        private void btnAITask_TableRecognProcessPdf_File_Click(object sender, EventArgs e)
        {
            openFileDialog1.AddExtension = true;
            openFileDialog1.DefaultExt = ".pdf";
            DialogResult result = openFileDialog1.ShowDialog();
            if (result == DialogResult.OK)
            {
                txtAITask_TableRecognProcessPdf_File.Text = openFileDialog1.FileName;
            }
        }

        private void btnAITask_TableRecognProcessPdf_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtAITask_TableRecognProcessPdf_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Validate input
            if (string.IsNullOrWhiteSpace(txtAITask_TableRecognProcessPdf_File.Text)) throw new Exception("No file selected");
            if (!string.IsNullOrWhiteSpace(txtAITask_TableRecognProcessPdf_File.Text) && Path.GetExtension(txtAITask_TableRecognProcessPdf_File.Text).ToLower() != ".pdf") throw new Exception("Choose a pdf file");

            string filePath = txtAITask_TableRecognProcessPdf_File.Text;
            bool header = chkAITask_TableRecognProcessPdf_Header.Checked;
            string selections = txtAITask_TableRecognProcessPdf_Selections.Text;
            string exclusions = txtAITask_TableRecognProcessPdf_Exclusions.Text;

            // Load file
            byte[] pdfBytes = File.ReadAllBytes(filePath);
            string fileName = Path.GetFileName(filePath);

            // Send the request
            RestResponse response = _robotAPIConnector.AITasks.ProcessPdf(new AITaskProcessPdfDto
            {
                bytes = pdfBytes,
                fileName = fileName,
                header = header,
                selections = selections,
                exclusions = exclusions,
            });

            //// Deserialize using anonymous type
            //var definition = new
            //{
            //    message = ""
            //};
            //var deserializer = JsonConvert.DeserializeAnonymousType(response.Content, definition);
            //string errMsg = deserializer.message;

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void btnAITask_TableRecognStatus_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtAITask_TableRecognStatus_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            string key = txtAITask_TableRecognStatus_Key.Text;

            // Send the request
            RestResponse response = _robotAPIConnector.AITasks.GetStatus(key: key);

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void btnAITask_TableRecognData_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtAITask_TableRecognData_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            string key = txtAITask_TableRecognData_Key.Text;

            // Send the request
            RestResponse response = _robotAPIConnector.AITasks.GetData(key: key);

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void btnAITask_CredRecognProcessPdf_File_Click(object sender, EventArgs e)
        {
            openFileDialog1.AddExtension = true;
            openFileDialog1.DefaultExt = ".pdf";
            DialogResult result = openFileDialog1.ShowDialog();
            if (result == DialogResult.OK)
            {
                txtAITask_CredRecognProcessPdf_File.Text = openFileDialog1.FileName;
            }
        }

        private void btnAITask_CredRecognProcessPdf_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtAITask_CredRecognProcessPdf_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            String filePath = txtAITask_CredRecognProcessPdf_File.Text;

            // Send the request
            RestResponse response = _robotAPIConnector.AITasks.RecognizeCreditor(filePath);

            // Display the result
            SetResultTextBox(txtResult, response);

            // Get data from the response JSON
            // Creditor not recognized:  {"response":0,"company":0}
            // Creditor recognized:      {"response":1,"company":["ISERO",0.56]}
            dynamic responseObj = JsonConvert.DeserializeObject<dynamic>(response.Content);
            var companyObj = responseObj.company;
            string name = "";
            decimal rating = 0;
            if (responseObj.response != 0)
            {
                name = companyObj[0];
                rating = companyObj[1];
            }
        }

        private void btnAITask_CredRecognProcessPdfBytes_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtAITask_CredRecognProcessPdf_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            String filePath = txtAITask_CredRecognProcessPdf_File.Text;

            byte[] bytes = File.ReadAllBytes(filePath);

            // Send the request
            RestResponse response = _robotAPIConnector.AITasks.RecognizeCreditor(bytes, Path.GetFileName(filePath));

            // Display the result
            SetResultTextBox(txtResult, response);

            // Get data from the response JSON
            // Creditor not recognized:  {"response":0,"company":0}
            // Creditor recognized:      {"response":1,"company":["ISERO",0.56]}
            dynamic responseObj = JsonConvert.DeserializeObject<dynamic>(response.Content);
            var companyObj = responseObj.company;
            string name = "";
            decimal rating = 0;
            if (responseObj.response != 0)
            {
                name = companyObj[0];
                rating = companyObj[1];
            }
        }
        private void btnAITask_CredRecognSave_File_Click(object sender, EventArgs e)
        {
            openFileDialog1.AddExtension = true;
            openFileDialog1.DefaultExt = ".pdf";
            DialogResult result = openFileDialog1.ShowDialog();
            if (result == DialogResult.OK)
            {
                txtAITask_CredRecognSave_File.Text = openFileDialog1.FileName;
            }
        }

        private void btnAITask_CredRecognSave_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtAITask_TableRecognProcessPdf_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Validate input
            if (!string.IsNullOrWhiteSpace(txtAITask_CredRecognSave_File.Text) && Path.GetExtension(txtAITask_TableRecognProcessPdf_File.Text).ToLower() != ".pdf") throw new Exception("Choose a pdf file");

            string filePath = txtAITask_CredRecognSave_File.Text;
            string creditorName = txtAITask_CredRecognSave_CreditorName.Text;
            string selections = txtAITask_CredRecognSave_Selections.Text;
            string exclusions = txtAITask_CredRecognSave_Exclusions.Text;

            // Send the request
            RestResponse response = _robotAPIConnector.AITasks.SaveCreditor(new AISaveCreditorDataDto
            {
                filepath = filePath,
                company = creditorName,
                selections = selections,
                exclusions = exclusions,
            });

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void btnAITask_HelloWorld_SendRequest_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtAITask_HelloWorld_Result;
            if (IsApiUrlEmpty(txtResult)) return;

            // Send the request
            RestResponse response = _robotAPIConnector.AITasks.HelloWorld();

            // Display the result
            SetResultTextBox(txtResult, response);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _robotAPIConnector = new GlyderRobotAPIConnector("https://localhost:7288/");

            String filePath = txtAITask_CredRecognProcessPdf_File.Text;
            byte[] bytes = File.ReadAllBytes(filePath);

            // Send the request
            RestResponse response = _robotAPIConnector.AITasks.Upload(bytes, Path.GetFileName(filePath));
        }

        private void btnTasks_Add_FromDirectory_Path_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                txtTasks_Add_FromDirectory_Path.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void btnTasks_Add_FromDirectory_AddTasks_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtTasks_Add_FromDirectory_Result;
            txtResult.Clear();
            if (IsApiUrlEmpty(txtResult)) return;

            // Validate input
            if (string.IsNullOrWhiteSpace(txtTasks_Add_FromDirectory_Path.Text))
            {
                MessageBox.Show("No directory chosen");
                return;
            }
            if (!Directory.Exists(txtTasks_Add_FromDirectory_Path.Text))
            {
                MessageBox.Show("Invalid directory");
                return;
            }

            List<string> pdfFiles = Directory.EnumerateFiles(txtTasks_Add_FromDirectory_Path.Text, "*.pdf").ToList();
            if (!pdfFiles.Any())
            {
                MessageBox.Show("No PDF files in folder");
                return;
            }

            foreach (string filePath in pdfFiles)
            {
                string fileName = Path.GetFileName(filePath);
                string customerGuid = txtTasks_Add_FromDirectory_CustomerGuid.Text;
                Guid customerID = Guid.Empty;
                Guid.TryParse(customerGuid, out customerID);
                int processID = txtTasks_Add_FromDirectory_ProcessID.Text.ConvertToInt32();
                string classificationID = txtTasks_Add_FromDirectory_ClassificationID.Text;
                string poRegEx = txtTasks_Add_FromDirectory_PORegEx.Text;
                string projectnrRegEx = txtTasks_Add_FromDirectory_ProjectNrRegEx.Text;
                string contractnrRegEx = txtTasks_Add_FromDirectory_ContractNrRegEx.Text;
                string customRegEx1 = txtTasks_Add_FromDirectory_CustomRegEx1.Text;
                string customRegEx2 = txtTasks_Add_FromDirectory_CustomRegEx2.Text;
                string customRegEx3 = txtTasks_Add_FromDirectory_CustomRegEx3.Text;
                string vat = txtTasks_Add_FromDirectory_VAT.Text;
                string iban = txtTasks_Add_FromDirectory_IBAN.Text;
                string name = txtTasks_Add_FromDirectory_TaskName.Text;
                string administration = txtTasks_Add_FromDirectory_Administration.Text;
                string emailAddress = txtTasks_Add_FromDirectory_EmailAddress.Text;
                bool isActive = chkTasks_Add_FromDirectory_IsActive.Checked;
                bool isLive = chkTasks_Add_FromDirectory_IsLive.Checked;
                string customerSpecific = txtTasks_Add_FromDirectory_CustomerSpecific.Text;

                // Load file
                string fileHash = "";
                byte[] pdfBytes = new byte[] { };
                if (!string.IsNullOrEmpty(filePath))
                {
                    pdfBytes = File.ReadAllBytes(filePath);
                    //byte[] pdfBytes = File.ReadAllBytes(filePath);

                    // Calculate the file hash
                    using (MD5 md5 = MD5.Create())
                    {
                        using (MemoryStream stream = new MemoryStream(pdfBytes))
                        {
                            byte[] hash = md5.ComputeHash(stream);
                            fileHash = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                        }
                    }
                }

                // Send the request
                RestResponse response = _robotAPIConnector.Task.AddTask(new TaskAddDto
                {
                    PDF = pdfBytes,
                    FileName = fileName,
                    CustomerID = customerID,
                    ProcessID = processID,
                    Name = name,
                    IBAN = iban,
                    VAT = vat,
                    PORegex = poRegEx,
                    ProjectNrRegex = projectnrRegEx,
                    ContractNrRegex = contractnrRegEx,
                    CustomRegex1 = customRegEx1,
                    CustomRegex2 = customRegEx2,
                    CustomRegex3 = customRegEx3,
                    Administration = administration,
                    EmailAddress = emailAddress,
                    IsActive = isActive,
                    IsLive = isLive,
                    FileHash = fileHash,
                    CustomerSpecific = customerSpecific,
                });

                //// Deserialize using anonymous type
                //var definition = new
                //{
                //    message = ""
                //};
                //var deserializer = JsonConvert.DeserializeAnonymousType(response.Content, definition);
                //string errMsg = deserializer.message;

                // Display the result
                AppendResultTextBox(txtResult, response);
            }
        }

        private void btnTasks_Add_FromDirectory_AddTasks_DirectDBInsert_Click(object sender, EventArgs e)
        {
            TextBox txtResult = txtTasks_Add_FromDirectory_Result;
            txtResult.Clear();

            // Validate input
            if (string.IsNullOrWhiteSpace(txtTasks_Add_FromDirectory_Path.Text))
            {
                MessageBox.Show("No directory chosen");
                return;
            }
            if (!Directory.Exists(txtTasks_Add_FromDirectory_Path.Text))
            {
                MessageBox.Show("Invalid directory");
                return;
            }

            List<string> pdfFiles = Directory.EnumerateFiles(txtTasks_Add_FromDirectory_Path.Text, "*.pdf").ToList();
            if (!pdfFiles.Any())
            {
                MessageBox.Show("No PDF files in folder");
                return;
            }

            // Do some checks
            txtResult.Clear();
            if (string.IsNullOrEmpty(txtTasks_Add_FromDirectory_IBAN.Text)) txtResult.AppendText("IBAN cannot be empty" + Environment.NewLine);
            if (string.IsNullOrEmpty(txtTasks_Add_FromDirectory_VAT.Text)) txtResult.AppendText("VAT cannot be empty" + Environment.NewLine);
            if (string.IsNullOrEmpty(txtTasks_Add_FromDirectory_PORegEx.Text)) txtResult.AppendText("PORegEx cannot be empty" + Environment.NewLine);
            if (!string.IsNullOrWhiteSpace(txtResult.Text)) return;

            txtResult.AppendText("Adding tasks into the database" + Environment.NewLine);

            foreach (string filePath in pdfFiles)
            {
                string fileName = Path.GetFileName(filePath);
                string customerGuid = txtTasks_Add_FromDirectory_CustomerGuid.Text;
                Guid customerID = Guid.Empty;
                Guid.TryParse(customerGuid, out customerID);
                int processID = txtTasks_Add_FromDirectory_ProcessID.Text.ConvertToInt32();
                string classificationID = txtTasks_Add_FromDirectory_ClassificationID.Text;
                string poRegEx = txtTasks_Add_FromDirectory_PORegEx.Text;
                string projectnrRegEx = txtTasks_Add_FromDirectory_ProjectNrRegEx.Text;
                string contractnrRegEx = txtTasks_Add_FromDirectory_ContractNrRegEx.Text;
                string customRegEx1 = txtTasks_Add_FromDirectory_CustomRegEx1.Text;
                string customRegEx2 = txtTasks_Add_FromDirectory_CustomRegEx2.Text;
                string customRegEx3 = txtTasks_Add_FromDirectory_CustomRegEx3.Text;
                string vat = txtTasks_Add_FromDirectory_VAT.Text;
                string iban = txtTasks_Add_FromDirectory_IBAN.Text;
                string name = txtTasks_Add_FromDirectory_TaskName.Text;
                string administration = txtTasks_Add_FromDirectory_Administration.Text;
                string emailAddress = txtTasks_Add_FromDirectory_EmailAddress.Text;
                bool isActive = chkTasks_Add_FromDirectory_IsActive.Checked;
                bool isLive = chkTasks_Add_FromDirectory_IsLive.Checked;
                string customerSpecific = txtTasks_Add_FromDirectory_CustomerSpecific.Text;

                // Load file
                string fileHash = "";
                byte[] pdfBytes = new byte[] { };
                if (!string.IsNullOrEmpty(filePath))
                {
                    pdfBytes = File.ReadAllBytes(filePath);
                    //byte[] pdfBytes = File.ReadAllBytes(filePath);

                    // Calculate the file hash
                    using (MD5 md5 = MD5.Create())
                    {
                        using (MemoryStream stream = new MemoryStream(pdfBytes))
                        {
                            byte[] hash = md5.ComputeHash(stream);
                            fileHash = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                        }
                    }
                }

                // Add the task in the database
                var taskAddDto = new TaskAddDto
                {
                    PDF = pdfBytes,
                    FileName = fileName,
                    CustomerID = customerID,
                    ProcessID = processID,
                    Name = name,
                    IBAN = iban,
                    VAT = vat,
                    PORegex = poRegEx,
                    ProjectNrRegex = projectnrRegEx,
                    ContractNrRegex = contractnrRegEx,
                    CustomRegex1 = customRegEx1,
                    CustomRegex2 = customRegEx2,
                    CustomRegex3 = customRegEx3,
                    Administration = administration,
                    EmailAddress = emailAddress,
                    IsActive = isActive,
                    IsLive = isLive,
                    FileHash = fileHash,
                    CustomerSpecific = customerSpecific,
                };

                int taskID = _databaseHelper.AddTask(taskAddDto);

                // Add the first tasttrail
                _databaseHelper.AddFirstTaskTrail(taskID);

                // Display the result
                txtResult.AppendText($"Added Task {taskID}{Environment.NewLine}");
            }
        }
    }
}
