"use client";
import { useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import Link from "next/link";
import { useAuth } from "@/lib/auth";
import api from "@/lib/api";
import { AssetTypeLabels, type Advert } from "@/types";
import {
  Loader2, PlusCircle, MapPin, ArrowRightLeft,
  LayoutDashboard, TrendingUp, FileText, Clock,
} from "lucide-react";

const ASSET_ICONS: Record<number, string> = {
  0: "🏠", 1: "🚗", 2: "🛠️", 3: "🥇", 4: "🥈", 5: "📦",
};

function formatPrice(v: number) {
  return new Intl.NumberFormat("tr-TR", { style: "currency", currency: "TRY", maximumFractionDigits: 0 }).format(v);
}

type Tab = "my-adverts" | "all-adverts";

export default function DashboardPage() {
  const { user } = useAuth();
  const router = useRouter();
  const [adverts, setAdverts] = useState<Advert[]>([]);
  const [loading, setLoading] = useState(true);
  const [tab, setTab] = useState<Tab>("my-adverts");

  useEffect(() => {
    if (user === null) { router.push("/auth/login"); return; }
  }, [user, router]);

  useEffect(() => {
    api.get<Advert[]>("/api/adverts")
      .then(({ data }) => setAdverts(data))
      .catch(() => {})
      .finally(() => setLoading(false));
  }, []);

  if (!user) return null;

  const myAdverts = adverts.filter((a) => a.userId === user.id);
  const allAdverts = adverts;
  const displayed = tab === "my-adverts" ? myAdverts : allAdverts;

  const totalValue = myAdverts.reduce((s, a) => s + a.estimatedValue, 0);

  return (
    <div className="max-w-6xl mx-auto px-4 py-10">
      {/* Başlık */}
      <div className="flex items-center justify-between mb-8">
        <div>
          <h1 className="text-3xl font-bold flex items-center gap-3">
            <LayoutDashboard className="w-7 h-7 text-gold" />
            Dashboard
          </h1>
          <p className="text-gray-400 mt-1 text-sm">Hoş geldin, {user.firstName}</p>
        </div>
        <Link
          href="/adverts/create"
          className="flex items-center gap-2 px-5 py-2.5 rounded-xl bg-gold text-black font-bold hover:bg-gold-dark transition-all hover:scale-[1.02]"
        >
          <PlusCircle className="w-4 h-4" />
          İlan Ver
        </Link>
      </div>

      {/* İstatistik kartları */}
      <div className="grid grid-cols-1 sm:grid-cols-3 gap-4 mb-8">
        <div className="glass-card rounded-xl p-5">
          <div className="flex items-center gap-3 mb-2">
            <div className="w-9 h-9 rounded-xl bg-gold/10 flex items-center justify-center">
              <FileText className="w-4 h-4 text-gold" />
            </div>
            <p className="text-sm text-gray-400">Aktif İlanlarım</p>
          </div>
          <p className="text-3xl font-bold">{myAdverts.length}</p>
        </div>

        <div className="glass-card rounded-xl p-5">
          <div className="flex items-center gap-3 mb-2">
            <div className="w-9 h-9 rounded-xl bg-emerald-500/10 flex items-center justify-center">
              <TrendingUp className="w-4 h-4 text-emerald-400" />
            </div>
            <p className="text-sm text-gray-400">Toplam Portföy</p>
          </div>
          <p className="text-2xl font-bold text-gradient-gold">
            {totalValue > 0 ? formatPrice(totalValue) : "—"}
          </p>
        </div>

        <div className="glass-card rounded-xl p-5">
          <div className="flex items-center gap-3 mb-2">
            <div className="w-9 h-9 rounded-xl bg-blue-500/10 flex items-center justify-center">
              <Clock className="w-4 h-4 text-blue-400" />
            </div>
            <p className="text-sm text-gray-400">Platform İlanları</p>
          </div>
          <p className="text-3xl font-bold">{allAdverts.length}</p>
        </div>
      </div>

      {/* Tabs */}
      <div className="flex gap-1 p-1 glass-card rounded-xl mb-6 w-fit">
        {(["my-adverts", "all-adverts"] as Tab[]).map((t) => (
          <button
            key={t}
            onClick={() => setTab(t)}
            className={`px-4 py-2 rounded-lg text-sm font-medium transition-all ${
              tab === t ? "bg-gold text-black" : "text-gray-400 hover:text-white"
            }`}
          >
            {t === "my-adverts" ? `İlanlarım (${myAdverts.length})` : `Tüm İlanlar (${allAdverts.length})`}
          </button>
        ))}
      </div>

      {/* İlan listesi */}
      {loading ? (
        <div className="flex items-center justify-center py-20">
          <Loader2 className="w-7 h-7 text-gold animate-spin" />
        </div>
      ) : displayed.length === 0 ? (
        <div className="text-center py-16 glass-card rounded-2xl">
          <p className="text-4xl mb-4">📭</p>
          <p className="font-semibold text-lg mb-1">
            {tab === "my-adverts" ? "Henüz ilanın yok" : "İlan bulunamadı"}
          </p>
          {tab === "my-adverts" && (
            <Link href="/adverts/create" className="inline-flex items-center gap-2 mt-4 px-6 py-2.5 rounded-xl bg-gold text-black font-bold hover:bg-gold-dark transition-all">
              <PlusCircle className="w-4 h-4" />
              İlk İlanını Oluştur
            </Link>
          )}
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-4">
          {displayed.map((advert) => (
            <Link key={advert.id} href={`/adverts/${advert.id}`} className="glass-card rounded-xl overflow-hidden group hover:border-gold/30 transition-all hover:scale-[1.01] hover:shadow-lg hover:shadow-gold/5 flex flex-col">
              <div className="relative h-36 bg-gradient-to-br from-dark-700 to-dark-600 flex items-center justify-center">
                <span className="text-6xl">{ASSET_ICONS[advert.assetType] ?? "📦"}</span>
                <span className="absolute top-3 right-3 px-2 py-0.5 rounded-lg bg-gold/90 text-black text-xs font-bold">
                  {AssetTypeLabels[advert.assetType]}
                </span>
                {advert.userId === user.id && (
                  <span className="absolute top-3 left-3 px-2 py-0.5 rounded-lg bg-blue-500/80 text-white text-xs font-bold">
                    Benim
                  </span>
                )}
              </div>
              <div className="p-4 flex flex-col flex-1">
                <h3 className="font-bold mb-1 line-clamp-1 group-hover:text-gold transition-colors text-sm">
                  {advert.title}
                </h3>
                <p className="text-xs text-gray-400 line-clamp-2 mb-3 flex-1">{advert.description}</p>
                <div className="flex items-center justify-between">
                  <p className="font-bold text-gradient-gold">{formatPrice(advert.estimatedValue)}</p>
                  {advert.isOpenForBarter && (
                    <span className="flex items-center gap-1 text-xs text-emerald-400">
                      <ArrowRightLeft className="w-3 h-3" /> Takas
                    </span>
                  )}
                </div>
                {advert.location && (
                  <p className="text-xs text-gray-500 mt-1 flex items-center gap-1">
                    <MapPin className="w-3 h-3" /> {advert.location}
                  </p>
                )}
              </div>
            </Link>
          ))}
        </div>
      )}
    </div>
  );
}
