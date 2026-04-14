// Auth hook for protected routes
import { useEffect, useRef } from 'react';
import { useRouter, usePathname } from 'next/navigation';
import { useAppSelector, useAppDispatch } from '@/store/hooks';
import { logout } from '@/store/authSlice';
import { toast } from 'react-hot-toast';
import { ROUTES, isPublicRoute } from '@/configs/urlConstants';
import { DEFAULT_TOAST_DURATION_MS } from '@/configs/appConfig';

export const useAuth = () => {
  const router = useRouter();
  const pathname = usePathname();
  const dispatch = useAppDispatch();
  const user = useAppSelector((state) => state.auth.user);
  const isInitialized = useAppSelector((state) => state.auth.isInitialized);
  const hasRedirectedRef = useRef(false);
  const manualLogoutRef = useRef(false);

  useEffect(() => {
    // Only check auth after Redux state is initialized
    if (!isInitialized) return;
    
    // If this is a manual logout, don't show error message or redirect
    // The handleLogout function will handle the redirect and success message
    if (manualLogoutRef.current) {
      manualLogoutRef.current = false;
      hasRedirectedRef.current = false; // Reset redirect flag for next login
      return;
    }
    
    // Prevent multiple redirects
    if (hasRedirectedRef.current) return;

    // Don't redirect on public routes (login, register, forget_pass, etc.)
    if (isPublicRoute(pathname)) return;

    // Only redirect to login if user is not authenticated and we're on a protected route
    if (!user) {
      hasRedirectedRef.current = true;
      router.push(ROUTES.LOGIN);
    }
  }, [user, isInitialized, pathname, router, dispatch]);

  const isAuthenticated = isInitialized && !!user;

  const handleLogout = () => {
    // Set flag first to prevent useEffect from showing error message
    manualLogoutRef.current = true;
    // Reset redirect flag for next login
    hasRedirectedRef.current = false;
    // Dispatch logout action
    dispatch(logout());
    // Navigate to login page
    router.push(ROUTES.LOGIN);
    // Show success message
    toast.success('Logged out successfully', { duration: DEFAULT_TOAST_DURATION_MS });
  };

  return { user, isAuthenticated, isInitialized, handleLogout };
};

