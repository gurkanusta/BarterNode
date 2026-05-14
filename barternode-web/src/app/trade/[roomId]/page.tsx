"use client";
import { useEffect, useState, useRef, useCallback } from "react";
import { useParams } from "next/navigation";
import { startConnection, stopConnection } from "@/lib/signalr";
import { useAuth } from "@/lib/auth";
import api from "@/lib/api";
import {
  Send, Plus, ArrowRightLeft, TrendingUp, TrendingDown, Minus,
  CheckCircle2, XCircle, MessageSquare, BarChart3, Loader2, Coins
} from "lucide-react";
import type { ChatMessage, OfferUpdate, ValuationResult } from "@/types";

export default function TradeRoomPage() {
  const params = useParams();
  const roomId = params.roomId as string;
  const { user } = useAuth();

  const [messages, setMessages] = useState<ChatMessage[]>([]);
  const [newMessage, setNewMessage] = useState("");
  const [connected, setConnected] = useState(false);

  // Offer state
  const [assetValue, setAssetValue] = useState(1_050_000);
  const [cashAmount, setCashAmount] = useState(100_000);
  const [assetDesc, setAssetDesc] = useState("24 ayar, 300 gram külçe altın");
  const [offerNote, setOfferNote] = useState("");
  const [offerPulse, setOfferPulse] = useState(false);

  // Valuation
  const [myValuation, setMyValuation] = useState<number | null>(null);
  const [theirValuation] = useState(1_200_000); // Karşı tarafın ilan değeri (mock)
  const [goldPrice, setGoldPrice] = useState<number | null>(null);

  const chatRef = useRef<HTMLDivElement>(null);

  const scrollToBottom = useCallback(() => {
    if (chatRef.current) chatRef.current.scrollTop = chatRef.current.scrollHeight;
  }, []);

  // Fetch gold price
  useEffect(() => {
    api.get("/api/valuation/gold-price").then(({ data }) => setGoldPrice(data.pricePerGram)).catch(() => {});
  }, []);

  // Calculate valuation
  useEffect(() => {
    setMyValuation(assetValue + cashAmount);
  }, [assetValue, cashAmount]);

  // SignalR connection
  useEffect(() => {
    let mounted = true;

    async function connect() {
      try {
        const conn = await startConnection();
        if (!mounted) return;
        setConnected(true);

        await conn.invoke("JoinTradeRoom", roomId);

        conn.on("ReceiveMessage", (data: ChatMessage) => {
          setMessages((prev) => [...prev, { ...data, isMine: data.connectionId === conn.connectionId }]);
          setTimeout(scrollToBottom, 50);
        });

        conn.on("OfferUpdated", (data: OfferUpdate) => {
          setAssetValue(data.newAssetValue);
          setCashAmount(data.newCashAmount);
          if (data.assetDescription) setAssetDesc(data.assetDescription);
          setOfferPulse(true);
          setTimeout(() => setOfferPulse(false), 4500);
          setMessages((prev) => [
            ...prev,
            {
              connectionId: data.connectionId,
              message: `📊 Teklif güncellendi: ${formatPrice(data.newAssetValue)} varlık + ${formatPrice(data.newCashAmount)} nakit${data.note ? ` — "${data.note}"` : ""}`,
              timestamp: data.timestamp,
              isMine: false,
            },
          ]);
          setTimeout(scrollToBottom, 50);
        });

        conn.on("DealAccepted", (data: { message: string; timestamp: string }) => {
          setMessages((prev) => [...prev, { connectionId: "system", message: `✅ ${data.message}`, timestamp: data.timestamp }]);
          setTimeout(scrollToBottom, 50);
        });

        conn.on("DealRejected", (data: { message: string; timestamp: string }) => {
          setMessages((prev) => [...prev, { connectionId: "system", message: `❌ ${data.message}`, timestamp: data.timestamp }]);
          setTimeout(scrollToBottom, 50);
        });

        conn.on("UserJoined", (data: { message: string; timestamp: string }) => {
          setMessages((prev) => [...prev, { connectionId: "system", message: `👋 ${data.message}`, timestamp: data.timestamp }]);
        });
      } catch (err) {
        console.error("SignalR bağlantı hatası:", err);
      }
    }

    connect();
    return () => { mounted = false; stopConnection(); };
  }, [roomId, scrollToBottom]);

  async function sendMessage() {
    if (!newMessage.trim() || !connected) return;
    try {
      const conn = await startConnection();
      await conn.invoke("SendMessage", roomId, newMessage);
      setNewMessage("");
    } catch (err) {
      console.error("Mesaj gönderilemedi:", err);
    }
  }

  async function sendOfferUpdate() {
    if (!connected) return;
    try {
      const conn = await startConnection();
      await conn.invoke("UpdateOffer", roomId, assetValue, cashAmount, assetDesc, offerNote);
      setOfferNote("");
      setOfferPulse(true);
      setTimeout(() => setOfferPulse(false), 4500);
    } catch (err) {
      console.error("Teklif gönderilemedi:", err);
    }
  }

  async function handleAccept() {
    const conn = await startConnection();
    await conn.invoke("AcceptDeal", roomId);
  }

  async function handleReject() {
    const conn = await startConnection();
    await conn.invoke("RejectDeal", roomId);
  }

  const totalOffer = assetValue + cashAmount;
  const diff = totalOffer - theirValuation;
  const diffPct = ((diff / theirValuation) * 100).toFixed(1);
  const isFair = Math.abs(diff / theirValuation) <= 0.15;

  return (
    <div className="max-w-7xl mx-auto px-4 py-6 h-[calc(100vh-4rem)]">
      {/* Header */}
      <div className="flex items-center justify-between mb-4">
        <div>
          <h1 className="text-2xl font-bold flex items-center gap-2">
            <ArrowRightLeft className="w-6 h-6 text-gold" />
            Canlı Pazarlık Odası
          </h1>
          <p className="text-sm text-gray-400">
            Oda: {roomId.substring(0, 8)}... •{" "}
            <span className={connected ? "text-emerald-400" : "text-red-400"}>
              {connected ? "● Bağlı" : "● Bağlantı kuruluyor..."}
            </span>
          </p>
        </div>
        <div className="flex gap-2">
          <button onClick={handleAccept} className="flex items-center gap-1.5 px-4 py-2 rounded-xl bg-emerald-500/10 text-emerald-400 border border-emerald-500/20 text-sm font-medium hover:bg-emerald-500/20 transition-colors">
            <CheckCircle2 className="w-4 h-4" /> Anlaşma
          </button>
          <button onClick={handleReject} className="flex items-center gap-1.5 px-4 py-2 rounded-xl bg-red-500/10 text-red-400 border border-red-500/20 text-sm font-medium hover:bg-red-500/20 transition-colors">
            <XCircle className="w-4 h-4" /> Reddet
          </button>
        </div>
      </div>

      {/* Split panels */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-4 h-[calc(100%-5rem)]">
        {/* ══ SOL PANEL — Varlık & Değerleme ══ */}
        <div className="flex flex-col gap-4 overflow-y-auto">
          {/* Varlıklar tablosu */}
          <div className="glass-card rounded-xl p-5">
            <h2 className="font-bold text-lg mb-4 flex items-center gap-2">
              <BarChart3 className="w-5 h-5 text-gold" /> Takasa Konu Varlıklar
            </h2>
            <div className="space-y-3">
              <div className="flex justify-between items-center p-3 rounded-lg bg-white/5 border border-glass-border">
                <div>
                  <p className="text-sm text-gray-400">İlan Sahibinin Varlığı</p>
                  <p className="font-semibold">2021 Model Honda Civic</p>
                </div>
                <p className="text-xl font-bold text-gradient-gold">{formatPrice(theirValuation)}</p>
              </div>
              <div className={`flex justify-between items-center p-3 rounded-lg bg-white/5 border border-glass-border transition-all ${offerPulse ? "animate-offer-pulse border-gold/40" : ""}`}>
                <div>
                  <p className="text-sm text-gray-400">Sizin Teklifiniz</p>
                  <p className="font-semibold">{assetDesc}</p>
                </div>
                <div className="text-right">
                  <p className="text-xl font-bold text-gradient-gold">{formatPrice(totalOffer)}</p>
                  <p className="text-xs text-gray-500">{formatPrice(assetValue)} varlık + {formatPrice(cashAmount)} nakit</p>
                </div>
              </div>
            </div>
          </div>

          {/* AI Değerleme Widget */}
          <div className={`glass-card rounded-xl p-5 border-2 transition-colors ${isFair ? "border-emerald-500/30" : "border-red-500/30"}`}>
            <h2 className="font-bold mb-4 flex items-center gap-2">
              <Coins className="w-5 h-5 text-gold" /> AI Değerleme Asistanı
            </h2>
            <div className="flex items-center justify-between mb-4">
              <div className="text-center flex-1">
                <p className="text-xs text-gray-500 mb-1">İlan Değeri</p>
                <p className="text-2xl font-bold">{formatPrice(theirValuation)}</p>
              </div>
              <div className="px-4">
                <div className={`w-16 h-16 rounded-full flex items-center justify-center text-2xl font-bold ${isFair ? "bg-emerald-500/20 text-emerald-400" : "bg-red-500/20 text-red-400"}`}>
                  {isFair ? "✓" : "!"}
                </div>
              </div>
              <div className="text-center flex-1">
                <p className="text-xs text-gray-500 mb-1">Teklif Toplamı</p>
                <p className="text-2xl font-bold">{formatPrice(totalOffer)}</p>
              </div>
            </div>
            <div className={`p-3 rounded-lg text-center text-sm font-medium ${isFair ? "bg-emerald-500/10 text-emerald-400" : "bg-red-500/10 text-red-400"}`}>
              {diff > 0 ? <TrendingUp className="w-4 h-4 inline mr-1" /> : <TrendingDown className="w-4 h-4 inline mr-1" />}
              Fark: {formatPrice(Math.abs(diff))} ({diff > 0 ? "+" : ""}{diffPct}%) — {isFair ? "Adil Teklif" : "Dengesiz Teklif"}
            </div>
            {goldPrice && (
              <p className="text-xs text-gray-500 mt-3 text-center">Anlık Altın: {formatPrice(goldPrice)}/gr</p>
            )}
          </div>
        </div>

        {/* ══ SAĞ PANEL — Chat & Teklif Güncelleme ══ */}
        <div className="flex flex-col gap-4 h-full">
          {/* Chat */}
          <div className="glass-card rounded-xl flex flex-col flex-1 min-h-0">
            <div className="px-5 py-3 border-b border-glass-border flex items-center gap-2">
              <MessageSquare className="w-4 h-4 text-gold" />
              <h2 className="font-bold">Anlık Mesajlaşma</h2>
            </div>
            <div ref={chatRef} className="flex-1 overflow-y-auto p-4 space-y-3 min-h-0">
              {messages.length === 0 && (
                <p className="text-center text-gray-500 text-sm py-8">Henüz mesaj yok. Pazarlığa başlayın!</p>
              )}
              {messages.map((msg, i) => (
                <div key={i} className={`animate-slide-up ${msg.connectionId === "system" ? "text-center" : msg.isMine ? "flex justify-end" : "flex justify-start"}`}>
                  {msg.connectionId === "system" ? (
                    <span className="inline-block px-3 py-1.5 rounded-full bg-white/5 text-xs text-gray-400">{msg.message}</span>
                  ) : (
                    <div className={`max-w-[80%] px-4 py-2.5 rounded-2xl text-sm ${msg.isMine ? "bg-gold/20 text-white rounded-br-md" : "bg-white/5 text-gray-200 rounded-bl-md"}`}>
                      <p>{msg.message}</p>
                      <p className="text-[10px] text-gray-500 mt-1">{new Date(msg.timestamp).toLocaleTimeString("tr-TR")}</p>
                    </div>
                  )}
                </div>
              ))}
            </div>
            <div className="p-3 border-t border-glass-border">
              <div className="flex gap-2">
                <input
                  type="text"
                  value={newMessage}
                  onChange={(e) => setNewMessage(e.target.value)}
                  onKeyDown={(e) => e.key === "Enter" && sendMessage()}
                  placeholder="Mesajınızı yazın..."
                  className="flex-1 px-4 py-2 rounded-xl bg-white/5 border border-glass-border focus:border-gold/50 outline-none text-sm"
                />
                <button onClick={sendMessage} className="px-4 py-2 rounded-xl bg-gold text-black font-medium hover:bg-gold-dark transition-colors">
                  <Send className="w-4 h-4" />
                </button>
              </div>
            </div>
          </div>

          {/* Teklif Güncelleme Paneli */}
          <div className="glass-card rounded-xl p-5">
            <h2 className="font-bold mb-4 flex items-center gap-2">
              <ArrowRightLeft className="w-4 h-4 text-gold" /> Teklif Güncelle
            </h2>
            <div className="grid grid-cols-2 gap-3 mb-3">
              <div>
                <label className="text-xs text-gray-400 mb-1 block">Varlık Değeri (₺)</label>
                <input type="number" value={assetValue} onChange={(e) => setAssetValue(Number(e.target.value))}
                  className="w-full px-3 py-2 rounded-lg bg-white/5 border border-glass-border text-sm outline-none focus:border-gold/50" />
              </div>
              <div>
                <label className="text-xs text-gray-400 mb-1 block">Nakit (₺)</label>
                <input type="number" value={cashAmount} onChange={(e) => setCashAmount(Number(e.target.value))}
                  className="w-full px-3 py-2 rounded-lg bg-white/5 border border-glass-border text-sm outline-none focus:border-gold/50" />
              </div>
            </div>
            {/* Quick buttons */}
            <div className="flex flex-wrap gap-2 mb-3">
              <button onClick={() => setCashAmount((p) => p + 50000)} className="flex items-center gap-1 px-3 py-1.5 rounded-lg bg-emerald-500/10 text-emerald-400 text-xs font-medium hover:bg-emerald-500/20 border border-emerald-500/20 transition-colors">
                <Plus className="w-3 h-3" /> 50.000₺ Nakit
              </button>
              <button onClick={() => setCashAmount((p) => Math.max(0, p - 50000))} className="flex items-center gap-1 px-3 py-1.5 rounded-lg bg-red-500/10 text-red-400 text-xs font-medium hover:bg-red-500/20 border border-red-500/20 transition-colors">
                <Minus className="w-3 h-3" /> 50.000₺ Nakit
              </button>
              <button onClick={() => { if (goldPrice) setAssetValue((p) => p + goldPrice * 50); }} className="flex items-center gap-1 px-3 py-1.5 rounded-lg bg-gold/10 text-gold text-xs font-medium hover:bg-gold/20 border border-gold/20 transition-colors">
                <Plus className="w-3 h-3" /> 50gr Altın
              </button>
            </div>
            <input
              type="text" value={offerNote} onChange={(e) => setOfferNote(e.target.value)}
              placeholder="Not ekle (opsiyonel)..."
              className="w-full px-3 py-2 rounded-lg bg-white/5 border border-glass-border text-sm outline-none focus:border-gold/50 mb-3"
            />
            <button onClick={sendOfferUpdate} disabled={!connected}
              className="w-full py-2.5 rounded-xl bg-gold text-black font-bold hover:bg-gold-dark transition-all hover:scale-[1.02] disabled:opacity-50 flex items-center justify-center gap-2">
              {!connected ? <Loader2 className="w-4 h-4 animate-spin" /> : <Send className="w-4 h-4" />}
              Teklifi Gönder
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}

function formatPrice(v: number) {
  return new Intl.NumberFormat("tr-TR", { style: "currency", currency: "TRY", maximumFractionDigits: 0 }).format(v);
}
