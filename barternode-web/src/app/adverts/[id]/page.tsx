"use client";
import { useEffect, useState } from "react";
import { useParams, useRouter } from "next/navigation";
import { useAuth } from "@/lib/auth";
import api from "@/lib/api";
import { AssetType, AssetTypeLabels, type Advert } from "@/types";
import {
  MapPin, Tag, ArrowRightLeft, Loader2, AlertCircle,
  CheckCircle2, X, Sparkles, ChevronLeft, Calendar,
} from "lucide-react";

const ASSET_ICONS: Record<number, string> = {
  0: "🏠", 1: "🚗", 2: "🛠️", 3: "🥇", 4: "🥈", 5: "📦",
};

const ALL_ASSET_TYPES = [
  AssetType.RealEstate, AssetType.Vehicle, AssetType.Service,
  AssetType.Gold, AssetType.Silver, AssetType.Other,
];

function formatPrice(v: number) {
  return new Intl.NumberFormat("tr-TR", { style: "currency", currency: "TRY", maximumFractionDigits: 0 }).format(v);
}

export default function AdvertDetailPage() {
  const { id } = useParams<{ id: string }>();
  const { user } = useAuth();
  const router = useRouter();

  const [advert, setAdvert] = useState<Advert | null>(null);
  const [loading, setLoading] = useState(true);
  const [notFound, setNotFound] = useState(false);

  // Offer modal state
  const [showOffer, setShowOffer] = useState(false);
  const [offerAssetType, setOfferAssetType] = useState<AssetType>(AssetType.Gold);
  const [offerDesc, setOfferDesc] = useState("");
  const [offerValue, setOfferValue] = useState("");
  const [offerCash, setOfferCash] = useState("0");
  const [offerMsg, setOfferMsg] = useState("");
  const [offerLoading, setOfferLoading] = useState(false);
  const [offerError, setOfferError] = useState("");

  // AI valuation for offer
  const [aiOfferValue, setAiOfferValue] = useState<number | null>(null);
  const [aiLoading, setAiLoading] = useState(false);

  useEffect(() => {
    api.get<Advert[]>("/api/adverts").then(({ data }) => {
      const found = data.find((a) => a.id === id);
      if (found) setAdvert(found);
      else setNotFound(true);
    }).catch(() => setNotFound(true))
      .finally(() => setLoading(false));
  }, [id]);

  // AI valuation for the offer description
  useEffect(() => {
    if (offerDesc.length < 10) { setAiOfferValue(null); return; }
    const t = setTimeout(async () => {
      setAiLoading(true);
      try {
        const { data } = await api.post("/api/valuation/estimate", {
          assetType: offerAssetType,
          description: offerDesc,
        });
        setAiOfferValue(data.estimatedValue);
      } catch { setAiOfferValue(null); }
      finally { setAiLoading(false); }
    }, 800);
    return () => clearTimeout(t);
  }, [offerDesc, offerAssetType]);

  async function submitOffer() {
    if (!user || !advert) return;
    setOfferError("");
    setOfferLoading(true);
    try {
      const { data } = await api.post("/api/offers", {
        advertId: advert.id,
        senderUserId: user.id,
        offeredAssetDescription: offerDesc,
        offeredAssetType: offerAssetType,
        offeredAssetValue: parseFloat(offerValue) || aiOfferValue || 0,
        cashAmount: parseFloat(offerCash) || 0,
        message: offerMsg || null,
        expirationDays: 7,
      });
      if (data.tradeRoomId) {
        router.push(`/trade/${data.tradeRoomId}`);
      } else {
        setShowOffer(false);
        alert("Teklifin alındı! İlan sahibi kabul ederse pazarlık odasına yönlendirileceksin.");
      }
    } catch {
      setOfferError("Teklif gönderilemedi. Lütfen tekrar deneyin.");
    } finally {
      setOfferLoading(false);
    }
  }

  if (loading) return (
    <div className="flex items-center justify-center min-h-[50vh]">
      <Loader2 className="w-8 h-8 text-gold animate-spin" />
    </div>
  );

  if (notFound || !advert) return (
    <div className="max-w-xl mx-auto px-4 py-20 text-center">
      <p className="text-xl font-bold mb-2">İlan Bulunamadı</p>
      <p className="text-gray-400 mb-6">Bu ilan kaldırılmış veya mevcut değil.</p>
      <button onClick={() => router.back()} className="px-6 py-2.5 rounded-xl bg-gold text-black font-semibold">
        Geri Dön
      </button>
    </div>
  );

  const accepted = advert.acceptedAssetTypes?.split(",").map((s) => s.trim()).filter(Boolean) || [];

  return (
    <div className="max-w-5xl mx-auto px-4 py-10">
      {/* Back */}
      <button onClick={() => router.back()} className="flex items-center gap-1.5 text-sm text-gray-400 hover:text-gold transition-colors mb-6">
        <ChevronLeft className="w-4 h-4" /> Geri
      </button>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Ana İçerik */}
        <div className="lg:col-span-2 space-y-6">
          {/* Hero */}
          <div className="glass-card rounded-2xl overflow-hidden">
            <div className="relative h-56 bg-gradient-to-br from-dark-700 to-dark-600 flex items-center justify-center">
              <span className="text-9xl">{ASSET_ICONS[advert.assetType] ?? "📦"}</span>
              <div className="absolute top-4 right-4 px-3 py-1.5 rounded-xl bg-gold/90 text-black text-sm font-bold">
                {AssetTypeLabels[advert.assetType]}
              </div>
              {advert.isOpenForBarter && (
                <div className="absolute top-4 left-4 px-3 py-1.5 rounded-xl bg-emerald-500/90 text-white text-sm font-bold flex items-center gap-1.5">
                  <ArrowRightLeft className="w-3.5 h-3.5" /> Takasa Açık
                </div>
              )}
            </div>

            <div className="p-6">
              <h1 className="text-2xl font-bold mb-3">{advert.title}</h1>
              <p className="text-gray-400 leading-relaxed">{advert.description}</p>

              {advert.location && (
                <div className="flex items-center gap-1.5 mt-4 text-sm text-gray-500">
                  <MapPin className="w-4 h-4" />
                  {advert.location}
                </div>
              )}

              <div className="flex items-center gap-1.5 mt-2 text-sm text-gray-500">
                <Calendar className="w-4 h-4" />
                {new Date(advert.createdAt).toLocaleDateString("tr-TR", { year: "numeric", month: "long", day: "numeric" })}
              </div>
            </div>
          </div>

          {/* Kabul edilen türler */}
          {accepted.length > 0 && (
            <div className="glass-card rounded-xl p-5">
              <h2 className="font-bold mb-3 flex items-center gap-2 text-sm text-gray-400 uppercase tracking-wider">
                <Tag className="w-4 h-4" /> Kabul Edilen Takas Türleri
              </h2>
              <div className="flex flex-wrap gap-2">
                {accepted.map((t) => (
                  <span key={t} className="px-3 py-1.5 rounded-lg bg-gold/10 border border-gold/20 text-gold text-sm font-medium">
                    {t}
                  </span>
                ))}
              </div>
            </div>
          )}
        </div>

        {/* Sağ — Fiyat & Teklif */}
        <div className="space-y-4">
          {/* Fiyat Kartı */}
          <div className="glass-card rounded-xl p-6 border border-gold/20">
            <p className="text-xs text-gray-500 mb-1">Tahmini Piyasa Değeri</p>
            <p className="text-3xl font-bold text-gradient-gold mb-4">{formatPrice(advert.estimatedValue)}</p>

            {advert.requestedCashAmount && advert.requestedCashAmount > 0 && (
              <div className="p-3 rounded-lg bg-amber-500/10 border border-amber-500/20 mb-4">
                <p className="text-xs text-gray-400 mb-0.5">Ek Nakit Talebi</p>
                <p className="font-bold text-amber-400">+ {formatPrice(advert.requestedCashAmount)}</p>
              </div>
            )}

            {user ? (
              user.id === advert.userId ? (
                <div className="p-3 rounded-lg bg-blue-500/10 border border-blue-500/20 text-blue-400 text-sm text-center">
                  Bu senin ilanın
                </div>
              ) : (
                <button
                  onClick={() => setShowOffer(true)}
                  className="w-full py-3 rounded-xl bg-gold text-black font-bold hover:bg-gold-dark transition-all hover:scale-[1.02] hover:shadow-lg hover:shadow-gold/20"
                >
                  Teklif Ver
                </button>
              )
            ) : (
              <button
                onClick={() => router.push("/auth/login")}
                className="w-full py-3 rounded-xl bg-gold text-black font-bold hover:bg-gold-dark transition-all"
              >
                Teklif Vermek İçin Giriş Yap
              </button>
            )}
          </div>

          {/* İlan Bilgileri */}
          <div className="glass-card rounded-xl p-5 space-y-3 text-sm">
            <h3 className="font-bold text-gray-400 uppercase text-xs tracking-wider mb-2">İlan Detayları</h3>
            <div className="flex justify-between">
              <span className="text-gray-500">Tür</span>
              <span>{ASSET_ICONS[advert.assetType]} {AssetTypeLabels[advert.assetType]}</span>
            </div>
            <div className="flex justify-between">
              <span className="text-gray-500">Durum</span>
              <span className="text-emerald-400">Aktif</span>
            </div>
            {advert.location && (
              <div className="flex justify-between">
                <span className="text-gray-500">Konum</span>
                <span>{advert.location}</span>
              </div>
            )}
            <div className="flex justify-between">
              <span className="text-gray-500">Takas</span>
              <span className={advert.isOpenForBarter ? "text-emerald-400" : "text-gray-400"}>
                {advert.isOpenForBarter ? "Açık" : "Kapalı"}
              </span>
            </div>
          </div>
        </div>
      </div>

      {/* ── Teklif Ver Modal ── */}
      {showOffer && (
        <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/60 backdrop-blur-sm">
          <div className="w-full max-w-lg glass-card rounded-2xl p-6 border border-gold/20 shadow-2xl shadow-gold/10">
            <div className="flex items-center justify-between mb-6">
              <h2 className="text-xl font-bold flex items-center gap-2">
                <ArrowRightLeft className="w-5 h-5 text-gold" />
                Takas Teklifi Ver
              </h2>
              <button onClick={() => setShowOffer(false)} className="p-1.5 rounded-lg hover:bg-white/5 text-gray-400 hover:text-white transition-colors">
                <X className="w-5 h-5" />
              </button>
            </div>

            {offerError && (
              <div className="flex items-center gap-2 p-3 rounded-xl bg-red-500/10 border border-red-500/20 text-red-400 text-sm mb-4">
                <AlertCircle className="w-4 h-4" /> {offerError}
              </div>
            )}

            {/* Karşı ilan özeti */}
            <div className="p-3 rounded-xl bg-white/5 border border-glass-border mb-5">
              <p className="text-xs text-gray-500 mb-0.5">Teklifte Bulunulan İlan</p>
              <p className="font-semibold text-sm">{advert.title}</p>
              <p className="text-gold font-bold">{formatPrice(advert.estimatedValue)}</p>
            </div>

            <div className="space-y-4">
              {/* Teklif edilen varlık türü */}
              <div>
                <label className="block text-sm font-medium mb-2">Teklif Ettiğin Varlık Türü</label>
                <div className="grid grid-cols-3 gap-2">
                  {ALL_ASSET_TYPES.map((type) => (
                    <button
                      key={type}
                      type="button"
                      onClick={() => setOfferAssetType(type)}
                      className={`flex flex-col items-center gap-1 py-2 rounded-xl border text-xs font-medium transition-all ${
                        offerAssetType === type
                          ? "bg-gold/15 border-gold/40 text-gold"
                          : "bg-white/5 border-glass-border text-gray-400 hover:border-gold/20"
                      }`}
                    >
                      <span className="text-lg">{ASSET_ICONS[type]}</span>
                      {AssetTypeLabels[type]}
                    </button>
                  ))}
                </div>
              </div>

              {/* Açıklama */}
              <div>
                <label className="block text-sm font-medium mb-1.5">Teklif Açıklaması</label>
                <textarea
                  value={offerDesc}
                  onChange={(e) => setOfferDesc(e.target.value)}
                  placeholder="Örn: 24 ayar 200 gram külçe altın"
                  rows={2}
                  className="w-full px-3 py-2.5 rounded-xl bg-white/5 border border-glass-border focus:border-gold/50 outline-none text-sm resize-none transition-all"
                  required
                />
              </div>

              {/* AI değerleme */}
              {(aiLoading || aiOfferValue) && (
                <div className="flex items-center gap-2 p-3 rounded-xl bg-gold/5 border border-gold/20">
                  <Sparkles className="w-4 h-4 text-gold flex-shrink-0" />
                  {aiLoading ? (
                    <span className="text-xs text-gray-400">Değerleniyor...</span>
                  ) : (
                    <div className="flex items-center justify-between w-full">
                      <span className="text-xs text-gray-400">AI Tahmini</span>
                      <span className="text-sm font-bold text-gold">{formatPrice(aiOfferValue!)}</span>
                    </div>
                  )}
                </div>
              )}

              {/* Değer + Nakit */}
              <div className="grid grid-cols-2 gap-3">
                <div>
                  <label className="block text-xs text-gray-400 mb-1.5">Varlık Değeri (₺)</label>
                  <input
                    type="number"
                    value={offerValue}
                    onChange={(e) => setOfferValue(e.target.value)}
                    placeholder={aiOfferValue ? String(aiOfferValue) : "0"}
                    className="w-full px-3 py-2.5 rounded-xl bg-white/5 border border-glass-border focus:border-gold/50 outline-none text-sm transition-all"
                  />
                </div>
                <div>
                  <label className="block text-xs text-gray-400 mb-1.5">Ek Nakit (₺)</label>
                  <input
                    type="number"
                    value={offerCash}
                    onChange={(e) => setOfferCash(e.target.value)}
                    placeholder="0"
                    min="0"
                    className="w-full px-3 py-2.5 rounded-xl bg-white/5 border border-glass-border focus:border-gold/50 outline-none text-sm transition-all"
                  />
                </div>
              </div>

              {/* Mesaj */}
              <div>
                <label className="block text-sm font-medium mb-1.5">Mesaj (Opsiyonel)</label>
                <input
                  type="text"
                  value={offerMsg}
                  onChange={(e) => setOfferMsg(e.target.value)}
                  placeholder="İlan sahibine bir not ekle..."
                  className="w-full px-3 py-2.5 rounded-xl bg-white/5 border border-glass-border focus:border-gold/50 outline-none text-sm transition-all"
                />
              </div>

              <button
                onClick={submitOffer}
                disabled={offerLoading || !offerDesc.trim()}
                className="w-full flex items-center justify-center gap-2 py-3 rounded-xl bg-gold text-black font-bold hover:bg-gold-dark transition-all disabled:opacity-50"
              >
                {offerLoading ? (
                  <><Loader2 className="w-4 h-4 animate-spin" /> Gönderiliyor...</>
                ) : (
                  <><CheckCircle2 className="w-4 h-4" /> Teklifi Gönder</>
                )}
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
