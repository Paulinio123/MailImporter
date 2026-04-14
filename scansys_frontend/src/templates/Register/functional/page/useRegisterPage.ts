// Register page business logic (NO JSX)
import { useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { toast } from 'react-hot-toast';
import { ROUTES } from '@/configs/urlConstants';

export const useRegisterPage = () => {
  const router = useRouter();
  
  useEffect(() => {
    const token = localStorage.getItem('token');
    if (token) {
      toast.error('You are already logged in!', { duration: 2000 });
      router.replace(ROUTES.DASHBOARD);
    }
  }, [router]);

  return {};
};

