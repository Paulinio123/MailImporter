import { Toaster } from "react-hot-toast";

export default function AppToaster() {
  return (
    <Toaster
      position="top-center"
      gutter={8}
      containerStyle={{ zIndex: 9999 }}
      toastOptions={{
        duration: 2000,
        style: {
          boxShadow:
            "0 10px 15px -3px rgba(0,0,0,0.1), 0 4px 6px -2px rgba(0,0,0,0.05)",
          borderRadius: "10px",
          padding: 0,
          background: "transparent",
        },
        success: { duration: 2000 },
        error: { duration: 2000 },
      }}
    />
  );
}
