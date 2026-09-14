import { useState, useEffect, useRef } from "react";
import {
  Anchor,
  Wrench,
  Shield,
  Clock,
  Star,
  Phone,
  Mail,
  MapPin,
  ChevronDown,
  ArrowRight,
  Zap,
  Settings,
  Package,
  AlertTriangle,
  CheckCircle,
  Menu,
  X,
  FileText,
  Users,
  Award,
  HeartHandshake,
} from "lucide-react";

interface LandingPageProps {
  onLoginClick: () => void;
}

const NAV_LINKS = [
  { label: "Mission", href: "#mission" },
  { label: "Services", href: "#services" },
  { label: "Why Us", href: "#why-us" },
  { label: "Reviews", href: "#reviews" },
  { label: "Contact", href: "#contact" },
];

const STATS = [
  { value: "15+", label: "Years Experience", icon: Award },
  { value: "500+", label: "Engines Serviced", icon: Settings },
  { value: "200+", label: "Happy Clients", icon: Users },
  { value: "24/7", label: "Emergency Support", icon: Zap },
];

const SERVICES = [
  {
    category: "Maintenance",
    icon: Wrench,
    color: "#06B6D4",
    headline: "Scheduled Maintenance",
    description:
      "Comprehensive oil changes, filter replacements, fluid checks, and full engine tune-ups to keep your vessel running at peak performance season after season.",
    features: ["Oil & filter changes", "Cooling system checks", "Fuel system service"],
  },
  {
    category: "Repair",
    icon: Settings,
    color: "#F59E0B",
    headline: "Engine Repair",
    description:
      "From minor fixes to complete overhauls — our certified technicians diagnose and repair all marine engine faults with precision and lasting reliability.",
    features: ["Diagnosis & fault-finding", "Component replacement", "Sea trial testing"],
  },
  {
    category: "Parts",
    icon: Package,
    color: "#10B981",
    headline: "Genuine Parts Supply",
    description:
      "We stock OEM-certified parts for all major marine engine brands. Every part installed comes with a manufacturer warranty and full documentation.",
    features: ["OEM-certified stock", "All major brands", "Parts warranty included"],
  },
  {
    category: "Labor",
    icon: Users,
    color: "#8B5CF6",
    headline: "Professional Labor",
    description:
      "Transparent, time-based labor rates with no hidden fees. Our technicians are trained to industry standards and document every hour worked.",
    features: ["Hourly rate transparency", "Certified technicians", "Full work logs"],
  },
  {
    category: "Inspection",
    icon: Shield,
    color: "#06B6D4",
    headline: "Safety Inspection",
    description:
      "Pre-season, annual, and compliance inspections covering engines, fuel systems, electrical, cooling, and safety equipment to SAMSA standards.",
    features: ["SAMSA compliance", "Pre-purchase surveys", "Insurance-ready reports"],
  },
  {
    category: "Emergency",
    icon: AlertTriangle,
    color: "#EF4444",
    headline: "Emergency Response",
    description:
      "Engine failure never waits for business hours. Our emergency team is on call around the clock to get you back underway safely and swiftly.",
    features: ["24/7 on-call team", "Rapid deployment", "Dockside & at-sea service"],
  },
];

const WHY_US = [
  {
    icon: Award,
    title: "Certified Marine Technicians",
    description:
      "Every member of our team holds formal marine engine certifications. We train continuously to stay ahead of evolving engine technology.",
  },
  {
    icon: FileText,
    title: "Transparent ZAR Invoicing",
    description:
      "All invoices are itemised in South African Rand with 15% VAT clearly shown. No surprises — you approve costs before any work begins.",
  },
  {
    icon: Shield,
    title: "OEM Parts Guarantee",
    description:
      "We use only genuine, manufacturer-approved parts. Every component we install is traceable, warranted, and documented in your service record.",
  },
  {
    icon: Clock,
    title: "Rapid Turnaround",
    description:
      "We understand that downtime costs money. Our workshop is optimised for fast, thorough service so you spend more time on the water.",
  },
  {
    icon: HeartHandshake,
    title: "Owner-Direct Communication",
    description:
      "Our digital management platform gives you real-time visibility into your engine's health, service history, and upcoming maintenance — always in your hands.",
  },
  {
    icon: Zap,
    title: "24/7 Emergency Support",
    description:
      "Marine emergencies don't keep office hours. Our emergency response team is available around the clock, every day of the year.",
  },
];

const REVIEWS = [
  {
    name: "Capt. James Morgan",
    vessel: "Sea Voyager — Bayliner 45",
    rating: 5,
    date: "March 2026",
    text: "Seagull Engine diagnosed a persistent overheating fault that two other workshops couldn't find. The digital invoicing and service records are incredibly professional. I won't trust my engines to anyone else.",
    location: "Cape Town, WC",
  },
  {
    name: "Sandra Botha",
    vessel: "Southern Star — Hatteras 58",
    rating: 5,
    date: "January 2026",
    text: "I called at 11 PM with a generator failure the night before a charter. The emergency team was at the marina by midnight and had everything running by 3 AM. Absolutely extraordinary service.",
    location: "Hout Bay, WC",
  },
  {
    name: "Riaan van der Merwe",
    vessel: "Afrikaaner Pride — Viking 52",
    rating: 5,
    date: "February 2026",
    text: "The transparent pricing was refreshing. I approved every line item before work started and the final invoice matched the quote exactly — with VAT itemised perfectly. Pure professionalism.",
    location: "Simon's Town, WC",
  },
  {
    name: "Dr. Thabo Nkosi",
    vessel: "Ubuntu — Sunseeker 68",
    rating: 5,
    date: "December 2025",
    text: "As a new boat owner I was nervous about maintenance costs. The team walked me through every service item, explained what was needed and why. Educational, honest, and excellent value.",
    location: "Waterfront, CPT",
  },
  {
    name: "Michelle Ferreira",
    vessel: "Calypso — Princess V65",
    rating: 4,
    date: "April 2026",
    text: "Incredibly knowledgeable staff and the customer portal showing my engine data is a game-changer. Booked the full annual service and the scheduling was smooth and timely.",
    location: "Langebaan, WC",
  },
  {
    name: "Pieter & Anné Louw",
    vessel: "Windvanger — Jeanneau Merry Fisher",
    rating: 5,
    date: "November 2025",
    text: "After years of mediocre workshop experiences we finally found a team that treats our boat like their own. The pre-season inspection report was thorough, clear, and SAMSA-compliant.",
    location: "Knysna, WC",
  },
];

