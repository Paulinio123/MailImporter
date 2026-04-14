import { createSlice, PayloadAction } from "@reduxjs/toolkit";
import themeConfig from "@/configs/themeConfig";

type LayoutState = {
	isRTL: boolean;
	darkMode: boolean;
	isCollapsed: boolean;
	customizer: boolean;
	semiDarkMode: boolean;
	skin: string;
	contentWidth: string;
	type: string;
	menuHidden: boolean;
	navBarType: string;
	footerType: string;
	mobileMenu: boolean;
	isMonochrome: boolean;
};

const initialState: LayoutState = {
	isRTL: themeConfig.layout.isRTL,
	darkMode: themeConfig.layout.darkMode,
	isCollapsed: themeConfig.layout.isCollapsed,
	customizer: themeConfig.layout.customizer,
	semiDarkMode: themeConfig.layout.semiDarkMode,
	skin: themeConfig.layout.skin,
	contentWidth: themeConfig.layout.contentWidth,
	type: themeConfig.layout.type,
	menuHidden: themeConfig.layout.menu.isHidden,
	navBarType: themeConfig.layout.navBarType,
	footerType: themeConfig.layout.footerType,
	mobileMenu: themeConfig.layout.mobileMenu,
	isMonochrome: themeConfig.layout.isMonochrome,
};

export const layoutSlice = createSlice({
	name: "layout",
	initialState,
	reducers: {
		handleDarkMode: (state, action: PayloadAction<boolean>) => {
			state.darkMode = action.payload;
			if (typeof window !== "undefined") {
				window?.localStorage.setItem("darkMode", String(action.payload));
			}
		},
		handleSidebarCollapsed: (state, action: PayloadAction<boolean>) => {
			state.isCollapsed = action.payload;
			if (typeof window !== "undefined") {
				window?.localStorage.setItem("sidebarCollapsed", String(action.payload));
			}
		},
		handleCustomizer: (state, action: PayloadAction<boolean>) => {
			state.customizer = action.payload;
		},
		handleSemiDarkMode: (state, action: PayloadAction<boolean>) => {
			state.semiDarkMode = action.payload;
			if (typeof window !== "undefined") {
				window?.localStorage.setItem("semiDarkMode", String(action.payload));
			}
		},
		handleRtl: (state, action: PayloadAction<boolean>) => {
			state.isRTL = action.payload;
			if (typeof window !== "undefined") {
				window?.localStorage.setItem("direction", JSON.stringify(action.payload));
			}
		},
		handleSkin: (state, action: PayloadAction<string>) => {
			state.skin = action.payload;
			if (typeof window !== "undefined") {
				window?.localStorage.setItem("skin", JSON.stringify(action.payload));
			}
		},
		handleContentWidth: (state, action: PayloadAction<string>) => {
			state.contentWidth = action.payload;
		},
		handleType: (state, action: PayloadAction<string>) => {
			state.type = action.payload;
			if (typeof window !== "undefined") {
				window?.localStorage.setItem("type", JSON.stringify(action.payload));
			}
		},
		handleMenuHidden: (state, action: PayloadAction<boolean>) => {
			state.menuHidden = action.payload;
		},
		handleNavBarType: (state, action: PayloadAction<string>) => {
			state.navBarType = action.payload;
		},
		handleFooterType: (state, action: PayloadAction<string>) => {
			state.footerType = action.payload;
		},
		handleMobileMenu: (state, action: PayloadAction<boolean>) => {
			state.mobileMenu = action.payload;
		},
		handleMonoChrome: (state, action: PayloadAction<boolean>) => {
			state.isMonochrome = action.payload;
			if (typeof window !== "undefined") {
				window?.localStorage.setItem("monochrome", String(action.payload));
			}
		},
	},
});

export const {
	handleDarkMode,
	handleSidebarCollapsed,
	handleCustomizer,
	handleSemiDarkMode,
	handleRtl,
	handleSkin,
	handleContentWidth,
	handleType,
	handleMenuHidden,
	handleNavBarType,
	handleFooterType,
	handleMobileMenu,
	handleMonoChrome,
} = layoutSlice.actions;

export default layoutSlice.reducer;
