export type LayoutSkin = "default" | "bordered";
export type LayoutContentWidth = "boxed" | "full";
export type LayoutType = "vertical" | "horizontal";
export type NavBarType = "sticky" | "static" | "hidden";
export type FooterType = "sticky" | "static" | "hidden";

const themeConfig = {
	layout: {
		isRTL: false,
		darkMode: false,
		isCollapsed: false,
		customizer: false,
		semiDarkMode: false,
		skin: "default" as LayoutSkin,
		contentWidth: "full" as LayoutContentWidth,
		type: "vertical" as LayoutType,
		menu: {
			isHidden: false,
		},
		navBarType: "sticky" as NavBarType,
		footerType: "static" as FooterType,
		mobileMenu: false,
		isMonochrome: false,
	},
};

export default themeConfig;
