"use client";
import Link from "next/link";
import { Search, User, LogOut, PlusCircle, LayoutDashboard } from "lucide-react";
import ThemeToggle from "@/components/ui/ThemeToggle";
import { useAuth } from "@/lib/auth";

export default function Navbar() {
  const { user, logout } = useAuth();

  return (
    <nav className="sticky top-0 z-50 w-full glass-card border-b border-glass-border">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="flex items-center justify-between h-16 gap-4">
          {/* Logo */}
          <Link href="/" className="flex-shrink-0">
            <span className="text-2xl font-bold text-gradient-gold tracking-tight">
              BarterNode
            </span>
          </Link>

          {/* Search */}
          <div className="flex-1 max-w-xl hidden sm:block">
            <div className="relative">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-silver" />
              <input
                type="text"
                placeholder="Araba, Arsa, Altın ara..."
                className="w-full pl-10 pr-4 py-2 rounded-xl bg-white/5 dark:bg-white/5 bg-black/5 border border-glass-border focus:border-gold/50 focus:ring-1 focus:ring-gold/30 outline-none text-sm transition-all placeholder:text-gray-500"
              />
            </div>
          </div>

          {/* Right actions */}
          <div className="flex items-center gap-2">
            <ThemeToggle />

            {user ? (
              <div className="flex items-center gap-2">
                <Link
                  href="/adverts/create"
                  className="hidden sm:flex items-center gap-1.5 px-3 py-2 rounded-xl bg-gold text-black text-sm font-semibold hover:bg-gold-dark transition-colors"
                >
                  <PlusCircle className="w-4 h-4" />
                  İlan Ver
                </Link>
                <Link
                  href="/dashboard"
                  className="p-2 rounded-lg hover:bg-white/5 text-gray-400 hover:text-gold transition-colors"
                  title="Dashboard"
                >
                  <LayoutDashboard className="w-4 h-4" />
                </Link>
                <Link
                  href="/profile"
                  className="flex items-center gap-2 px-3 py-2 rounded-xl hover:bg-white/5 transition-colors"
                >
                  <div className="w-8 h-8 rounded-full bg-gradient-to-br from-gold to-amber-600 flex items-center justify-center text-black text-sm font-semibold">
                    {user.firstName?.[0]}
                  </div>
                  <span className="text-sm hidden md:block">
                    {user.firstName}
                  </span>
                </Link>
                <button
                  onClick={logout}
                  className="p-2 rounded-lg hover:bg-red-500/10 text-gray-400 hover:text-red-400 transition-colors"
                  title="Çıkış Yap"
                >
                  <LogOut className="w-4 h-4" />
                </button>
              </div>
            ) : (
              <Link
                href="/auth/login"
                className="flex items-center gap-2 px-4 py-2 rounded-xl bg-gold text-black text-sm font-semibold hover:bg-gold-dark transition-colors"
              >
                <User className="w-4 h-4" />
                <span>Giriş Yap</span>
              </Link>
            )}
          </div>
        </div>
      </div>
    </nav>
  );
}