function StarRating({ count }: { count: number }) {
  return (
    <div className="flex gap-0.5">
      {Array.from({ length: 5 }).map((_, i) => (
        <Star
          key={i}
          className="w-4 h-4"
          fill={i < count ? "#F59E0B" : "none"}
          stroke={i < count ? "#F59E0B" : "#4B5563"}
        />
      ))}
    </div>
  );
}

function WaveDivider({ flip = false, color = "#0D1B2A" }: { flip?: boolean; color?: string }) {
  return (
    <div
      className="w-full overflow-hidden leading-none"
      style={{ transform: flip ? "scaleY(-1)" : "none", lineHeight: 0 }}
    >
      <svg viewBox="0 0 1440 60" xmlns="http://www.w3.org/2000/svg" preserveAspectRatio="none" className="w-full" style={{ display: "block", height: 60 }}>
        <path
          d="M0,30 C360,60 1080,0 1440,30 L1440,60 L0,60 Z"
          fill={color}
        />
      </svg>
    </div>
  );
}

export function LandingPage({ onLoginClick }: LandingPageProps) {
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);
  const [scrolled, setScrolled] = useState(false);
  const [contactForm, setContactForm] = useState({
    name: "",
    email: "",
    subject: "",
    message: "",
    submitted: false,
  });
  const heroRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    const onScroll = () => setScrolled(window.scrollY > 60);
    window.addEventListener("scroll", onScroll, { passive: true });
    return () => window.removeEventListener("scroll", onScroll);
  }, []);

  const scrollTo = (href: string) => {
    setMobileMenuOpen(false);
    const el = document.querySelector(href);
    if (el) el.scrollIntoView({ behavior: "smooth", block: "start" });
  };

  const handleContactSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    setContactForm((f) => ({ ...f, submitted: true }));
  };

  const sectionLabel = (num: string, text: string) => (
    <div className="flex items-center gap-3 mb-4">
      <span
        style={{
          fontFamily: "'DM Mono', monospace",
          fontSize: "0.75rem",
          color: "#06B6D4",
          letterSpacing: "0.15em",
          fontWeight: 500,
        }}
      >
        {num}
      </span>
      <div className="h-px flex-1 max-w-12" style={{ backgroundColor: "#06B6D4", opacity: 0.5 }} />
      <span
        style={{
          fontFamily: "'DM Mono', monospace",
          fontSize: "0.75rem",
          color: "#06B6D4",
          letterSpacing: "0.15em",
          fontWeight: 500,
          textTransform: "uppercase",
        }}
      >
        {text}
      </span>
    </div>
  );

  return (
    <div
      className="min-h-screen"
      style={{
        fontFamily: "'DM Sans', sans-serif",
        backgroundColor: "#0D1B2A",
        color: "#E8EEF4",
        overflowX: "hidden",
      }}
    >
      {/* ── NAV ─────────────────────────────────────────────── */}
      <nav
        className="fixed top-0 left-0 right-0 z-50 transition-all duration-300"
        style={{
          backgroundColor: scrolled ? "rgba(13,27,42,0.97)" : "transparent",
          backdropFilter: scrolled ? "blur(12px)" : "none",
          borderBottom: scrolled ? "1px solid rgba(6,182,212,0.15)" : "none",
        }}
      >
        <div className="max-w-7xl mx-auto px-6 py-4 flex items-center justify-between">
          <div className="flex items-center gap-3">
            <div
              className="w-9 h-9 rounded-full flex items-center justify-center"
              style={{ backgroundColor: "#06B6D4" }}
            >
              <Anchor className="w-5 h-5 text-white" />
            </div>
            <div>
              <div
                style={{
                  fontFamily: "'Playfair Display', serif",
                  fontSize: "1.1rem",
                  fontWeight: 700,
                  color: "#ffffff",
                  lineHeight: 1.1,
                }}
              >
                Seagull Engine
              </div>
              <div
                style={{
                  fontFamily: "'DM Mono', monospace",
                  fontSize: "0.6rem",
                  color: "#06B6D4",
                  letterSpacing: "0.12em",
                  textTransform: "uppercase",
                }}
              >
                Marine Services
              </div>
            </div>
          </div>

          {/* Desktop links */}
          <div className="hidden md:flex items-center gap-8">
            {NAV_LINKS.map((link) => (
              <button
                key={link.href}
                onClick={() => scrollTo(link.href)}
                className="text-sm transition-colors duration-200"
                style={{ color: "#94A3B8", fontWeight: 400 }}
                onMouseEnter={(e) => (e.currentTarget.style.color = "#06B6D4")}
                onMouseLeave={(e) => (e.currentTarget.style.color = "#94A3B8")}
              >
                {link.label}
              </button>
            ))}
            <button
              onClick={onLoginClick}
              className="px-5 py-2 rounded text-sm font-medium transition-all duration-200"
              style={{
                backgroundColor: "#06B6D4",
                color: "#0D1B2A",
                fontWeight: 600,
              }}
              onMouseEnter={(e) => (e.currentTarget.style.backgroundColor = "#0891B2")}
              onMouseLeave={(e) => (e.currentTarget.style.backgroundColor = "#06B6D4")}
            >
              Client Login
            </button>
          </div>

          {/* Mobile menu toggle */}
          <button
            className="md:hidden p-2"
            onClick={() => setMobileMenuOpen((v) => !v)}
            style={{ color: "#E8EEF4" }}
          >
            {mobileMenuOpen ? <X className="w-6 h-6" /> : <Menu className="w-6 h-6" />}
          </button>
        </div>

        {/* Mobile menu */}
        {mobileMenuOpen && (
          <div
            className="md:hidden px-6 pb-6 flex flex-col gap-4"
            style={{ backgroundColor: "rgba(13,27,42,0.97)" }}
          >
            {NAV_LINKS.map((link) => (
              <button
                key={link.href}
                onClick={() => scrollTo(link.href)}
                className="text-left text-sm py-2"
                style={{ color: "#94A3B8", borderBottom: "1px solid rgba(255,255,255,0.06)" }}
              >
                {link.label}
              </button>
            ))}
            <button
              onClick={onLoginClick}
              className="py-2 rounded text-sm font-semibold"
              style={{ backgroundColor: "#06B6D4", color: "#0D1B2A" }}
            >
              Client Login
            </button>
          </div>
        )}
      </nav>

      {/* ── HERO ─────────────────────────────────────────────── */}
      <section
        ref={heroRef}
        className="relative min-h-screen flex items-center"
        style={{ paddingTop: "80px" }}
      >
        {/* Background image */}
        <div className="absolute inset-0">
          <img
            src="https://images.unsplash.com/photo-1544551763-46a013bb70d5?w=1800&h=1000&fit=crop&auto=format"
            alt="Ocean horizon from a vessel at sea"
            className="w-full h-full object-cover"
            style={{ opacity: 0.25 }}
          />
          <div
            className="absolute inset-0"
            style={{
              background:
                "linear-gradient(135deg, rgba(13,27,42,0.92) 0%, rgba(13,27,42,0.75) 50%, rgba(13,27,42,0.92) 100%)",
            }}
          />
          {/* subtle teal glow at top-right */}
          <div
            className="absolute top-0 right-0 w-1/2 h-1/2 pointer-events-none"
            style={{
              background:
                "radial-gradient(ellipse at top right, rgba(6,182,212,0.12) 0%, transparent 60%)",
            }}
          />
        </div>

        <div className="relative max-w-7xl mx-auto px-6 py-24 grid md:grid-cols-2 gap-12 items-center">
          <div>
            <div className="flex items-center gap-3 mb-6">
              <div className="h-px w-12" style={{ backgroundColor: "#06B6D4" }} />
              <span
                style={{
                  fontFamily: "'DM Mono', monospace",
                  fontSize: "0.7rem",
                  color: "#06B6D4",
                  letterSpacing: "0.2em",
                  textTransform: "uppercase",
                }}
              >
                Est. 2009 · Cape Town, South Africa
              </span>
            </div>

            <h1
              style={{
                fontFamily: "'Playfair Display', serif",
                fontSize: "clamp(2.8rem, 6vw, 4.5rem)",
                fontWeight: 700,
                lineHeight: 1.1,
                color: "#ffffff",
                marginBottom: "1.5rem",
              }}
            >
              Welcome Aboard
              <br />
              <span style={{ color: "#06B6D4" }}>Seagull Engine</span>
            </h1>

            <p
              className="text-lg leading-relaxed mb-8"
              style={{ color: "#94A3B8", maxWidth: "520px", fontWeight: 300 }}
            >
              South Africa's trusted marine engine specialists. We keep your vessel reliable, your
              voyages safe, and your engines performing at their absolute best — from harbour to open
              ocean.
            </p>

            <div className="flex flex-wrap gap-4">
              <button
                onClick={() => scrollTo("#services")}
                className="flex items-center gap-2 px-7 py-3.5 rounded font-semibold transition-all duration-200"
                style={{ backgroundColor: "#06B6D4", color: "#0D1B2A" }}
                onMouseEnter={(e) => {
                  e.currentTarget.style.backgroundColor = "#0891B2";
                  e.currentTarget.style.transform = "translateY(-1px)";
                }}
                onMouseLeave={(e) => {
                  e.currentTarget.style.backgroundColor = "#06B6D4";
                  e.currentTarget.style.transform = "translateY(0)";
                }}
              >
                Explore Our Services
                <ArrowRight className="w-4 h-4" />
              </button>
              <button
                onClick={onLoginClick}
                className="flex items-center gap-2 px-7 py-3.5 rounded font-semibold transition-all duration-200"
                style={{
                  backgroundColor: "transparent",
                  color: "#E8EEF4",
                  border: "1px solid rgba(232,238,244,0.3)",
                }}
                onMouseEnter={(e) => {
                  e.currentTarget.style.borderColor = "#06B6D4";
                  e.currentTarget.style.color = "#06B6D4";
                }}
                onMouseLeave={(e) => {
                  e.currentTarget.style.borderColor = "rgba(232,238,244,0.3)";
                  e.currentTarget.style.color = "#E8EEF4";
                }}
              >
                Client Portal Login
              </button>
            </div>
          </div>

          {/* Hero aside: key assurances */}
          <div className="hidden md:flex flex-col gap-4">
            {[
              { icon: CheckCircle, text: "OEM-certified parts for all major marine brands" },
              { icon: CheckCircle, text: "Transparent ZAR invoicing with 15% VAT included" },
              { icon: CheckCircle, text: "24/7 emergency response — we answer the call" },
              { icon: CheckCircle, text: "SAMSA-compliant safety inspections" },
              { icon: CheckCircle, text: "Digital engine monitoring & service records" },
            ].map((item, i) => (
              <div key={i} className="flex items-start gap-3">
                <item.icon className="w-5 h-5 mt-0.5 shrink-0" style={{ color: "#06B6D4" }} />
                <span style={{ color: "#CBD5E1", fontSize: "0.95rem" }}>{item.text}</span>
              </div>
            ))}
          </div>
        </div>

        {/* Scroll cue */}
        <div className="absolute bottom-10 left-1/2 -translate-x-1/2 flex flex-col items-center gap-2 animate-bounce">
          <span
            style={{
              fontFamily: "'DM Mono', monospace",
              fontSize: "0.65rem",
              color: "#4B5563",
              letterSpacing: "0.15em",
              textTransform: "uppercase",
            }}
          >
            Scroll
          </span>
          <ChevronDown className="w-5 h-5" style={{ color: "#4B5563" }} />
        </div>
      </section>

      {/* ── STATS BAR ────────────────────────────────────────── */}
      <section style={{ backgroundColor: "#0A2236" }}>
        <div className="max-w-7xl mx-auto px-6 py-14 grid grid-cols-2 md:grid-cols-4 gap-8">
          {STATS.map((stat) => (
            <div key={stat.label} className="flex flex-col items-center text-center gap-2">
              <div
                className="w-12 h-12 rounded-full flex items-center justify-center mb-2"
                style={{ backgroundColor: "rgba(6,182,212,0.1)", border: "1px solid rgba(6,182,212,0.25)" }}
              >
                <stat.icon className="w-5 h-5" style={{ color: "#06B6D4" }} />
              </div>
              <div
                style={{
                  fontFamily: "'Playfair Display', serif",
                  fontSize: "2.5rem",
                  fontWeight: 700,
                  color: "#ffffff",
                  lineHeight: 1,
                }}
              >
                {stat.value}
              </div>
              <div style={{ color: "#64748B", fontSize: "0.85rem", fontWeight: 400 }}>
                {stat.label}
              </div>
            </div>
          ))}
        </div>
      </section>

      {/* ── MISSION ──────────────────────────────────────────── */}
      <section id="mission" style={{ backgroundColor: "#0D1B2A", paddingTop: "96px", paddingBottom: "96px" }}>
        <div className="max-w-7xl mx-auto px-6 grid md:grid-cols-2 gap-16 items-center">
          <div>
            {sectionLabel("01", "Our Mission")}
            <h2
              style={{
                fontFamily: "'Playfair Display', serif",
                fontSize: "clamp(2rem, 4vw, 3rem)",
                fontWeight: 700,
                color: "#ffffff",
                lineHeight: 1.2,
                marginBottom: "1.5rem",
              }}
            >
              Keeping South African
              <br />
              <em style={{ color: "#06B6D4", fontStyle: "italic" }}>Vessels at Sea</em>
            </h2>
            <p className="leading-relaxed mb-8" style={{ color: "#94A3B8", fontSize: "1.05rem", fontWeight: 300 }}>
              Seagull Engine was founded on a simple principle: every boat owner deserves expert
              marine engineering delivered with total transparency. We combine deep technical
              expertise with honest communication and a genuine love for the sea.
            </p>

            <div className="flex flex-col gap-6">
              {[
                {
                  num: "I",
                  title: "Technical Excellence",
                  desc: "Our technicians train continuously on the latest marine engine technology. We don't guess — we diagnose, document, and fix with precision.",
                },
                {
                  num: "II",
                  title: "Absolute Transparency",
                  desc: "Every quote is itemised. Every invoice is clear. You approve all work before we begin, and you receive a full service report when we finish.",
                },
                {
                  num: "III",
                  title: "Partnership, Not Transactions",
                  desc: "We track your engine's history, anticipate upcoming needs, and reach out before problems become costly. Your success on the water is ours.",
                },
              ].map((pillar) => (
                <div key={pillar.num} className="flex gap-5">
                  <div
                    className="shrink-0 w-8 h-8 rounded-full flex items-center justify-center text-xs font-medium"
                    style={{
                      backgroundColor: "rgba(6,182,212,0.1)",
                      border: "1px solid rgba(6,182,212,0.3)",
                      color: "#06B6D4",
                      fontFamily: "'DM Mono', monospace",
                    }}
                  >
                    {pillar.num}
                  </div>
                  <div>
                    <div
                      className="font-semibold mb-1"
                      style={{ color: "#E8EEF4", fontSize: "0.95rem" }}
                    >
                      {pillar.title}
                    </div>
                    <div style={{ color: "#64748B", fontSize: "0.9rem", lineHeight: 1.6 }}>
                      {pillar.desc}
                    </div>
                  </div>
                </div>
              ))}
            </div>
          </div>

          {/* Image */}
          <div className="relative">
            <div
              className="absolute -inset-3 rounded-xl opacity-20"
              style={{ background: "linear-gradient(135deg, #06B6D4, #0D1B2A)" }}
            />
            <div className="relative rounded-xl overflow-hidden" style={{ aspectRatio: "4/3" }}>
              <img
                src="https://images.unsplash.com/photo-1605281317010-fe5ffe798166?w=800&h=600&fit=crop&auto=format"
                alt="Marine engine being serviced by a technician"
                className="w-full h-full object-cover"
              />
              <div
                className="absolute inset-0"
                style={{
                  background: "linear-gradient(to top, rgba(13,27,42,0.6) 0%, transparent 60%)",
                }}
              />
              <div className="absolute bottom-6 left-6 right-6">
                <div
                  className="inline-flex items-center gap-2 px-4 py-2 rounded-full text-xs font-medium"
                  style={{
                    backgroundColor: "rgba(6,182,212,0.15)",
                    border: "1px solid rgba(6,182,212,0.3)",
                    color: "#06B6D4",
                    fontFamily: "'DM Mono', monospace",
                    letterSpacing: "0.1em",
                  }}
                >
                  <div className="w-1.5 h-1.5 rounded-full bg-green-400 animate-pulse" />
                  Workshop Operational
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>

      {/* ── WHY CHOOSE US ────────────────────────────────────── */}
      <section
        id="why-us"
        style={{
          backgroundColor: "#071526",
          paddingTop: "96px",
          paddingBottom: "96px",
        }}
      >
        <div className="max-w-7xl mx-auto px-6">
          <div className="text-center mb-14">
            {sectionLabel("02", "Why Choose Us")}
            <h2
              style={{
                fontFamily: "'Playfair Display', serif",
                fontSize: "clamp(1.8rem, 4vw, 2.8rem)",
                fontWeight: 700,
                color: "#ffffff",
                lineHeight: 1.2,
              }}
            >
              The Seagull Engine Difference
            </h2>
            <p className="mt-4 max-w-xl mx-auto" style={{ color: "#64748B", fontSize: "1rem" }}>
              Six reasons boat owners across the Western Cape trust us with their most critical
              marine investment.
            </p>
          </div>

          <div className="grid md:grid-cols-2 lg:grid-cols-3 gap-6">
            {WHY_US.map((item, i) => (
              <div
                key={i}
                className="p-6 rounded-xl transition-all duration-300 group"
                style={{
                  backgroundColor: "#0D1B2A",
                  border: "1px solid rgba(255,255,255,0.06)",
                }}
                onMouseEnter={(e) => {
                  e.currentTarget.style.borderColor = "rgba(6,182,212,0.35)";
                  e.currentTarget.style.backgroundColor = "#0F2233";
                  e.currentTarget.style.transform = "translateY(-3px)";
                }}
                onMouseLeave={(e) => {
                  e.currentTarget.style.borderColor = "rgba(255,255,255,0.06)";
                  e.currentTarget.style.backgroundColor = "#0D1B2A";
                  e.currentTarget.style.transform = "translateY(0)";
                }}
              >
                <div
                  className="w-11 h-11 rounded-lg flex items-center justify-center mb-5"
                  style={{
                    backgroundColor: "rgba(6,182,212,0.1)",
                    border: "1px solid rgba(6,182,212,0.2)",
                  }}
                >
                  <item.icon className="w-5 h-5" style={{ color: "#06B6D4" }} />
                </div>
                <h3
                  className="font-semibold mb-3"
                  style={{ color: "#E8EEF4", fontSize: "1rem" }}
                >
                  {item.title}
                </h3>
                <p style={{ color: "#64748B", fontSize: "0.875rem", lineHeight: 1.7 }}>
                  {item.description}
                </p>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* ── SERVICES ─────────────────────────────────────────── */}
      <section
        id="services"
        style={{ backgroundColor: "#0D1B2A", paddingTop: "96px", paddingBottom: "96px" }}
      >
        <div className="max-w-7xl mx-auto px-6">
          <div className="mb-14">
            {sectionLabel("03", "Our Services")}
            <div className="flex flex-wrap items-end justify-between gap-4">
              <h2
                style={{
                  fontFamily: "'Playfair Display', serif",
                  fontSize: "clamp(1.8rem, 4vw, 2.8rem)",
                  fontWeight: 700,
                  color: "#ffffff",
                  lineHeight: 1.2,
                }}
              >
                Everything Your Engine Needs
              </h2>
              <p style={{ color: "#64748B", fontSize: "0.875rem", maxWidth: "400px" }}>
                Six specialised service categories, each delivered by certified technicians with the
                right tools, right parts, and right expertise.
              </p>
            </div>
          </div>

          <div className="grid md:grid-cols-2 lg:grid-cols-3 gap-6">
            {SERVICES.map((svc, i) => (
              <div
                key={i}
                className="rounded-xl overflow-hidden transition-all duration-300"
                style={{
                  backgroundColor: "#071526",
                  border: "1px solid rgba(255,255,255,0.06)",
                }}
                onMouseEnter={(e) => {
                  e.currentTarget.style.transform = "translateY(-4px)";
                  e.currentTarget.style.boxShadow = `0 12px 40px rgba(6,182,212,0.1)`;
                }}
                onMouseLeave={(e) => {
                  e.currentTarget.style.transform = "translateY(0)";
                  e.currentTarget.style.boxShadow = "none";
                }}
              >
                <div
                  className="h-1.5"
                  style={{ backgroundColor: svc.color, opacity: 0.8 }}
                />
                <div className="p-6">
                  <div className="flex items-start justify-between mb-4">
                    <div
                      className="w-10 h-10 rounded-lg flex items-center justify-center"
                      style={{
                        backgroundColor: `${svc.color}18`,
                        border: `1px solid ${svc.color}30`,
                      }}
                    >
                      <svc.icon className="w-5 h-5" style={{ color: svc.color }} />
                    </div>
                    <span
                      className="text-xs px-2.5 py-1 rounded-full"
                      style={{
                        backgroundColor: `${svc.color}15`,
                        color: svc.color,
                        fontFamily: "'DM Mono', monospace",
                        letterSpacing: "0.08em",
                        border: `1px solid ${svc.color}25`,
                      }}
                    >
                      {svc.category}
                    </span>
                  </div>
                  <h3
                    className="font-semibold mb-2"
                    style={{
                      fontFamily: "'Playfair Display', serif",
                      color: "#E8EEF4",
                      fontSize: "1.1rem",
                      fontWeight: 600,
                    }}
                  >
                    {svc.headline}
                  </h3>
                  <p className="text-sm leading-relaxed mb-5" style={{ color: "#64748B" }}>
                    {svc.description}
                  </p>
                  <ul className="space-y-1.5">
                    {svc.features.map((f) => (
                      <li key={f} className="flex items-center gap-2 text-xs" style={{ color: "#94A3B8" }}>
                        <div
                          className="w-1 h-1 rounded-full shrink-0"
                          style={{ backgroundColor: svc.color }}
                        />
                        {f}
                      </li>
                    ))}
                  </ul>
                </div>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* ── CTA / MOTIVATION ─────────────────────────────────── */}
      <section className="relative overflow-hidden" style={{ backgroundColor: "#051018" }}>
        <div
          className="absolute inset-0 pointer-events-none"
          style={{
            background:
              "radial-gradient(ellipse at 20% 50%, rgba(6,182,212,0.08) 0%, transparent 60%), radial-gradient(ellipse at 80% 50%, rgba(6,182,212,0.05) 0%, transparent 60%)",
          }}
        />
        <div
          className="absolute inset-0 opacity-10"
          style={{
            backgroundImage:
              "repeating-linear-gradient(0deg, transparent, transparent 39px, rgba(6,182,212,0.3) 39px, rgba(6,182,212,0.3) 40px)",
          }}
        />

        <div className="relative max-w-4xl mx-auto px-6 py-28 text-center">
          <div
            className="inline-block px-4 py-1.5 rounded-full text-xs mb-6"
            style={{
              backgroundColor: "rgba(6,182,212,0.1)",
              border: "1px solid rgba(6,182,212,0.3)",
              color: "#06B6D4",
              fontFamily: "'DM Mono', monospace",
              letterSpacing: "0.15em",
            }}
          >
            GET ENGINE-READY
          </div>
          <h2
            style={{
              fontFamily: "'Playfair Display', serif",
              fontSize: "clamp(2rem, 5vw, 3.5rem)",
              fontWeight: 700,
              color: "#ffffff",
              lineHeight: 1.15,
              marginBottom: "1.5rem",
            }}
          >
            Is Your Engine Ready
            <br />
            <em style={{ color: "#06B6D4" }}>for the Open Water?</em>
          </h2>
          <p
            className="text-lg leading-relaxed mb-10 mx-auto"
            style={{ color: "#64748B", maxWidth: "540px", fontWeight: 300 }}
          >
            A well-maintained engine is the difference between a confident voyage and a distress
            call. Don't wait for a breakdown at sea — let our team put your engines in peak
            condition before your next departure.
          </p>
          <div className="flex flex-wrap gap-4 justify-center">
            <button
              onClick={() => scrollTo("#contact")}
              className="flex items-center gap-2 px-8 py-4 rounded font-semibold transition-all duration-200"
              style={{ backgroundColor: "#06B6D4", color: "#0D1B2A", fontSize: "1rem" }}
              onMouseEnter={(e) => {
                e.currentTarget.style.backgroundColor = "#0891B2";
                e.currentTarget.style.transform = "translateY(-2px)";
              }}
              onMouseLeave={(e) => {
                e.currentTarget.style.backgroundColor = "#06B6D4";
                e.currentTarget.style.transform = "translateY(0)";
              }}
            >
              Book a Service Today
              <ArrowRight className="w-5 h-5" />
            </button>
            <button
              onClick={onLoginClick}
              className="flex items-center gap-2 px-8 py-4 rounded font-semibold transition-all duration-200"
              style={{
                backgroundColor: "transparent",
                color: "#E8EEF4",
                border: "1px solid rgba(232,238,244,0.2)",
                fontSize: "1rem",
              }}
              onMouseEnter={(e) => {
                e.currentTarget.style.borderColor = "#06B6D4";
                e.currentTarget.style.color = "#06B6D4";
              }}
              onMouseLeave={(e) => {
                e.currentTarget.style.borderColor = "rgba(232,238,244,0.2)";
                e.currentTarget.style.color = "#E8EEF4";
              }}
            >
              Access Client Portal
            </button>
          </div>
        </div>
      </section>

      {/* ── REVIEWS ──────────────────────────────────────────── */}
      <section
        id="reviews"
        style={{ backgroundColor: "#071526", paddingTop: "96px", paddingBottom: "96px" }}
      >
        <div className="max-w-7xl mx-auto px-6">
          <div className="text-center mb-14">
            {sectionLabel("04", "Client Reviews")}
            <h2
              style={{
                fontFamily: "'Playfair Display', serif",
                fontSize: "clamp(1.8rem, 4vw, 2.8rem)",
                fontWeight: 700,
                color: "#ffffff",
                lineHeight: 1.2,
              }}
            >
              Trusted Across the Cape
            </h2>
            <p className="mt-4 max-w-lg mx-auto" style={{ color: "#64748B", fontSize: "1rem" }}>
              From Hout Bay to Knysna, boat owners trust Seagull Engine with their most valuable
              marine assets.
            </p>
          </div>

          <div className="grid md:grid-cols-2 lg:grid-cols-3 gap-5">
            {REVIEWS.map((review, i) => (
              <div
                key={i}
                className="p-6 rounded-xl flex flex-col justify-between"
                style={{
                  backgroundColor: "#0D1B2A",
                  border: "1px solid rgba(255,255,255,0.06)",
                }}
              >
                <div>
                  <div className="flex items-center justify-between mb-4">
                    <StarRating count={review.rating} />
                    <span
                      style={{
                        fontFamily: "'DM Mono', monospace",
                        fontSize: "0.65rem",
                        color: "#334155",
                        letterSpacing: "0.1em",
                      }}
                    >
                      {review.date}
                    </span>
                  </div>
                  <p
                    className="leading-relaxed mb-5 italic"
                    style={{
                      color: "#94A3B8",
                      fontSize: "0.9rem",
                      fontFamily: "'Playfair Display', serif",
                      fontStyle: "italic",
                    }}
                  >
                    "{review.text}"
                  </p>
                </div>
                <div
                  className="pt-4"
                  style={{ borderTop: "1px solid rgba(255,255,255,0.06)" }}
                >
                  <div className="font-semibold text-sm" style={{ color: "#E8EEF4" }}>
                    {review.name}
                  </div>
                  <div className="text-xs mt-0.5" style={{ color: "#06B6D4" }}>
                    {review.vessel}
                  </div>
                  <div
                    className="text-xs mt-1"
                    style={{
                      color: "#334155",
                      fontFamily: "'DM Mono', monospace",
                      letterSpacing: "0.05em",
                    }}
                  >
                    {review.location}
                  </div>
                </div>
              </div>
            ))}
          </div>

          {/* aggregate */}
          <div className="mt-12 flex justify-center">
            <div
              className="flex items-center gap-6 px-8 py-5 rounded-xl"
              style={{
                backgroundColor: "rgba(6,182,212,0.06)",
                border: "1px solid rgba(6,182,212,0.2)",
              }}
            >
              <div className="text-center">
                <div
                  style={{
                    fontFamily: "'Playfair Display', serif",
                    fontSize: "2.5rem",
                    fontWeight: 700,
                    color: "#F59E0B",
                    lineHeight: 1,
                  }}
                >
                  4.9
                </div>
                <StarRating count={5} />
                <div className="text-xs mt-1" style={{ color: "#64748B" }}>Average rating</div>
              </div>
              <div className="h-12 w-px" style={{ backgroundColor: "rgba(6,182,212,0.2)" }} />
              <div className="text-center">
                <div
                  style={{
                    fontFamily: "'Playfair Display', serif",
                    fontSize: "2.5rem",
                    fontWeight: 700,
                    color: "#ffffff",
                    lineHeight: 1,
                  }}
                >
                  200+
                </div>
                <div className="text-xs mt-1" style={{ color: "#64748B" }}>Verified reviews</div>
              </div>
              <div className="h-12 w-px hidden md:block" style={{ backgroundColor: "rgba(6,182,212,0.2)" }} />
              <div className="hidden md:block text-center">
                <div
                  style={{
                    fontFamily: "'Playfair Display', serif",
                    fontSize: "2.5rem",
                    fontWeight: 700,
                    color: "#ffffff",
                    lineHeight: 1,
                  }}
                >
                  98%
                </div>
                <div className="text-xs mt-1" style={{ color: "#64748B" }}>Would recommend</div>
              </div>
            </div>
          </div>
        </div>
      </section>

      {/* ── CONTACT ──────────────────────────────────────────── */}
      <section
        id="contact"
        style={{ backgroundColor: "#0D1B2A", paddingTop: "96px", paddingBottom: "96px" }}
      >
        <div className="max-w-7xl mx-auto px-6 grid md:grid-cols-2 gap-16">
          {/* Info */}
          <div>
            {sectionLabel("05", "Contact Us")}
            <h2
              style={{
                fontFamily: "'Playfair Display', serif",
                fontSize: "clamp(1.8rem, 4vw, 2.8rem)",
                fontWeight: 700,
                color: "#ffffff",
                lineHeight: 1.2,
                marginBottom: "1.5rem",
              }}
            >
              Let's Get Your Engines Running
            </h2>
            <p className="leading-relaxed mb-10" style={{ color: "#64748B", fontSize: "1rem", fontWeight: 300 }}>
              Whether you need a routine service, urgent repair, or just want to discuss your
              vessel's maintenance plan — our team is ready to assist.
            </p>

            <div className="flex flex-col gap-7">
              {[
                {
                  icon: MapPin,
                  label: "Workshop Address",
                  lines: ["Unit 4, Harbour Way Marine Park", "Hout Bay, Cape Town, 7806", "South Africa"],
                },
                {
                  icon: Phone,
                  label: "Phone",
                  lines: ["+27 21 790 4422 (Office)", "+27 82 555 0199 (24/7 Emergency)"],
                },
                {
                  icon: Mail,
                  label: "Email",
                  lines: ["info@seagullengine.co.za", "emergency@seagullengine.co.za"],
                },
                {
                  icon: Clock,
                  label: "Workshop Hours",
                  lines: ["Monday – Friday: 07:00 – 17:30", "Saturday: 08:00 – 13:00", "Emergency: 24 / 7 / 365"],
                },
              ].map((item) => (
                <div key={item.label} className="flex gap-4">
                  <div
                    className="w-10 h-10 rounded-lg flex items-center justify-center shrink-0"
                    style={{
                      backgroundColor: "rgba(6,182,212,0.1)",
                      border: "1px solid rgba(6,182,212,0.2)",
                    }}
                  >
                    <item.icon className="w-4 h-4" style={{ color: "#06B6D4" }} />
                  </div>
                  <div>
                    <div
                      className="text-xs mb-1"
                      style={{
                        color: "#06B6D4",
                        fontFamily: "'DM Mono', monospace",
                        letterSpacing: "0.1em",
                        textTransform: "uppercase",
                      }}
                    >
                      {item.label}
                    </div>
                    {item.lines.map((line) => (
                      <div key={line} style={{ color: "#94A3B8", fontSize: "0.9rem" }}>
                        {line}
                      </div>
                    ))}
                  </div>
                </div>
              ))}
            </div>
          </div>

          {/* Form */}
          <div>
            {contactForm.submitted ? (
              <div
                className="h-full flex flex-col items-center justify-center text-center p-12 rounded-xl"
                style={{
                  backgroundColor: "#071526",
                  border: "1px solid rgba(6,182,212,0.2)",
                }}
              >
                <div
                  className="w-16 h-16 rounded-full flex items-center justify-center mb-5"
                  style={{ backgroundColor: "rgba(6,182,212,0.15)", border: "1px solid rgba(6,182,212,0.4)" }}
                >
                  <CheckCircle className="w-8 h-8" style={{ color: "#06B6D4" }} />
                </div>
                <h3
                  style={{
                    fontFamily: "'Playfair Display', serif",
                    color: "#ffffff",
                    fontSize: "1.4rem",
                    fontWeight: 600,
                    marginBottom: "0.75rem",
                  }}
                >
                  Message Received
                </h3>
                <p style={{ color: "#64748B", fontSize: "0.9rem", lineHeight: 1.7 }}>
                  Thank you for reaching out. A member of our team will respond within one business
                  day — or immediately if this is an emergency.
                </p>
                <button
                  onClick={() => setContactForm({ name: "", email: "", subject: "", message: "", submitted: false })}
                  className="mt-8 px-6 py-2.5 rounded text-sm font-medium transition-colors"
                  style={{
                    border: "1px solid rgba(6,182,212,0.3)",
                    color: "#06B6D4",
                    backgroundColor: "transparent",
                  }}
                  onMouseEnter={(e) => (e.currentTarget.style.backgroundColor = "rgba(6,182,212,0.1)")}
                  onMouseLeave={(e) => (e.currentTarget.style.backgroundColor = "transparent")}
                >
                  Send Another Message
                </button>
              </div>
            ) : (
              <form
                onSubmit={handleContactSubmit}
                className="p-8 rounded-xl flex flex-col gap-5"
                style={{
                  backgroundColor: "#071526",
                  border: "1px solid rgba(255,255,255,0.06)",
                }}
              >
                <h3
                  style={{
                    fontFamily: "'Playfair Display', serif",
                    color: "#E8EEF4",
                    fontSize: "1.2rem",
                    fontWeight: 600,
                    marginBottom: "0.5rem",
                  }}
                >
                  Send Us a Message
                </h3>

                <div className="grid sm:grid-cols-2 gap-4">
                  <div className="flex flex-col gap-1.5">
                    <label className="text-xs" style={{ color: "#64748B", fontFamily: "'DM Mono', monospace", letterSpacing: "0.08em", textTransform: "uppercase" }}>
                      Full Name
                    </label>
                    <input
                      required
                      type="text"
                      placeholder="Capt. James Morgan"
                      value={contactForm.name}
                      onChange={(e) => setContactForm((f) => ({ ...f, name: e.target.value }))}
                      className="px-4 py-3 rounded-lg text-sm outline-none transition-all"
                      style={{
                        backgroundColor: "#ffffff",
                        border: "1px solid rgba(255,255,255,0.1)",
                        color: "#000000",
                      }}
                      onFocus={(e) => (e.target.style.borderColor = "#06B6D4")}
                      onBlur={(e) => (e.target.style.borderColor = "rgba(255,255,255,0.1)")}
                    />
                  </div>
                  <div className="flex flex-col gap-1.5">
                    <label className="text-xs" style={{ color: "#64748B", fontFamily: "'DM Mono', monospace", letterSpacing: "0.08em", textTransform: "uppercase" }}>
                      Email Address
                    </label>
                    <input
                      required
                      type="email"
                      placeholder="james@email.com"
                      value={contactForm.email}
                      onChange={(e) => setContactForm((f) => ({ ...f, email: e.target.value }))}
                      className="px-4 py-3 rounded-lg text-sm outline-none transition-all"
                      style={{
                        backgroundColor: "#ffffff",
                        border: "1px solid rgba(255,255,255,0.1)",
                        color: "#000000",
                      }}
                      onFocus={(e) => (e.target.style.borderColor = "#06B6D4")}
                      onBlur={(e) => (e.target.style.borderColor = "rgba(255,255,255,0.1)")}
                    />
                  </div>
                </div>

                <div className="flex flex-col gap-1.5">
                  <label className="text-xs" style={{ color: "#64748B", fontFamily: "'DM Mono', monospace", letterSpacing: "0.08em", textTransform: "uppercase" }}>
                    Subject
                  </label>
                  <select
                    value={contactForm.subject}
                    onChange={(e) => setContactForm((f) => ({ ...f, subject: e.target.value }))}
                    required
                    className="px-4 py-3 rounded-lg text-sm outline-none transition-all"
                    style={{
                      backgroundColor: "#ffffff",
                      border: "1px solid rgba(255,255,255,0.1)",
                      color: contactForm.subject ? "#000000" : "#06B6D4",
                      appearance: "none",
                    }}
                    onFocus={(e) => (e.target.style.borderColor = "#06B6D4")}
                    onBlur={(e) => (e.target.style.borderColor = "rgba(255,255,255,0.1)")}
                  >
                    <option value="" style={{ color: "#06B6D4" }}>Select a service type…</option>
                    <option value="Maintenance" style={{ color: "#000000" }}>Maintenance</option>
                    <option value="Repair" style={{ color: "#000000" }}>Repair</option>
                    <option value="Parts" style={{ color: "#000000" }}>Parts Enquiry</option>
                    <option value="Inspection" style={{ color: "#000000" }}>Inspection</option>
                    <option value="Emergency" style={{ color: "#000000" }}>Emergency</option>
                    <option value="General" style={{ color: "#000000" }}>General Enquiry</option>
                  </select>
                </div>

                <div className="flex flex-col gap-1.5">
                  <label className="text-xs" style={{ color: "#64748B", fontFamily: "'DM Mono', monospace", letterSpacing: "0.08em", textTransform: "uppercase" }}>
                    Message
                  </label>
                  <textarea
                    required
                    placeholder="Tell us about your vessel and what you need…"
                    rows={5}
                    value={contactForm.message}
                    onChange={(e) => setContactForm((f) => ({ ...f, message: e.target.value }))}
                    className="px-4 py-3 rounded-lg text-sm outline-none transition-all resize-none"
                    style={{
                      backgroundColor: "#ffffff",
                      border: "1px solid rgba(255,255,255,0.1)",
                      color: "#000000",
                    }}
                    onFocus={(e) => (e.target.style.borderColor = "#06B6D4")}
                    onBlur={(e) => (e.target.style.borderColor = "rgba(255,255,255,0.1)")}
                  />
                </div>

                <button
                  type="submit"
                  className="flex items-center justify-center gap-2 py-3.5 rounded font-semibold transition-all duration-200"
                  style={{ backgroundColor: "#06B6D4", color: "#0D1B2A" }}
                  onMouseEnter={(e) => {
                    e.currentTarget.style.backgroundColor = "#0891B2";
                    e.currentTarget.style.transform = "translateY(-1px)";
                  }}
                  onMouseLeave={(e) => {
                    e.currentTarget.style.backgroundColor = "#06B6D4";
                    e.currentTarget.style.transform = "translateY(0)";
                  }}
                >
                  Send Message
                  <ArrowRight className="w-4 h-4" />
                </button>

                <p style={{ color: "#334155", fontSize: "0.75rem", textAlign: "center" }}>
                  For emergencies, call{" "}
                  <span style={{ color: "#EF4444" }}>+27 82 555 0199</span> directly.
                </p>
              </form>
            )}
          </div>
        </div>
      </section>

      {/* ── FOOTER ───────────────────────────────────────────── */}
      <footer style={{ backgroundColor: "#051018", borderTop: "1px solid rgba(6,182,212,0.1)" }}>
        <div className="max-w-7xl mx-auto px-6 py-14">
          <div className="grid md:grid-cols-4 gap-10 mb-12">
            <div className="md:col-span-2">
              <div className="flex items-center gap-3 mb-4">
                <div
                  className="w-9 h-9 rounded-full flex items-center justify-center"
                  style={{ backgroundColor: "#06B6D4" }}
                >
                  <Anchor className="w-5 h-5 text-white" />
                </div>
                <div>
                  <div
                    style={{
                      fontFamily: "'Playfair Display', serif",
                      fontSize: "1.1rem",
                      fontWeight: 700,
                      color: "#ffffff",
                    }}
                  >
                    Seagull Engine
                  </div>
                  <div
                    style={{
                      fontFamily: "'DM Mono', monospace",
                      fontSize: "0.6rem",
                      color: "#06B6D4",
                      letterSpacing: "0.12em",
                      textTransform: "uppercase",
                    }}
                  >
                    Marine Services
                  </div>
                </div>
              </div>
              <p style={{ color: "#334155", fontSize: "0.875rem", lineHeight: 1.7, maxWidth: "340px" }}>
                South Africa's trusted marine engine specialists. Keeping Western Cape boat owners
                safe, confident, and underway since 2009.
              </p>
            </div>

            <div>
              <div
                className="text-xs mb-5"
                style={{
                  color: "#06B6D4",
                  fontFamily: "'DM Mono', monospace",
                  letterSpacing: "0.12em",
                  textTransform: "uppercase",
                }}
              >
                Services
              </div>
              {["Maintenance", "Engine Repair", "Parts Supply", "Safety Inspection", "Emergency Response"].map((s) => (
                <div key={s} className="text-sm mb-2" style={{ color: "#334155" }}>
                  {s}
                </div>
              ))}
            </div>

            <div>
              <div
                className="text-xs mb-5"
                style={{
                  color: "#06B6D4",
                  fontFamily: "'DM Mono', monospace",
                  letterSpacing: "0.12em",
                  textTransform: "uppercase",
                }}
              >
                Quick Links
              </div>
              {NAV_LINKS.map((link) => (
                <button
                  key={link.href}
                  onClick={() => scrollTo(link.href)}
                  className="block text-sm mb-2 transition-colors text-left"
                  style={{ color: "#334155" }}
                  onMouseEnter={(e) => (e.currentTarget.style.color = "#06B6D4")}
                  onMouseLeave={(e) => (e.currentTarget.style.color = "#334155")}
                >
                  {link.label}
                </button>
              ))}
              <button
                onClick={onLoginClick}
                className="block text-sm mb-2 transition-colors text-left"
                style={{ color: "#334155" }}
                onMouseEnter={(e) => (e.currentTarget.style.color = "#06B6D4")}
                onMouseLeave={(e) => (e.currentTarget.style.color = "#334155")}
              >
                Client Portal
              </button>
            </div>
          </div>

          <div
            className="flex flex-wrap items-center justify-between gap-4 pt-8"
            style={{ borderTop: "1px solid rgba(255,255,255,0.05)" }}
          >
            <p style={{ color: "#1E3A4A", fontSize: "0.8rem" }}>
              © 2026 Seagull Engine (Pty) Ltd · Reg. No. 2009/123456/07 · VAT Reg. 4220199999
            </p>
            <p style={{ color: "#1E3A4A", fontSize: "0.8rem" }}>
              All prices quoted include 15% VAT where applicable
            </p>
          </div>
        </div>
      </footer>
    </div>
  );
}
