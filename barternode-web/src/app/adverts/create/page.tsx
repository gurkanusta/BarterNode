"use client";
import { useState, useEffect, useCallback } from "react";
import { useRouter } from "next/navigation";
import { useAuth } from "@/lib/auth";
import api from "@/lib/api";
import { AssetType, AssetTypeLabels } from "@/types";
import {
  Loader2, Sparkles, MapPin, Tag, ArrowRightLeft,
  CheckCircle2, AlertCircle, ChevronRight,
} from "lucide-react";

const ASSET_ICONS: Record<number, string> = {
  0: "🏠", 1: "🚗", 2: "🛠️", 3: "🥇", 4: "🥈", 5: "📦",
};

const ALL_ASSET_TYPES = [
  AssetType.RealEstate,
  AssetType.Vehicle,
  AssetType.Service,
  AssetType.Gold,
  AssetType.Silver,
  AssetType.Other,
];

function formatPrice(v: number) {
  return new Intl.NumberFormat("tr-TR", { style: "currency", currency: "TRY", maximumFractionDigits: 0 }).format(v);
}

export default function CreateAdvertPage() {
  const { user } = useAuth();
  const router = useRouter();

  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [assetType, setAssetType] = useState<AssetType>(AssetType.Vehicle);
  const [location, setLocation] = useState("");
  const [estimatedValue, setEstimatedValue] = useState("");
  const [isOpenForBarter, setIsOpenForBarter] = useState(true);
  const [requestedCash, setRequestedCash] = useState("");
  const [acceptedTypes, setAcceptedTypes] = useState<string[]>([]);

  const [aiValue, setAiValue] = useState<number | null>(null);
  const [aiLoading, setAiLoading] = useState(false);

  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState(false);

  // Redirect to login if not authenticated
  useEffect(() => {
    if (user === null) router.push("/auth/login");
  }, [user, router]);

  // Debounced AI valuation
  const fetchValuation = useCallback(async (desc: string, type: AssetType) => {
    if (desc.length < 10) { setAiValue(null); return; }
    setAiLoading(true);
    try {
      const { data } = await api.post("/api/valuation/estimate", {
        assetType: type,
        description: desc,
      });
      setAiValue(data.estimatedValue);
    } catch {
      setAiValue(null);
    } finally {
      setAiLoading(false);
    }
  }, []);

  useEffect(() => {
    const t = setTimeout(() => fetchValuation(description, assetType), 800);
    return () => clearTimeout(t);
  }, [description, assetType, fetchValuation]);

  function toggleAcceptedType(label: string) {
    setAcceptedTypes((prev) =>
      prev.includes(label) ? prev.filter((t) => t !== label) : [...prev, label]
    );
  }

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    if (!user) return;
    setError("");
    setSubmitting(true);

    try {
      const value = estimatedValue ? parseFloat(estimatedValue) : (aiValue ?? 0);
      await api.post("/api/adverts", {
        userId: user.id,
        title,
        description,
        assetType,
        estimatedValue: value,
        isOpenForBarter,
        location: location || null,
        requestedCashAmount: requestedCash ? parseFloat(requestedCash) : null,
        acceptedAssetTypes: acceptedTypes.join(",") || null,
        useSmartValuator: false,
      });
      setSuccess(true);
      setTimeout(() => router.push("/dashboard"), 1500);
    } catch {
      setError("İlan oluşturulurken bir hata oluştu. Lütfen tekrar deneyin.");
    } finally {
      setSubmitting(false);
    }
  }

  if (!user) return null;

  return (
    <div className="max-w-5xl mx-auto px-4 py-10">
      <div className="mb-8">
        <h1 className="text-3xl font-bold mb-1">
          Yeni <span className="text-gradient-gold">Takas İlanı</span> Oluştur
        </h1>
        <p className="text-gray-400 text-sm">Varlığını tanımla, AI değerleme asistanı piyasa fiyatını otomatik hesaplayacak.</p>
      </div>

      {success && (
        <div className="flex items-center gap-2 p-4 rounded-xl bg-emerald-500/10 border border-emerald-500/20 text-emerald-400 mb-6">
          <CheckCircle2 className="w-5 h-5" />
          İlanın başarıyla oluşturuldu! Dashboard'a yönlendiriliyorsun...
        </div>
      )}

      {error && (
        <div className="flex items-center gap-2 p-4 rounded-xl bg-red-500/10 border border-red-500/20 text-red-400 mb-6">
          <AlertCircle className="w-5 h-5" />
          {error}
        </div>
      )}

      <form onSubmit={handleSubmit}>
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          {/* Sol — ana form */}
          <div className="lg:col-span-2 space-y-6">

            {/* Varlık Türü */}
            <div className="glass-card rounded-xl p-6">
              <h2 className="font-bold mb-4 text-sm text-gray-400 uppercase tracking-wider">Varlık Türü</h2>
              <div className="grid grid-cols-3 sm:grid-cols-6 gap-2">
                {ALL_ASSET_TYPES.map((type) => (
                  <button
                    key={type}
                    type="button"
                    onClick={() => setAssetType(type)}
                    className={`flex flex-col items-center gap-1 p-3 rounded-xl border transition-all ${
                      assetType === type
                        ? "bg-gold/15 border-gold/40 text-gold"
                        : "bg-white/5 border-glass-border text-gray-400 hover:border-gold/20 hover:text-gray-200"
                    }`}
                  >
                    <span className="text-2xl">{ASSET_ICONS[type]}</span>
                    <span className="text-xs font-medium">{AssetTypeLabels[type]}</span>
                  </button>
                ))}
              </div>
            </div>

            {/* Temel Bilgiler */}
            <div className="glass-card rounded-xl p-6 space-y-4">
              <h2 className="font-bold mb-2 text-sm text-gray-400 uppercase tracking-wider">İlan Bilgileri</h2>

              <div>
                <label className="block text-sm font-medium mb-1.5">İlan Başlığı <span className="text-red-400">*</span></label>
                <input
                  type="text"
                  value={title}
                  onChange={(e) => setTitle(e.target.value)}
                  placeholder={`Örn: 2022 Model BMW 320i, 45.000 km`}
                  className="w-full px-4 py-2.5 rounded-xl bg-white/5 border border-glass-border focus:border-gold/50 focus:ring-1 focus:ring-gold/20 outline-none text-sm transition-all"
                  required
                />
              </div>

              <div>
                <label className="block text-sm font-medium mb-1.5">Açıklama <span className="text-red-400">*</span></label>
                <textarea
                  value={description}
                  onChange={(e) => setDescription(e.target.value)}
                  placeholder="Varlığının detaylarını yaz. AI değerleme için ne kadar detaylı olursa o kadar iyi sonuç alırsın."
                  rows={4}
                  className="w-full px-4 py-2.5 rounded-xl bg-white/5 border border-glass-border focus:border-gold/50 focus:ring-1 focus:ring-gold/20 outline-none text-sm transition-all resize-none"
                  required
                />
                {description.length > 0 && description.length < 10 && (
                  <p className="text-xs text-amber-400 mt-1">AI değerleme için en az 10 karakter gir.</p>
                )}
              </div>

              <div>
                <label className="block text-sm font-medium mb-1.5">
                  <MapPin className="w-3.5 h-3.5 inline mr-1" />
                  Konum
                </label>
                <input
                  type="text"
                  value={location}
                  onChange={(e) => setLocation(e.target.value)}
                  placeholder="İstanbul, Kadıköy"
                  className="w-full px-4 py-2.5 rounded-xl bg-white/5 border border-glass-border focus:border-gold/50 focus:ring-1 focus:ring-gold/20 outline-none text-sm transition-all"
                />
              </div>
            </div>

            {/* Takas Tercihleri */}
            <div className="glass-card rounded-xl p-6 space-y-4">
              <h2 className="font-bold mb-2 text-sm text-gray-400 uppercase tracking-wider">Takas Tercihleri</h2>

              <div className="flex items-center justify-between p-3 rounded-xl bg-white/5 border border-glass-border">
                <div>
                  <p className="font-medium text-sm">Takasa Açık</p>
                  <p className="text-xs text-gray-500">Başka varlıklarla takasa izin ver</p>
                </div>
                <button
                  type="button"
                  onClick={() => setIsOpenForBarter(!isOpenForBarter)}
                  className={`relative w-11 h-6 rounded-full transition-colors ${isOpenForBarter ? "bg-gold" : "bg-white/20"}`}
                >
                  <span className={`absolute top-0.5 w-5 h-5 rounded-full bg-white shadow transition-transform ${isOpenForBarter ? "translate-x-5" : "translate-x-0.5"}`} />
                </button>
              </div>

              {isOpenForBarter && (
                <>
                  <div>
                    <label className="block text-sm font-medium mb-2">
                      <Tag className="w-3.5 h-3.5 inline mr-1" />
                      Kabul Ettiğin Varlık Türleri
                    </label>
                    <div className="flex flex-wrap gap-2">
                      {ALL_ASSET_TYPES.map((type) => {
                        const label = AssetTypeLabels[type];
                        const active = acceptedTypes.includes(label);
                        return (
                          <button
                            key={type}
                            type="button"
                            onClick={() => toggleAcceptedType(label)}
                            className={`px-3 py-1.5 rounded-lg text-xs font-medium border transition-all ${
                              active
                                ? "bg-gold/15 border-gold/40 text-gold"
                                : "bg-white/5 border-glass-border text-gray-400 hover:border-gold/20"
                            }`}
                          >
                            {ASSET_ICONS[type]} {label}
                          </button>
                        );
                      })}
                    </div>
                  </div>

                  <div>
                    <label className="block text-sm font-medium mb-1.5">
                      <ArrowRightLeft className="w-3.5 h-3.5 inline mr-1" />
                      İstenen Ek Nakit (₺) — Opsiyonel
                    </label>
                    <input
                      type="number"
                      value={requestedCash}
                      onChange={(e) => setRequestedCash(e.target.value)}
                      placeholder="0"
                      min="0"
                      className="w-full px-4 py-2.5 rounded-xl bg-white/5 border border-glass-border focus:border-gold/50 outline-none text-sm transition-all"
                    />
                  </div>
                </>
              )}
            </div>
          </div>

          {/* Sağ — AI Değerleme + özet */}
          <div className="space-y-4">
            {/* AI Değerleme */}
            <div className={`glass-card rounded-xl p-5 border-2 transition-colors ${aiValue ? "border-gold/30" : "border-glass-border"}`}>
              <h2 className="font-bold text-sm mb-4 flex items-center gap-2">
                <Sparkles className="w-4 h-4 text-gold" />
                AI Değerleme Asistanı
              </h2>

              {aiLoading ? (
                <div className="flex items-center gap-2 py-4 justify-center text-gray-400 text-sm">
                  <Loader2 className="w-4 h-4 animate-spin" />
                  Piyasa analizi yapılıyor...
                </div>
              ) : aiValue ? (
                <div>
                  <p className="text-xs text-gray-500 mb-1">Tahmini Piyasa Değeri</p>
                  <p className="text-2xl font-bold text-gradient-gold mb-3">{formatPrice(aiValue)}</p>
                  <button
                    type="button"
                    onClick={() => setEstimatedValue(String(aiValue))}
                    className="w-full py-2 rounded-lg bg-gold/10 text-gold text-sm font-medium hover:bg-gold/20 transition-colors border border-gold/20"
                  >
                    Bu Değeri Kullan
                  </button>
                </div>
              ) : (
                <p className="text-xs text-gray-500 py-4 text-center">
                  Açıklamayı doldurduğunda AI otomatik değer hesaplayacak.
                </p>
              )}
            </div>

            {/* Manuel Değer */}
            <div className="glass-card rounded-xl p-5">
              <label className="block text-sm font-medium mb-1.5">
                Tahmini Değer (₺) <span className="text-red-400">*</span>
              </label>
              <input
                type="number"
                value={estimatedValue}
                onChange={(e) => setEstimatedValue(e.target.value)}
                placeholder={aiValue ? String(aiValue) : "0"}
                min="1"
                className="w-full px-4 py-2.5 rounded-xl bg-white/5 border border-glass-border focus:border-gold/50 outline-none text-sm transition-all"
                required={!aiValue}
              />
              <p className="text-xs text-gray-500 mt-1.5">AI değerini onaylamadıysan manuel gir.</p>
            </div>

            {/* Özet */}
            {(title || assetType !== undefined) && (
              <div className="glass-card rounded-xl p-5 border border-gold/20">
                <h3 className="text-xs font-bold text-gray-400 uppercase tracking-wider mb-3">Özet</h3>
                <div className="space-y-2 text-sm">
                  <div className="flex items-center gap-2">
                    <span className="text-lg">{ASSET_ICONS[assetType]}</span>
                    <span className="font-medium">{AssetTypeLabels[assetType]}</span>
                  </div>
                  {title && <p className="text-gray-300 line-clamp-2">{title}</p>}
                  {location && (
                    <p className="text-gray-500 flex items-center gap-1">
                      <MapPin className="w-3 h-3" /> {location}
                    </p>
                  )}
                  {(estimatedValue || aiValue) && (
                    <p className="text-gradient-gold font-bold">
                      {formatPrice(Number(estimatedValue) || aiValue || 0)}
                    </p>
                  )}
                </div>
              </div>
            )}

            {/* Submit */}
            <button
              type="submit"
              disabled={submitting || success}
              className="w-full flex items-center justify-center gap-2 py-3.5 rounded-xl bg-gold text-black font-bold hover:bg-gold-dark transition-all hover:scale-[1.02] disabled:opacity-50 disabled:scale-100"
            >
              {submitting ? (
                <><Loader2 className="w-4 h-4 animate-spin" /> Oluşturuluyor...</>
              ) : (
                <>İlanı Yayınla <ChevronRight className="w-4 h-4" /></>
              )}
            </button>
          </div>
        </div>
      </form>
    </div>
  );
}
