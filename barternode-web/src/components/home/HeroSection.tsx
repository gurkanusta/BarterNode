"use client";
import Link from "next/link";
import { ArrowRight, Shield, Zap, BarChart3 } from "lucide-react";

export default function HeroSection() {
  return (
    <section className="relative overflow-hidden">
      {/* Background decoration */}
      <div className="absolute inset-0 -z-10">
        <div className="absolute top-20 left-1/4 w-72 h-72 bg-gold/10 rounded-full blur-3xl" />
        <div className="absolute bottom-10 right-1/4 w-96 h-96 bg-amber-500/5 rounded-full blur-3xl" />
      </div>

      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-20 lg:py-32">
        <div className="text-center max-w-4xl mx-auto">
          {/* Badge */}
          <div className="inline-flex items-center gap-2 px-4 py-1.5 rounded-full bg-gold/10 border border-gold/20 text-gold text-sm font-medium mb-8">
            <Zap className="w-4 h-4" />
            Türkiye&apos;nin İlk P2P Takas Platformu
          </div>

          {/* Main heading */}
          <h1 className="text-4xl sm:text-5xl lg:text-6xl font-extrabold tracking-tight mb-6">
            Nakit Sıkışıklığına{" "}
            <span className="text-gradient-gold">Son Ver</span>,{" "}
            <br className="hidden sm:block" />
            Değerini Takasla
          </h1>

          {/* Sub text */}
          <p className="text-lg sm:text-xl text-gray-400 dark:text-gray-400 max-w-2xl mx-auto mb-10 leading-relaxed">
            Gayrimenkul, araç, altın ve hizmetlerini güvenli şekilde takas et.
            AI destekli değerleme, anlık pazarlık ve Escrow güvencesi ile.
          </p>

          {/* CTA buttons */}
          <div className="flex flex-col sm:flex-row items-center justify-center gap-4">
            <Link
              href="/auth/register"
              className="group flex items-center gap-2 px-8 py-3.5 rounded-xl bg-gold text-black font-bold text-lg hover:bg-gold-dark transition-all hover:scale-105 hover:shadow-lg hover:shadow-gold/25"
            >
              Hemen İlan Ver
              <ArrowRight className="w-5 h-5 group-hover:translate-x-1 transition-transform" />
            </Link>
            <Link
              href="#listings"
              className="px-8 py-3.5 rounded-xl border border-glass-border text-gray-300 dark:text-gray-300 font-medium hover:bg-white/5 transition-all"
            >
              İlanları Keşfet
            </Link>
          </div>

          {/* Features row */}
          <div className="grid grid-cols-1 sm:grid-cols-3 gap-6 mt-20">
            {[
              { icon: BarChart3, title: "AI Değerleme", desc: "Varlığının gerçek piyasa değerini anında öğren" },
              { icon: Shield, title: "Escrow Güvence", desc: "Takas sürecinde ödemen güvende" },
              { icon: Zap, title: "Canlı Pazarlık", desc: "Anlık mesajlaşma ve teklif güncelleme" },
            ].map((f) => (
              <div key={f.title} className="glass-card rounded-xl p-6 hover:border-gold/20 transition-colors">
                <f.icon className="w-8 h-8 text-gold mb-3" />
                <h3 className="font-semibold mb-1">{f.title}</h3>
                <p className="text-sm text-gray-400">{f.desc}</p>
              </div>
            ))}
          </div>
        </div>
      </div>
    </section>
  );
}
