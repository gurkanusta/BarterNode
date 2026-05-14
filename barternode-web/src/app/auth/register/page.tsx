"use client";
import { useState } from "react";
import { useRouter } from "next/navigation";
import { useAuth } from "@/lib/auth";
import Link from "next/link";
import { UserPlus, Loader2, AlertCircle } from "lucide-react";

export default function RegisterPage() {
  const { register } = useAuth();
  const router = useRouter();
  const [firstName, setFirstName] = useState("");
  const [lastName, setLastName] = useState("");
  const [email, setEmail] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setError("");
    setLoading(true);
    try {
      await register(firstName, lastName, email);
      router.push("/");
    } catch {
      setError("Kayıt başarısız. Lütfen bilgilerinizi kontrol edin.");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="min-h-[80vh] flex items-center justify-center px-4">
      <div className="w-full max-w-md">
        <div className="glass-card rounded-2xl p-8">
          <div className="text-center mb-8">
            <h1 className="text-3xl font-bold text-gradient-gold mb-2">Kayıt Ol</h1>
            <p className="text-gray-400 text-sm">BarterNode&apos;a katılın ve takas etmeye başlayın</p>
          </div>

          {error && (
            <div className="flex items-center gap-2 p-3 rounded-xl bg-red-500/10 border border-red-500/20 text-red-400 text-sm mb-6">
              <AlertCircle className="w-4 h-4 flex-shrink-0" />
              {error}
            </div>
          )}

          <form onSubmit={handleSubmit} className="space-y-5">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-sm font-medium text-gray-300 mb-1.5">Ad</label>
                <input type="text" value={firstName} onChange={(e) => setFirstName(e.target.value)}
                  className="w-full px-4 py-2.5 rounded-xl bg-white/5 dark:bg-white/5 bg-gray-50 border border-glass-border focus:border-gold/50 focus:ring-1 focus:ring-gold/30 outline-none text-sm transition-all"
                  required />
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-300 mb-1.5">Soyad</label>
                <input type="text" value={lastName} onChange={(e) => setLastName(e.target.value)}
                  className="w-full px-4 py-2.5 rounded-xl bg-white/5 dark:bg-white/5 bg-gray-50 border border-glass-border focus:border-gold/50 focus:ring-1 focus:ring-gold/30 outline-none text-sm transition-all"
                  required />
              </div>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-300 mb-1.5">E-posta</label>
              <input type="email" value={email} onChange={(e) => setEmail(e.target.value)}
                className="w-full px-4 py-2.5 rounded-xl bg-white/5 dark:bg-white/5 bg-gray-50 border border-glass-border focus:border-gold/50 focus:ring-1 focus:ring-gold/30 outline-none text-sm transition-all"
                required />
            </div>
            <button type="submit" disabled={loading}
              className="w-full flex items-center justify-center gap-2 py-3 rounded-xl bg-gold text-black font-bold hover:bg-gold-dark transition-colors disabled:opacity-50">
              {loading ? <Loader2 className="w-4 h-4 animate-spin" /> : <UserPlus className="w-4 h-4" />}
              {loading ? "Kayıt oluşturuluyor..." : "Kayıt Ol"}
            </button>
          </form>

          <div className="mt-6 text-center text-sm text-gray-400">
            Zaten hesabınız var mı?{" "}
            <Link href="/auth/login" className="text-gold hover:underline font-medium">Giriş Yap</Link>
          </div>
        </div>
      </div>
    </div>
  );
}
