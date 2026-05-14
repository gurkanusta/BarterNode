"use client";
import { MapPin, Tag, ArrowRightLeft } from "lucide-react";
import Link from "next/link";
import type { Advert } from "@/types";
import { AssetTypeLabels } from "@/types";

const assetImages: Record<number, string> = {
  0: "🏠", // RealEstate
  1: "🚗", // Vehicle
  2: "🛠️", // Service
  3: "🥇", // Gold
  4: "🥈", // Silver
  5: "📦", // Other
};

function formatPrice(value: number): string {
  return new Intl.NumberFormat("tr-TR", { style: "currency", currency: "TRY", maximumFractionDigits: 0 }).format(value);
}

export default function AdvertCard({ advert }: { advert: Advert }) {
  const accepted = advert.acceptedAssetTypes?.split(",").map((s) => s.trim()).filter(Boolean) || [];

  return (
    <div className="glass-card rounded-xl overflow-hidden group hover:border-gold/30 transition-all duration-300 hover:scale-[1.02] hover:shadow-xl hover:shadow-gold/5 flex flex-col">
      {/* Image area */}
      <div className="relative h-48 bg-gradient-to-br from-dark-700 to-dark-600 dark:from-dark-700 dark:to-dark-600 from-gray-100 to-gray-200 flex items-center justify-center">
        <span className="text-7xl">{assetImages[advert.assetType] || "📦"}</span>
        <div className="absolute top-3 right-3 px-2.5 py-1 rounded-lg bg-gold/90 text-black text-xs font-bold">
          {AssetTypeLabels[advert.assetType]}
        </div>
        {advert.isOpenForBarter && (
          <div className="absolute top-3 left-3 px-2.5 py-1 rounded-lg bg-emerald-500/90 text-white text-xs font-bold flex items-center gap-1">
            <ArrowRightLeft className="w-3 h-3" />
            Takasa Açık
          </div>
        )}
      </div>

      {/* Content */}
      <div className="p-5 flex flex-col flex-1">
        <h3 className="font-bold text-lg mb-2 line-clamp-2 group-hover:text-gold transition-colors">
          {advert.title}
        </h3>

        <p className="text-sm text-gray-400 line-clamp-2 mb-4 flex-1">
          {advert.description}
        </p>

        {/* Price */}
        <div className="flex items-center justify-between mb-3">
          <div>
            <p className="text-xs text-gray-500 mb-0.5">Tahmini Piyasa Değeri</p>
            <p className="text-xl font-bold text-gradient-gold">{formatPrice(advert.estimatedValue)}</p>
          </div>
          {advert.requestedCashAmount && advert.requestedCashAmount > 0 && (
            <div className="text-right">
              <p className="text-xs text-gray-500 mb-0.5">+ Nakit İstenen</p>
              <p className="text-sm font-semibold text-amber-400">
                {formatPrice(advert.requestedCashAmount)}
              </p>
            </div>
          )}
        </div>

        {/* Location */}
        {advert.location && (
          <div className="flex items-center gap-1.5 text-sm text-gray-500 mb-3">
            <MapPin className="w-3.5 h-3.5" />
            {advert.location}
          </div>
        )}

        {/* Accepted types */}
        {accepted.length > 0 && (
          <div className="flex flex-wrap gap-1.5 mb-4">
            {accepted.map((t) => (
              <span key={t} className="px-2 py-0.5 rounded-md bg-white/5 dark:bg-white/5 bg-gray-100 border border-glass-border text-xs text-silver">
                <Tag className="w-3 h-3 inline mr-1" />
                {t} İsteniyor
              </span>
            ))}
          </div>
        )}

        {/* CTA */}
        <Link
          href={`/adverts/${advert.id}`}
          className="w-full py-2.5 rounded-xl bg-gold/10 text-gold text-center font-semibold text-sm hover:bg-gold/20 transition-colors border border-gold/20"
        >
          Detay & Teklif Ver
        </Link>
      </div>
    </div>
  );
}
