"use client";
import { useState } from "react";
import { useRouter } from "next/navigation";
import { useAuth } from "@/lib/auth";
import Link from "next/link";
import { LogIn, Loader2, AlertCircle } from "lucide-react";

export default function LoginPage() {
  const { login } = useAuth();
  const router = useRouter();
  const [email, setEmail] = useState("ahmet.yilmaz@barternode.com");
  const [password, setPassword] = useState("test123");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setError("");
    setLoading(true);
    try {
      await login(email, password);
      router.push("/");
    } catch {
      setError("Giriş başarısız. Lütfen bilgilerinizi kontrol edin.");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="min-h-[80vh] flex items-center justify-center px-4">
      <div className="w-full max-w-md">
        <div className="glass-card rounded-2xl p-8">
          <div className="text-center mb-8">
            <h1 className="text-3xl font-bold text-gradient-gold mb-2">Giriş Yap</h1>
            <p className="text-gray-400 text-sm">BarterNode hesabınıza giriş yapın</p>
          </div>

          {error && (
            <div className="flex items-center gap-2 p-3 rounded-xl bg-red-500/10 border border-red-500/20 text-red-400 text-sm mb-6">
              <AlertCircle className="w-4 h-4 flex-shrink-0" />
              {error}
            </div>
          )}

          <form onSubmit={handleSubmit} className="space-y-5">
            <div>
              <label className="block text-sm font-medium text-gray-300 mb-1.5">E-posta</label>
              <input
                type="email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                className="w-full px-4 py-2.5 rounded-xl bg-white/5 dark:bg-white/5 bg-gray-50 border border-glass-border focus:border-gold/50 focus:ring-1 focus:ring-gold/30 outline-none text-sm transition-all"
                required
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-300 mb-1.5">Şifre</label>
              <input
                type="password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                className="w-full px-4 py-2.5 rounded-xl bg-white/5 dark:bg-white/5 bg-gray-50 border border-glass-border focus:border-gold/50 focus:ring-1 focus:ring-gold/30 outline-none text-sm transition-all"
                required
              />
            </div>
            <button
              type="submit"
              disabled={loading}
              className="w-full flex items-center justify-center gap-2 py-3 rounded-xl bg-gold text-black font-bold hover:bg-gold-dark transition-colors disabled:opacity-50"
            >
              {loading ? <Loader2 className="w-4 h-4 animate-spin" /> : <LogIn className="w-4 h-4" />}
              {loading ? "Giriş yapılıyor..." : "Giriş Yap"}
            </button>
          </form>

          <div className="mt-6 text-center text-sm text-gray-400">
            Hesabınız yok mu?{" "}
            <Link href="/auth/register" className="text-gold hover:underline font-medium">
              Kayıt Ol
            </Link>
          </div>

          {/* Dev info */}
          <div className="mt-6 p-3 rounded-xl bg-blue-500/5 border border-blue-500/10 text-xs text-gray-500">
            <p className="font-medium text-blue-400 mb-1">🧪 Test Hesapları</p>
            <p>ahmet.yilmaz@barternode.com</p>
            <p>elif.demir@barternode.com</p>
            <p className="text-gray-600 mt-1">(Şifre: herhangi bir değer)</p>
          </div>
        </div>
      </div>
    </div>
  );
}
