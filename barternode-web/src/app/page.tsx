"use client";
import { useEffect, useState } from "react";
import HeroSection from "@/components/home/HeroSection";
import AdvertCard from "@/components/home/AdvertCard";
import api from "@/lib/api";
import type { Advert } from "@/types";
import { Loader2 } from "lucide-react";

export default function HomePage() {
  const [adverts, setAdverts] = useState<Advert[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    async function fetchAdverts() {
      try {
        const { data } = await api.get<Advert[]>("/api/adverts");
        setAdverts(data);
      } catch (err) {
        console.error("İlanlar yüklenemedi:", err);
      } finally {
        setLoading(false);
      }
    }
    fetchAdverts();
  }, []);

  return (
    <div>
      <HeroSection />

      {/* Listings section */}
      <section id="listings" className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-16">
        <div className="flex items-center justify-between mb-10">
          <div>
            <h2 className="text-3xl font-bold">
              Öne Çıkan <span className="text-gradient-gold">Takas İlanları</span>
            </h2>
            <p className="text-gray-400 mt-2">Platformdaki aktif ilanları keşfet</p>
          </div>
        </div>

        {loading ? (
          <div className="flex items-center justify-center py-20">
            <Loader2 className="w-8 h-8 text-gold animate-spin" />
            <span className="ml-3 text-gray-400">İlanlar yükleniyor...</span>
          </div>
        ) : adverts.length === 0 ? (
          <div className="text-center py-20 glass-card rounded-2xl">
            <p className="text-xl text-gray-400">Henüz aktif ilan bulunmuyor.</p>
            <p className="text-sm text-gray-500 mt-2">API bağlantısını kontrol edin (backend çalışıyor mu?)</p>
          </div>
        ) : (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            {adverts.map((advert) => (
              <AdvertCard key={advert.id} advert={advert} />
            ))}
          </div>
        )}
      </section>
    </div>
  );
}
