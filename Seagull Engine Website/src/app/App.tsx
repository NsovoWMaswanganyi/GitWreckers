import { useState } from "react";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "./components/ui/tabs";
import { EngineOverview } from "./components/EngineOverview";
import { MaintenanceSchedule } from "./components/MaintenanceSchedule";
import { PerformanceChart } from "./components/PerformanceChart";
import { AlertsPanel } from "./components/AlertsPanel";
import { Invoice } from "./components/Invoice";
import { CustomerList } from "./components/CustomerList";
import { LoginPage } from "./components/LoginPage";
import { MessagingSystem } from "./components/MessagingSystem";
import { CustomerDashboard } from "./components/CustomerDashboard";
import { LandingPage } from "./components/LandingPage";
import { CommunityForum } from "./components/CommunityForum";
import { Anchor, LogOut } from "lucide-react";
import { Button } from "./components/ui/button";

interface User {
  email: string;
  role: "customer" | "owner";
  name: string;
  id: string;
}

interface Message {
  id: string;
  from: string;
  fromId: string;
  to: string;
  toId: string;
  content: string;
  timestamp: string;
  read: boolean;
}

export default function App() {
  const [currentUser, setCurrentUser] = useState<User | null>(null);
  const [showLanding, setShowLanding] = useState(true);
  const [selectedEngineId, setSelectedEngineId] = useState("engine-1");
  const [selectedCustomer, setSelectedCustomer] = useState<any>(null);
  const [messages, setMessages] = useState<Message[]>([
    {
      id: "1",
      from: "Captain James Morgan",
      fromId: "1",
      to: "Seagull Engine Support",
      toId: "owner-1",
      content: "Hello, I'd like to schedule a service for next week.",
      timestamp: new Date(Date.now() - 3600000).toISOString(),
      read: true
    },
    {
      id: "2",
      from: "Seagull Engine Support",
      fromId: "owner-1",
      to: "Captain James Morgan",
      toId: "1",
      content: "Of course! We have availability on Tuesday or Thursday. Which works better for you?",
      timestamp: new Date(Date.now() - 1800000).toISOString(),
      read: true
    }
  ]);

  const engines = [
    {
      id: "engine-1",
      name: "Port Engine",
      status: "running" as const,
      rpm: 2450,
      temperature: 185,
      oilPressure: 45,
      fuelLevel: 78,
      hours: 1247
    },
    {
      id: "engine-2",
      name: "Starboard Engine",
      status: "running" as const,
      rpm: 2480,
      temperature: 182,
      oilPressure: 48,
      fuelLevel: 76,
      hours: 1253
    },
    {
      id: "engine-3",
      name: "Generator",
      status: "idle" as const,
      rpm: 0,
      temperature: 98,
      oilPressure: 0,
      fuelLevel: 45,
      hours: 892
    }
  ];

  const [maintenanceItems, setMaintenanceItems] = useState([
    {
      id: "maint-1",
      engineId: "engine-1",
      engineName: "Port Engine",
      task: "Oil Change",
      dueDate: "2026-04-28",
      status: "due-soon" as const,
      hoursRemaining: 53
    },
    {
      id: "maint-2",
      engineId: "engine-2",
      engineName: "Starboard Engine",
      task: "Oil Change",
      dueDate: "2026-04-25",
      status: "due-soon" as const,
      hoursRemaining: 47
    },
    {
      id: "maint-3",
      engineId: "engine-1",
      engineName: "Port Engine",
      task: "Spark Plug Replacement",
      dueDate: "2026-06-15",
      status: "scheduled" as const,
      hoursRemaining: 253
    },
    {
      id: "maint-4",
      engineId: "engine-3",
      engineName: "Generator",
      task: "Belt Inspection",
      dueDate: "2026-04-20",
      status: "overdue" as const,
      hoursRemaining: -8
    },
    {
      id: "maint-5",
      engineId: "engine-2",
      engineName: "Starboard Engine",
      task: "Coolant Flush",
      dueDate: "2026-08-01",
      status: "scheduled" as const,
      hoursRemaining: 447
    }
  ]);

  const alerts = [
    {
      id: "alert-1",
      engineId: "engine-3",
      engineName: "Generator",
      type: "warning" as const,
      message: "Belt inspection overdue by 8 hours",
      timestamp: "2026-04-22 08:30 AM"
    },
    {
      id: "alert-2",
      engineId: "engine-1",
      engineName: "Port Engine",
      type: "info" as const,
      message: "Oil change due in 53 hours",
      timestamp: "2026-04-22 06:15 AM"
    }
  ];

  const performanceData = [
    { time: "00:00", rpm: 1800, temperature: 165, oilPressure: 42 },
    { time: "02:00", rpm: 2200, temperature: 175, oilPressure: 44 },
    { time: "04:00", rpm: 2400, temperature: 180, oilPressure: 45 },
    { time: "06:00", rpm: 2450, temperature: 185, oilPressure: 45 },
    { time: "08:00", rpm: 2500, temperature: 188, oilPressure: 46 },
    { time: "10:00", rpm: 2300, temperature: 182, oilPressure: 44 },
    { time: "12:00", rpm: 2100, temperature: 178, oilPressure: 43 },
    { time: "14:00", rpm: 2450, temperature: 185, oilPressure: 45 }
  ];

  const invoiceData = {
    invoiceNumber: "INV-2026-0425",
    date: "April 25, 2026",
    dueDate: "May 25, 2026",
    customerName: selectedCustomer?.name || "Captain James Morgan",
    vesselName: selectedCustomer?.vesselName || "Sea Voyager",
    vesselModel: selectedCustomer?.vesselModel || "Bayliner 45 Cruiser",
    status: "pending" as const,
    services: [
      {
        id: "1",
        category: "Maintenance" as const,
        service: "Oil Change - Port Engine",
        description: "Full synthetic oil change including oil filter replacement. 6 quarts premium marine grade oil.",
        quantity: 1,
        unitPrice: 3350.00,
        total: 3350.00
      },
      {
        id: "2",
        category: "Maintenance" as const,
        service: "Oil Change - Starboard Engine",
        description: "Full synthetic oil change including oil filter replacement. 6 quarts premium marine grade oil.",
        quantity: 1,
        unitPrice: 3350.00,
        total: 3350.00
      },
      {
        id: "3",
        category: "Inspection" as const,
        service: "Annual Engine Inspection",
        description: "Comprehensive inspection of both engines including compression test, cooling system check, and electrical system diagnostics.",
        quantity: 2,
        unitPrice: 2700.00,
        total: 5400.00
      },
      {
        id: "4",
        category: "Parts" as const,
        service: "Spark Plugs",
        description: "NGK Marine spark plugs - Set of 8 for port engine replacement.",
        quantity: 8,
        unitPrice: 225.00,
        total: 1800.00
      },
      {
        id: "5",
        category: "Labor" as const,
        service: "Spark Plug Installation",
        description: "Professional installation of spark plugs including gap adjustment and torque specifications.",
        quantity: 2,
        unitPrice: 1350.00,
        total: 2700.00
      },
      {
        id: "6",
        category: "Repair" as const,
        service: "Cooling System Repair",
        description: "Replaced damaged raw water impeller and checked entire cooling system for leaks. Pressure tested system.",
        quantity: 1,
        unitPrice: 3980.00,
        total: 3980.00
      },
      {
        id: "7",
        category: "Parts" as const,
        service: "Water Impeller Kit",
        description: "Genuine OEM water impeller kit including gasket and hardware.",
        quantity: 1,
        unitPrice: 1540.00,
        total: 1540.00
      },
      {
        id: "8",
        category: "Maintenance" as const,
        service: "Fuel Filter Replacement",
        description: "Replaced both primary and secondary fuel filters on port and starboard engines.",
        quantity: 2,
        unitPrice: 1175.00,
        total: 2350.00
      },
      {
        id: "9",
        category: "Labor" as const,
        service: "Generator Service",
        description: "Complete service of auxiliary generator including belt inspection, fluid top-off, and load test.",
        quantity: 1,
        unitPrice: 2260.00,
        total: 2260.00
      },
      {
        id: "10",
        category: "Inspection" as const,
        service: "Safety Equipment Check",
        description: "Inspection of all safety equipment, fire suppression system, and emergency shut-offs per USCG requirements.",
        quantity: 1,
        unitPrice: 1720.00,
        total: 1720.00
      }
    ],
    subtotal: 28450.00,
    tax: 4267.50,
    total: 32717.50
  };

  const handleMaintenanceComplete = (id: string) => {
    setMaintenanceItems(items =>
      items.map(item =>
        item.id === id ? { ...item, status: "completed" as const } : item
      )
    );
  };

  const selectedEngine = engines.find(e => e.id === selectedEngineId);

  const handleLogin = (user: User) => {
    setCurrentUser(user);
  };

  const handleLogout = () => {
    setCurrentUser(null);
    setShowLanding(true);
  };

  const handleSendMessage = (message: Omit<Message, "id" | "timestamp" | "read">) => {
    const newMsg: Message = {
      ...message,
      id: Date.now().toString(),
      timestamp: new Date().toISOString(),
      read: false
    };
    setMessages([...messages, newMsg]);
  };

  if (!currentUser && showLanding) {
    return <LandingPage onLoginClick={() => setShowLanding(false)} />;
  }

  if (!currentUser) {
    return <LoginPage onLogin={handleLogin} />;
  }

  return (
    <div className="min-h-screen" style={{ backgroundColor: '#F0F4F8' }}>
      <header className="p-6 shadow-lg" style={{ backgroundColor: '#1F3042', color: '#ffffff' }}>
        <div className="container mx-auto">
          <div className="flex items-center justify-between">
            <div className="flex items-center gap-3">
              <Anchor className="w-10 h-10" />
              <div>
                <h1 className="text-3xl" style={{ color: '#ffffff' }}>Seagull Engine</h1>
                <p style={{ color: '#06B6D4' }}>Marine Engine Management System</p>
              </div>
            </div>
            <div className="flex items-center gap-4">
              <div className="text-right">
                <p className="text-sm" style={{ color: '#06B6D4' }}>
                  {currentUser.role === 'owner' ? 'Owner Account' : 'Customer Account'}
                </p>
                <p style={{ color: '#ffffff' }}>{currentUser.name}</p>
              </div>
              <Button
                onClick={handleLogout}
                variant="outline"
                className="flex items-center gap-2"
                style={{ borderColor: '#ffffff', color: '#ffffff' }}
              >
                <LogOut className="w-4 h-4" />
                Logout
              </Button>
            </div>
          </div>
        </div>
      </header>

      <main className="container mx-auto p-6">
        {currentUser.role === 'customer' ? (
          <Tabs defaultValue="dashboard" className="space-y-6">
            <TabsList className="grid w-full grid-cols-3 max-w-lg">
              <TabsTrigger value="dashboard">My Dashboard</TabsTrigger>
              <TabsTrigger value="community">Community</TabsTrigger>
              <TabsTrigger value="messages">Messages</TabsTrigger>
            </TabsList>

            <TabsContent value="dashboard">
              <CustomerDashboard
                customerName={currentUser.name}
                customerId={currentUser.id}
              />
            </TabsContent>

            <TabsContent value="community">
              <CommunityForum
                currentUserId={currentUser.id}
                currentUserName={currentUser.name}
                userRole={currentUser.role}
              />
            </TabsContent>

            <TabsContent value="messages">
              <MessagingSystem
                currentUserId={currentUser.id}
                currentUserName={currentUser.name}
                userRole={currentUser.role}
                messages={messages}
                onSendMessage={handleSendMessage}
              />
            </TabsContent>
          </Tabs>
        ) : (
          <Tabs defaultValue="overview" className="space-y-6">
            <TabsList className="grid w-full grid-cols-7 max-w-5xl">
              <TabsTrigger value="overview">Overview</TabsTrigger>
              <TabsTrigger value="performance">Performance</TabsTrigger>
              <TabsTrigger value="maintenance">Maintenance</TabsTrigger>
              <TabsTrigger value="alerts">Alerts</TabsTrigger>
              <TabsTrigger value="invoice">Invoice</TabsTrigger>
              <TabsTrigger value="community">Community</TabsTrigger>
              <TabsTrigger value="messages">Messages</TabsTrigger>
            </TabsList>

          <TabsContent value="overview" className="space-y-6">
            <EngineOverview
              engines={engines}
              onEngineSelect={setSelectedEngineId}
            />
          </TabsContent>

          <TabsContent value="performance" className="space-y-6">
            <PerformanceChart
              data={performanceData}
              engineName={selectedEngine?.name || "Port Engine"}
            />

            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              {engines.map(engine => (
                <div
                  key={engine.id}
                  onClick={() => setSelectedEngineId(engine.id)}
                  className="p-4 rounded-lg border-2 cursor-pointer transition-all"
                  style={{
                    borderColor: selectedEngineId === engine.id ? '#06B6D4' : '#D4C4B0',
                    backgroundColor: selectedEngineId === engine.id ? '#E0F2FE' : '#ffffff'
                  }}
                >
                  <h3 className="text-lg mb-2" style={{ color: '#1F3042' }}>{engine.name}</h3>
                  <div className="text-sm" style={{ color: '#5881A6' }}>
                    {engine.status === "running" ? "Active" : "Idle"}
                  </div>
                </div>
              ))}
            </div>
          </TabsContent>

          <TabsContent value="maintenance" className="space-y-6">
            <MaintenanceSchedule
              items={maintenanceItems}
              onComplete={handleMaintenanceComplete}
            />
          </TabsContent>

          <TabsContent value="alerts" className="space-y-6">
            <AlertsPanel alerts={alerts} />
          </TabsContent>

            <TabsContent value="invoice" className="space-y-6">
              <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
                <div className="lg:col-span-1">
                  <CustomerList onSelectCustomer={setSelectedCustomer} />
                </div>
                <div className="lg:col-span-2">
                  <Invoice invoice={invoiceData} />
                </div>
              </div>
            </TabsContent>

            <TabsContent value="community">
              <CommunityForum
                currentUserId={currentUser.id}
                currentUserName={currentUser.name}
                userRole={currentUser.role}
              />
            </TabsContent>

            <TabsContent value="messages">
              <MessagingSystem
                currentUserId={currentUser.id}
                currentUserName={currentUser.name}
                userRole={currentUser.role}
                messages={messages}
                onSendMessage={handleSendMessage}
              />
            </TabsContent>
          </Tabs>
        )}
      </main>
    </div>
  );
}