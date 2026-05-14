"use client";
import { useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import Link from "next/link";
import { useAuth } from "@/lib/auth";
import api from "@/lib/api";
import { AssetTypeLabels, type Advert } from "@/types";
import {
  User, Mail, Shield, CheckCircle2, Clock,
  ArrowRightLeft, MapPin, PlusCircle, LogOut,
} from "lucide-react";

const ASSET_ICONS: Record<number, string> = {
  0: "🏠", 1: "🚗", 2: "🛠️", 3: "🥇", 4: "🥈", 5: "📦",
};

function formatPrice(v: number) {
  return new Intl.NumberFormat("tr-TR", { style: "currency", currency: "TRY", maximumFractionDigits: 0 }).format(v);
}

export default function ProfilePage() {
  const { user, logout } = useAuth();
  const router = useRouter();
  const [myAdverts, setMyAdverts] = useState<Advert[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (user === null) { router.push("/auth/login"); return; }
  }, [user, router]);

  useEffect(() => {
    if (!user) return;
    api.get<Advert[]>("/api/adverts")
      .then(({ data }) => setMyAdverts(data.filter((a) => a.userId === user.id)))
      .catch(() => {})
      .finally(() => setLoading(false));
  }, [user]);

  if (!user) return null;

  const kycLabel = user.kycStatus === 2 ? "Doğrulandı" : user.kycStatus === 1 ? "Beklemede" : "Doğrulanmadı";
  const kycColor = user.kycStatus === 2 ? "text-emerald-400" : user.kycStatus === 1 ? "text-amber-400" : "text-red-400";
  const kycBg   = user.kycStatus === 2 ? "bg-emerald-500/10 border-emerald-500/20" : user.kycStatus === 1 ? "bg-amber-500/10 border-amber-500/20" : "bg-red-500/10 border-red-500/20";

  return (
    <div className="max-w-4xl mx-auto px-4 py-10">
      <h1 className="text-3xl font-bold mb-8">Profilim</h1>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        {/* Sol — Kullanıcı Bilgileri */}
        <div className="space-y-4">
          {/* Avatar + İsim */}
          <div className="glass-card rounded-2xl p-6 text-center">
            <div className="w-20 h-20 rounded-full bg-gradient-to-br from-gold to-amber-600 flex items-center justify-center text-black text-3xl font-bold mx-auto mb-4">
              {user.firstName?.[0]}{user.lastName?.[0]}
            </div>
            <h2 className="text-xl font-bold">{user.firstName} {user.lastName}</h2>
            <p className="text-sm text-gray-400 mt-0.5">{user.email}</p>

            <div className={`inline-flex items-center gap-1.5 px-3 py-1.5 rounded-full border text-xs font-medium mt-3 ${kycBg} ${kycColor}`}>
              <Shield className="w-3 h-3" />
              KYC: {kycLabel}
            </div>
          </div>

          {/* Hesap Detayları */}
          <div className="glass-card rounded-xl p-5 space-y-3">
            <h3 className="text-xs font-bold text-gray-400 uppercase tracking-wider mb-3">Hesap Bilgileri</h3>
            <div className="flex items-center gap-2 text-sm">
              <User className="w-4 h-4 text-gray-500" />
              <span className="text-gray-400">Ad Soyad</span>
              <span className="ml-auto font-medium">{user.firstName} {user.lastName}</span>
            </div>
            <div className="flex items-center gap-2 text-sm">
              <Mail className="w-4 h-4 text-gray-500" />
              <span className="text-gray-400">E-posta</span>
              <span className="ml-auto font-medium text-xs">{user.email}</span>
            </div>
            <div className="flex items-center gap-2 text-sm">
              <CheckCircle2 className="w-4 h-4 text-gray-500" />
              <span className="text-gray-400">2FA</span>
              <span className={`ml-auto font-medium text-xs ${user.isTwoFactorEnabled ? "text-emerald-400" : "text-gray-500"}`}>
                {user.isTwoFactorEnabled ? "Aktif" : "Kapalı"}
              </span>
            </div>
            <div className="flex items-center gap-2 text-sm">
              <Clock className="w-4 h-4 text-gray-500" />
              <span className="text-gray-400">İlan Sayısı</span>
              <span className="ml-auto font-bold">{myAdverts.length}</span>
            </div>
          </div>

          {/* Çıkış */}
          <button
            onClick={() => { logout(); router.push("/"); }}
            className="w-full flex items-center justify-center gap-2 py-2.5 rounded-xl bg-red-500/10 text-red-400 border border-red-500/20 text-sm font-medium hover:bg-red-500/20 transition-colors"
          >
            <LogOut className="w-4 h-4" />
            Çıkış Yap
          </button>
        </div>

        {/* Sağ — İlanlarım */}
        <div className="md:col-span-2">
          <div className="flex items-center justify-between mb-4">
            <h2 className="font-bold text-lg">İlanlarım</h2>
            <Link href="/adverts/create" className="flex items-center gap-1.5 px-4 py-2 rounded-xl bg-gold/10 text-gold border border-gold/20 text-sm font-medium hover:bg-gold/20 transition-colors">
              <PlusCircle className="w-4 h-4" />
              Yeni İlan
            </Link>
          </div>

          {loading ? (
            <div className="flex items-center justify-center py-16">
              <div className="w-6 h-6 border-2 border-gold border-t-transparent rounded-full animate-spin" />
            </div>
          ) : myAdverts.length === 0 ? (
            <div className="glass-card rounded-2xl p-10 text-center">
              <p className="text-4xl mb-3">📭</p>
              <p className="font-semibold mb-1">Henüz ilanın yok</p>
              <p className="text-sm text-gray-400 mb-5">İlk ilanını oluşturarak takasa başla.</p>
              <Link href="/adverts/create" className="inline-flex items-center gap-2 px-6 py-2.5 rounded-xl bg-gold text-black font-bold hover:bg-gold-dark transition-all">
                <PlusCircle className="w-4 h-4" />
                İlan Ver
              </Link>
            </div>
          ) : (
            <div className="space-y-3">
              {myAdverts.map((advert) => (
                <Link key={advert.id} href={`/adverts/${advert.id}`} className="glass-card rounded-xl p-4 flex items-center gap-4 hover:border-gold/30 transition-all group">
                  <div className="w-14 h-14 rounded-xl bg-gradient-to-br from-dark-700 to-dark-600 flex items-center justify-center text-3xl flex-shrink-0">
                    {ASSET_ICONS[advert.assetType] ?? "📦"}
                  </div>
                  <div className="flex-1 min-w-0">
                    <h3 className="font-semibold text-sm line-clamp-1 group-hover:text-gold transition-colors">{advert.title}</h3>
                    <p className="text-xs text-gray-400 line-clamp-1 mt-0.5">{advert.description}</p>
                    <div className="flex items-center gap-3 mt-1.5">
                      <span className="text-xs text-gray-500">{AssetTypeLabels[advert.assetType]}</span>
                      {advert.location && (
                        <span className="text-xs text-gray-500 flex items-center gap-0.5">
                          <MapPin className="w-3 h-3" />{advert.location}
                        </span>
                      )}
                      {advert.isOpenForBarter && (
                        <span className="text-xs text-emerald-400 flex items-center gap-0.5">
                          <ArrowRightLeft className="w-3 h-3" />Takas
                        </span>
                      )}
                    </div>
                  </div>
                  <div className="text-right flex-shrink-0">
                    <p className="font-bold text-gradient-gold text-sm">{formatPrice(advert.estimatedValue)}</p>
                    <p className="text-xs text-emerald-400 mt-0.5">Aktif</p>
                  </div>
                </Link>
              ))}
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
