// BannerContainer component – elegant hero for login/register
"use client";

import Image from "next/image";

export const BannerContainer = () => {
  return (
    <div className="relative hidden min-h-[320px] w-full overflow-hidden lg:block lg:min-h-screen lg:w-1/2">
      {/* Gradient background */}
      <div
        className="absolute inset-0 bg-gradient-to-br from-[#1a3d3b] via-[#244e4c] to-[var(--app-primary)]"
        aria-hidden
      />
      {/* Optional background image (more prominent; hidden if missing) */}
      <div className="absolute inset-0 opacity-50 [&>img]:h-full [&>img]:w-full [&>img]:object-cover">
        {/* eslint-disable-next-line @next/next/no-img-element */}
        <img
          src="/images/background_img.jpg"
          alt=""
          className="h-full w-full object-cover"
          onError={(e) => {
            e.currentTarget.parentElement!.style.display = "none";
          }}
        />
      </div>
      {/* Geometric pattern overlay */}
      <div
        className="absolute inset-0 opacity-10"
        style={{
          backgroundImage: `url("data:image/svg+xml,%3Csvg width='60' height='60' viewBox='0 0 60 60' xmlns='http://www.w3.org/2000/svg'%3E%3Cg fill='none' fill-rule='evenodd'%3E%3Cg fill='%23ffffff' fill-opacity='1'%3E%3Cpath d='M36 34v-4h-2v4h-4v2h4v4h2v-4h4v-2h-4zm0-30V0h-2v4h-4v2h4v4h2V6h4V4h-4zM6 34v-4H4v4H0v2h4v4h2v-4h4v-2H6zM6 4V0H4v4H0v2h4v4h2V6h4V4H6z'/%3E%3C/g%3E%3C/g%3E%3C/svg%3E")`,
        }}
        aria-hidden
      />
      {/* Content */}
      <div className="relative flex h-full flex-col justify-between p-10 lg:p-14">
        {/* Top: Promotional text centered */}
        <div className="flex flex-col items-center space-y-4 px-4 text-center">
          <p className="max-w-sm text-xl font-medium leading-snug text-white/95 sm:text-2xl">
            Streamline your inbox and merge email workflows with ease.
          </p>
          <p className="max-w-xs text-sm text-white/70">
            Connect Gmail, Outlook, and Exchange in one place.
          </p>
        </div>
        {/* Bottom: Logo + copyright */}
        <div className="flex flex-col items-center gap-4">
          <div className="flex items-center gap-3">
            <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-white/15 backdrop-blur-sm">
              <Image src="/images/logo.png" alt="" width={22} height={22} className="brightness-0 invert" />
            </div>
            <span className="text-lg font-semibold text-white">Mail Merger</span>
          </div>
          <p className="text-xs text-white/50">© Mail Merger</p>
        </div>
      </div>
    </div>
  );
};

