import layout from "./layoutReducer";
import authReducer from "./authSlice";
import mailReducer from "./mailSlice";
import integrationsReducer from "./integrationsSlice";
import integrationStatusReducer from "./integrationStatusSlice";
import imapReducer from "./features/imap/imapSlice";
import gmailReducer from "./features/gmail/gmailSlice";
import outlookReducer from "./features/outlook/outlookSlice";
import settingsReducer from "./features/settings/settingsSlice";
import dashboardReducer from "./features/dashboard/dashboardSlice";
import organizationSettingsReducer from "./features/organizationSettings/organizationSettingsSlice";

const rootReducer = {
	layout,
	auth: authReducer,
	mail: mailReducer,
	integrations: integrationsReducer,
  integrationStatus: integrationStatusReducer,
  imap: imapReducer,
  gmail: gmailReducer,
  outlook: outlookReducer,
  settings: settingsReducer,
  dashboard: dashboardReducer,
  organizationSettings: organizationSettingsReducer,
};

export default rootReducer;
